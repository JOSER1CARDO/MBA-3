using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech.Conteudo.Application.ViewModel
{
    public class AtualizaAulaViewModel
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public Guid cursoId { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public short TempoDeAula { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public byte OrdemAula { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public string? url { get; set; }
    }
}
