using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Core.SharedDTO.Conteudo
{
    public class CursoDto
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; }
        public decimal Preco { get; set; }
        public bool Ativo { get; set; }
        public int CargaHoraria { get; set; }
        public int QuantidadeAulas { get; set; }
        public DateTime DataCriacao { get; set; }
        public List<AulaDto> Aulas { get; set; } = [];

    }
}
