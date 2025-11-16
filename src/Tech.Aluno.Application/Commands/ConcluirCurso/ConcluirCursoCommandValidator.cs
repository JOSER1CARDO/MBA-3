using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Communication.Mediator.AlunoCommands;

namespace Tech.Aluno.Application.Commands.ConcluirCurso
{
    internal class ConcluirCursoCommandValidator : AbstractValidator<ConcluirCursoCommand>
    {
        public ConcluirCursoCommandValidator()
        {
            RuleFor(c => c.AlunoId).NotEqual(Guid.Empty).WithMessage("Id do aluno inválido.");
            RuleFor(c => c.MatriculaId).NotEqual(Guid.Empty).WithMessage("Id da matricula inválido.");
        }
    }
}
