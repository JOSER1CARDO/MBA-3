using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Tech.Api.Authetications;
using Tech.Api.ViewModels.Authentication;
using Tech.Auth.Application.Interfaces;
using Tech.Auth.Data.Context;
using Tech.Auth.Domain.Entities;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;

namespace Tech.Api.Controllers.Autenticacao
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : MainController
    {
        private readonly IAuthUserAppService _authUserAppService;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOptions<JwtSettings> _jwtSettings;
        private readonly AuthDbContext _identityContext;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ILogger<AuthController> logger,
            IAuthUserAppService authUserAppService,
            SignInManager<IdentityUser> signInManager,
            IOptions<JwtSettings> jwtSettings,
            UserManager<IdentityUser> userManager,
            AuthDbContext identityContext,
            IAppIdentityUser appIdentityUser,
            IMapper mapper,
            INotificationHandler<DomainNotification> notifications,
            IMediatorHandler mediatorHandler
        ) : base(appIdentityUser, notifications, mediatorHandler)
        {
            _jwtSettings = jwtSettings;
            _logger = logger;
            _authUserAppService = authUserAppService;
            _signInManager = signInManager;
            _userManager = userManager;
            _identityContext = identityContext;
            _mapper = mapper;
        }

        /// <summary>
        /// Registra um novo usuário no sistema.
        /// </summary>
        [HttpPost("registro")]
        [ProducesResponseType(typeof(AuthOutPutViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegistroAsync([FromBody] RegistroViewModel registroViewModel)
        {
            if (!ModelState.IsValid)
                return GenerateResponse(ModelState);

            var identityUser = new IdentityUser
            {
                UserName = registroViewModel.Email,
                Email = registroViewModel.Email,
                EmailConfirmed = true
            };

            var registerResult = await _userManager.CreateAsync(identityUser, registroViewModel.Password);

            if (registerResult.Succeeded)
            {
                try
                {
                    IdentityRole role = null;
                    if (registroViewModel.Adm)
                    {
                        role = _identityContext.Roles.FirstOrDefault(x => x.Name == "Administrador");
                    }
                    else
                    {
                        role = _identityContext.Roles.FirstOrDefault(x => x.Name == "Usuario");
                    }

                    if (role != null)
                    {
                        _identityContext.UserRoles.Add(new IdentityUserRole<string>()
                        {
                            RoleId = role.Id,
                            UserId = identityUser.Id
                        });

                        await _identityContext.SaveChangesAsync();
                    }

                    #region Aluno
                    var sucesso = true;
                    var comando = new CadastroAlunoCommand(Guid.Parse(identityUser.Id), registroViewModel.Nome, registroViewModel.Email, true, registroViewModel.Adm, DateTime.Now);
                    sucesso = await _mediatorHandler.EnviarComando(comando);
                    

                    if (sucesso)
                    {
                        var loginOutput = new AuthOutPutViewModel
                        {
                            Id = Guid.Parse(identityUser.Id),
                            Nome = registroViewModel.Nome,
                            Email = registroViewModel.Email,
                            AccessToken = await GenerateJwt(registroViewModel.Email)
                        };

                        return GenerateResponse(loginOutput);
                    }
                    else
                    {
                        await _userManager.DeleteAsync(identityUser);
                    }
                    #endregion

                }
                catch (Exception ex)
                {
                    await _userManager.DeleteAsync(identityUser);

                    _logger.LogError(ex, $"Erro ao tentar criar o usuário na base de dados: {ex.Message}");
                }
            }
            else
            {
                return GenerateResponse(registroViewModel,
                    Enumerators.ResponseTypeEnum.ValidationError,
                    System.Net.HttpStatusCode.BadRequest,
                    registerResult.Errors.Select(x => $"{x.Code}-{x.Description}").ToList());
            }

            return GenerateResponse();
        }


        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthOutPutViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> LoginAsync(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid) return GenerateResponse(ModelState);

            var loginResult = await _signInManager.PasswordSignInAsync(loginViewModel.Email, loginViewModel.Password, false, true);

            if (loginResult.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(loginViewModel.Email);

                var loginOutput = new AuthOutPutViewModel
                {
                    Id = Guid.Parse(user.Id),
                    Nome = user.UserName,
                    Email = user.Email,
                    AccessToken = await GenerateJwt(loginViewModel.Email, user)
                };

                return GenerateResponse(loginOutput);
            }
            else
            {
                return GenerateResponse(loginViewModel,
                    Enumerators.ResponseTypeEnum.ValidationError,
                    System.Net.HttpStatusCode.BadRequest,
                    ["Login não realizado. Verifique suas credenciais de acesso"]);
            }
        }



        private async Task<string> GenerateJwt(string email, IdentityUser user = null)
        {
            if (user == null) { user = await _userManager.FindByEmailAsync(email); }
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.Sub, user.Id),
            new (ClaimTypes.Name, user.UserName),
            new (ClaimTypes.NameIdentifier, user.Id.ToString())
        };

            if (roles.Any(x => x == "Administrador"))
            {
                claims.Add(new Claim("level", "Admin"));
            }

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Value.Segredo);

            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _jwtSettings.Value.Emissor,
                Audience = _jwtSettings.Value.Audiencia,
                Expires = DateTime.UtcNow.AddHours(_jwtSettings.Value.ExpiracaoHoras),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            });

            var encodedToken = tokenHandler.WriteToken(token);

            return encodedToken;
        }


    }
}
