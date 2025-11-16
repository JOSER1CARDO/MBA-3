using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Messages;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Core.Communication.Mediator.AlunoCommands
{
    public class ConcluirCursoCommand : Command
    {

        public Guid AlunoId { get; init; }
        public Guid MatriculaId { get; private set; }

        public ConcluirCursoCommand(Guid matriculaId, Guid alunoId)
        {
            DefinirRaizAgregacao(alunoId);

            MatriculaId = matriculaId;
            AlunoId = alunoId;
        }
    }
}
