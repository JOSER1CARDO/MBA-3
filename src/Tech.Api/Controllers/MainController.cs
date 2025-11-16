using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Net;
using Tech.Api.Authetications;
using Tech.Api.Enumerators;
using Tech.Core.Communication.Mediator;
using Tech.Core.DomainObjects;
using Tech.Core.Messages.CommonMessages.Notifications;

namespace Tech.Api.Controllers
{
    public class MainController(IAppIdentityUser appIdentityUser,
                                INotificationHandler <DomainNotification> notifications,
                                IMediatorHandler mediatorHandler) : ControllerBase
    {

        private readonly IAppIdentityUser _appIdentityUser = appIdentityUser;
        protected readonly DomainNotificationHandler _notifications = (DomainNotificationHandler)notifications;
        protected readonly IMediatorHandler _mediatorHandler = mediatorHandler;
        protected bool OperacaoValida() => !_notifications.TemNotificacao();

        public Guid UserId => _appIdentityUser.ObterUsuarioId();
        public bool EstahAutenticado => _appIdentityUser.EstaAutenticado();
        public string Email => _appIdentityUser.ObterEmail();
        public bool EhAdministrador => _appIdentityUser.Administrador();



        protected ActionResult GenerateDomainExceptionResponse(object? result = null,
                ResponseTypeEnum responseType = ResponseTypeEnum.Success,
                HttpStatusCode statusCode = HttpStatusCode.OK,
                DomainException exception = null)
        {
            List<string> errors = [];
            if (exception != null)
            {
                errors.AddRange(exception.Errors ?? [exception.Message]);
            }

            return GenerateResponse(result, responseType, statusCode, errors);
        }


        protected ActionResult GenerateResponse(object? result = null,
            ResponseTypeEnum responseType = ResponseTypeEnum.Success,
            HttpStatusCode statusCode = HttpStatusCode.OK,
            IList<string> errors = null)
        {
            if (OperacaoValida() && ((int)statusCode >= 200 && (int)statusCode <= 299))
            {
                return new JsonResult(new
                {
                    success = true,
                    type = responseType.ToString(),
                    result
                })
                {
                    StatusCode = (int)statusCode
                };
            }

            errors ??= [];
            if (_notifications.TemNotificacao())
            {
                var notificationErrors = _notifications.ObterNotificacoes().Select(n => $"({n.Key}: {n.DomainNotificationId}) Mensagem: {n.Value}").ToList();
                foreach (string erro in notificationErrors)
                {
                    errors.Add(erro);
                }
            }

            return new JsonResult(new
            {
                success = false,
                type = responseType.ToString(),
                errors
            })
            {
                StatusCode = (int)statusCode
            };
        }



        protected ActionResult GenerateModelStateResponse(ResponseTypeEnum responseType, HttpStatusCode statusCode, ModelStateDictionary modelState)
        {
            return new JsonResult(new
            {
                success = false,
                type = responseType.ToString(),
                errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
            })
            {
                StatusCode = (int)statusCode
            };
        }


    }
}
