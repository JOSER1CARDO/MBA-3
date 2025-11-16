using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Communication.Mediator.AlunoCommands;

namespace Tech.Faturamento.Application.Commands.RegistrarPagamento
{
    internal class RegistrarPagamentoCommandValidator : AbstractValidator<RegistrarPagamentoCommand>
    {
        public RegistrarPagamentoCommandValidator()
        {
            RuleFor(c => c.MatriculaId).NotEqual(Guid.Empty).WithMessage("Id da matrícula inválido.");
            RuleFor(c => c.StatusPagamento).IsInEnum().WithMessage("Status de pagamento inválido.");
            RuleFor(c => c.NumeroCartao).NotEmpty().WithMessage("O número do cartão é obrigatório.").CreditCard().WithMessage("Número de cartão de crédito inválido.");
            RuleFor(c => c.NomeTitularCartao).NotEmpty().WithMessage("O nome do titular do cartão é obrigatório.").Length(2, 200).WithMessage("O nome do titular deve ter entre 2 e 200 caracteres.");
            RuleFor(c => c.ValidadeCartao).NotEmpty().WithMessage("A data de validade do cartão é obrigatória.");
            RuleFor(c => c.CVVCartao).NotEmpty().WithMessage("O CVV do cartão é obrigatório.");
        }
    }
}
