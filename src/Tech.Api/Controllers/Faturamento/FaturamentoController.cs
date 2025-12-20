using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Tech.Api.Authetications;
using Tech.Api.Enumerators;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.DomainObjects;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Faturamento.Application.ViewModel;

namespace Tech.Api.Controllers.Faturamento
{

    [Authorize]
    public class FaturamentoController(
            IAppIdentityUser appIdentityUser,
            INotificationHandler<DomainNotification> notifications,
            IMediatorHandler mediatorHandler) : MainController(appIdentityUser, notifications, mediatorHandler)
    {




        [HttpPost("registrar-pagamento")]
        public async Task<IActionResult> RegistrarPagamento(PagamentoViewModel pagamentoViewModel)
        {
            if (!ModelState.IsValid) { return GenerateModelStateResponse(ResponseTypeEnum.ValidationError, HttpStatusCode.BadRequest, ModelState); }

            try
            {
                var comando = new RegistrarPagamentoCommand(pagamentoViewModel.matriculaId, pagamentoViewModel.Valor, pagamentoViewModel.NumeroCartao, pagamentoViewModel.NomeTitular, pagamentoViewModel.Validade, pagamentoViewModel.CVV);

                var sucesso = await _mediatorHandler.EnviarComando(comando);
                if (sucesso)
                {
                    return GenerateResponse("PAGAMENTO EFETUADO",
                        responseType: ResponseTypeEnum.Success,
                        statusCode: HttpStatusCode.Created);
                }

                return GenerateResponse(responseType: ResponseTypeEnum.GenericError, statusCode: HttpStatusCode.BadRequest);
            }
            catch (DomainException exDomain)
            {
                return GenerateDomainExceptionResponse(null, ResponseTypeEnum.DomainError, HttpStatusCode.BadRequest, exDomain);
            }
            catch (Exception ex)
            {
                return GenerateResponse(null, ResponseTypeEnum.GenericError, HttpStatusCode.BadRequest, [ex.Message]);
            }
        }
    }
}
