using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Communication.Mediator.AlunoCommands;

namespace Tech.Aluno.Application.Commands.RegistrarAulaAssistida
{
    public class RegistrarAulaAssistidaCommandValidator : AbstractValidator<RegistrarAulaAssistidaCommand>
    {
        public RegistrarAulaAssistidaCommandValidator()
        {
            RuleFor(c => c.AlunoId).NotEqual(Guid.Empty).WithMessage("Id do aluno inválido.");
            RuleFor(c => c.MatriculaCursoId).NotEqual(Guid.Empty).WithMessage("Id da matrícula inválido.");
            RuleFor(c => c.AulaId).NotEqual(Guid.Empty).WithMessage("Id da aula inválido.");
        }
    }
}
