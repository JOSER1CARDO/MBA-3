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
using Tech.Conteudo.Domain.Entities;
using Tech.Core.Communication.Mediator;
using Tech.Core.DomainObjects;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Api.Controllers.Conteudo
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CursoController(ICursoAppService cursoAppService,
        IAppIdentityUser appIdentityUser,
            IMapper mapper,
            INotificationHandler<DomainNotification> notifications,
            IMediatorHandler mediatorHandler) : MainController(appIdentityUser, notifications, mediatorHandler)
    {


        private readonly ICursoAppService _cursoAppService = cursoAppService;
        private readonly IMapper _mapper = mapper;


        [HttpPost("Cadastro")]
        public async Task<IActionResult> CadastrarCurso([FromBody] CursoViewModel cursoViewModel)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }
            try
            {
                var dto = _mapper.Map<CursoViewModel>(cursoViewModel);
                var cursoId = await _cursoAppService.CadastrarCursoAsync(dto);
                return GenerateResponse(new { CursoId = cursoId }, ResponseTypeEnum.Success, HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }


        }


        [HttpPut("{cursoId}/Atualizar")]
        public async Task<IActionResult> AtualizarCurso(Guid cursoId, [FromBody] AtualizaCursoViewModel cursoViewModel)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }
            if (cursoId != cursoViewModel.Id) { return GenerateResponse(null, ResponseTypeEnum.ValidationError, HttpStatusCode.Forbidden, ["Os Ids sao diferentes"]); }

            try
            {
                var dto = _mapper.Map<AtualizaCursoViewModel>(cursoViewModel);
                await _cursoAppService.AtualizarCursoAsync(cursoId, dto);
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

        [HttpGet("{cursoId}/desativar")]
        public async Task<IActionResult> DesativarCurso(Guid cursoId)
        {
            try
            {
                await _cursoAppService.DesativarCursoAsync(cursoId);
                return GenerateResponse(new { mensagem = "Curso Desativado" }, ResponseTypeEnum.Success, HttpStatusCode.OK);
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

        [HttpGet("{cursoId}/Ativar")]
        public async Task<IActionResult> AtivarCurso(Guid cursoId)
        {
            try
            {
                await _cursoAppService.AtivarCursoAsync(cursoId);
                return GenerateResponse(new { mensagem = "Curso Ativado" }, ResponseTypeEnum.Success, HttpStatusCode.OK);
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


        [HttpGet("{cursoId}/PorId")]
        public async Task<IActionResult> ObterPorId(Guid cursoId)
        {
            try
            {
                var curso = await _cursoAppService.ObterPorIdAsync(cursoId);
                return GenerateResponse(curso, ResponseTypeEnum.Success, HttpStatusCode.OK);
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


        [HttpGet("ativos")]
        public async Task<IActionResult> ObterAtivos()
        {
            try
            {
                var cursos = await _cursoAppService.ObterAtivosAsync();
                return GenerateResponse(cursos, ResponseTypeEnum.Success, HttpStatusCode.OK);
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
                var cursos = await _cursoAppService.ObterTodosAsync();
                return GenerateResponse(cursos, ResponseTypeEnum.Success, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.InternalServerError, [ex.Message]);
            }
        }



    }
}
