using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Tech.Aluno.Application.Interfaces;
using Tech.Aluno.Application.Services;
using Tech.Api.Authetications;
using Tech.Api.Enumerators;
using Tech.Conteudo.Application.ViewModel;
using Tech.Core.Communication.Mediator;
using Tech.Core.Messages.CommonMessages.Notifications;

namespace Tech.Api.Controllers.Aluno
{

    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]

    public class CertificadoController(ICertificadoAppService certificadoAppService,
            IMapper mapper,
            IAppIdentityUser appIdentityUser,
            INotificationHandler<DomainNotification> notifications,
            IMediatorHandler mediatorHandler) : MainController(appIdentityUser, notifications, mediatorHandler)
    {
        private readonly ICertificadoAppService _certificadoAppService = certificadoAppService;
        private readonly IMapper _mapper = mapper;



        [HttpPost("EmitirCertificado")]
        public async Task<IActionResult> CadastrarAula([FromBody] Guid GuidMatricula)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }
            try
            {
                var cursoId = await _certificadoAppService.CadastrarCertificadoAsync(GuidMatricula);
                return GenerateResponse(new { CursoId = cursoId }, ResponseTypeEnum.Success, HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }

    }
}
