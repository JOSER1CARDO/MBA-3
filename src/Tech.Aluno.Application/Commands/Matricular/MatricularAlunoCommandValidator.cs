using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Communication.Mediator.AlunoCommands;

namespace Tech.Aluno.Application.Commands.Matricular
{
    public class MatricularAlunoCommandValidator : AbstractValidator<MatricularAlunoCommand>
    {
        public MatricularAlunoCommandValidator()
        {
            RuleFor(c => c.AlunoId).NotEqual(Guid.Empty).WithMessage("Id do aluno inválido.");
            RuleFor(c => c.CursoId).NotEqual(Guid.Empty).WithMessage("Id do Curso inválido.");
        }

    }
}
