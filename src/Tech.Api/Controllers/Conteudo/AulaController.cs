using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Tech.Api.Authetications;
using Tech.Api.Enumerators;
using Tech.Conteudo.Application.Interfaces;
using Tech.Conteudo.Application.Services;
using Tech.Conteudo.Application.ViewModel;
using Tech.Core.Communication.Mediator;
using Tech.Core.DomainObjects;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Api.Controllers.Conteudo
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = nameof(TipoUsuario.Administrador))]
    public class AulaController(IAulaAppService aulaAppService,
            IMapper mapper,
            IAppIdentityUser appIdentityUser,
            INotificationHandler<DomainNotification> notifications,
            IMediatorHandler mediatorHandler) : MainController(appIdentityUser, notifications, mediatorHandler)
    {

        private readonly IAulaAppService _aulaAppService = aulaAppService;
        private readonly IMapper _mapper = mapper;

        [HttpPost("Cadastro")]
        public async Task<IActionResult> CadastrarAula([FromBody] AulaViewModel aulaViewModel)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }
            try
            {
                var dto = _mapper.Map<AulaViewModel>(aulaViewModel);
                var cursoId = await _aulaAppService.CadastrarAulaAsync(dto);
                return GenerateResponse(new { CursoId = cursoId }, ResponseTypeEnum.Success, HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }


        [HttpPut("{aulaId}/Atualizar")]
        public async Task<IActionResult> Atualizaraula(Guid aulaId, [FromBody] AtualizaAulaViewModel aulaViewModel)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }
            if (aulaId != aulaViewModel.Id) { return GenerateResponse(null, ResponseTypeEnum.ValidationError, HttpStatusCode.Forbidden, ["Os Ids sao diferentes"]); }

            try
            {
                var dto = _mapper.Map<AtualizaAulaViewModel>(aulaViewModel);
                await _aulaAppService.AtualizarAulaAsync(aulaId, dto);
                return GenerateResponse(null, ResponseTypeEnum.Success, HttpStatusCode.NoContent);
            }
            catch (DomainException exDomain)
            {
                return GenerateDomainExceptionResponse(null, ResponseTypeEnum.DomainError, HttpStatusCode.BadRequest, exDomain);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }

        [HttpGet("{aulaId}/PorId")]
        public async Task<IActionResult> ObterPorId(Guid aulaId)
        {
            try
            {
                var aula = await _aulaAppService.ObterPorIdAsync(aulaId);
                return GenerateResponse(aula, ResponseTypeEnum.Success, HttpStatusCode.OK);
            }
            catch (DomainException exDomain)
            {
                return GenerateDomainExceptionResponse(null, ResponseTypeEnum.DomainError, HttpStatusCode.NotFound, exDomain);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }



        [HttpGet("Todos")]
        public async Task<IActionResult> ObterTodos()
        {
            try
            {
                var cursos = await _aulaAppService.ObterTodosAsync();
                return GenerateResponse(cursos, ResponseTypeEnum.Success, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }


    }
}
