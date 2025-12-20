using System.ComponentModel.DataAnnotations;

namespace Tech.Aluno.Application.ViewModel
{
    public class MatriculaViewModel
    {
        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public Guid CursoId { get; set; }

        [Required(ErrorMessage = "O campo {0} é obrigatório")]
        public Guid AlunoId { get; set; }
    }

}
