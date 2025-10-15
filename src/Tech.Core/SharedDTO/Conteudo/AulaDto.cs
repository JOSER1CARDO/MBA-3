using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Core.SharedDTO.Conteudo
{
    public class AulaDto
    {
        public Guid Id { get; set; }
        public Guid CursoId { get; set; }
        public string Descricao { get; set; }
        public short TempodeAula { get; set; }
        public byte OrdemAula { get; set; }
        public string Url { get; set; }
    }
}
