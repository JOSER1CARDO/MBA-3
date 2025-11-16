

using Tech.Core.DomainObjects;

namespace Tech.Aluno.Domain.Entities
{
    public class Aluno : Entity, IAggregateRoot
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public bool Ativo { get; set; }
        public bool Adm  { get; set; }
        public DateTime DataCriacao { get; private set; }

        private readonly List<Matricula> _matriculas = [];
        public IReadOnlyCollection<Matricula> Matriculas => _matriculas.AsReadOnly();


        public Aluno(Guid id, string nome, string email, bool ativo, bool adm, DateTime dataCriacao)
        {
            Id = id;
            Nome = nome;
            Email = email;
            Ativo = ativo;
            Adm = adm;
            DataCriacao = dataCriacao;
        }



        public void CriarData() => DataCriacao = DateTime.Now;

        public void CriarDataDeixaAMesma(DateTime data) => DataCriacao = data;
        public void Ativar() => Ativo = true;
        public void Desativar() => Ativo = false;

        





    }
}
