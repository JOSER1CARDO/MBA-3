using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Messages;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Core.Communication.Mediator.AlunoCommands
{
    public class MatricularAlunoCommand : Command
    {
        public Guid CursoId { get; private set; }
        public Guid AlunoId { get; private set; }

        public MatricularAlunoCommand(Guid cursoId, Guid alunoId)
        {
            CursoId = cursoId;
            AlunoId = alunoId;
        }


    }
}
