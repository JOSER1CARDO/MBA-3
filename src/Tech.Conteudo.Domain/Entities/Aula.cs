

using System.Text.Json.Serialization;
using Tech.Core.DomainObjects;

namespace Tech.Conteudo.Domain.Entities
{
    public class Aula : Entity, IAggregateRoot
    {

        public Guid CursoId { get; private set; }
        public string Descricao { get; private set; }
        public short TempoDeAula { get; private set; }
        public byte OrdemAula { get; private set; }
        public string Url { get; private set; }

        [JsonIgnore]
        public Curso Curso { get; set; }

        public Aula(){}

        public Aula(Guid cursoId, string descricao, short tempoDeAula, byte ordemAula, string url)
        {
            CursoId = cursoId;
            Descricao = descricao;
            TempoDeAula = tempoDeAula;
            OrdemAula = ordemAula;
            Url = url;

            ValidarAula();
        }


        public void AlterarDecricaoAula(string descricao)
        {
            ValidarAula(_descricao: descricao);
            Descricao = descricao;
        }

        public void AlterarTempoDeAula(short tempoAula)
        {
            ValidarAula(_tempoDeAula: tempoAula);
            TempoDeAula = tempoAula;
        }
        public void AlterarOrdemAula(byte ordemAula)
        {
            ValidarAula(_ordemAula: ordemAula);
            OrdemAula = ordemAula;
        }
        public void AlterarUrl(string url)
        {
            ValidarAula(_url: url);
            Url = url;
        }


        public void ValidarAula(string? _descricao = null, short? _tempoDeAula = null, byte? _ordemAula = null, string? _url = null)
        {
            var descricao = _descricao ?? Descricao;
            var tempoAula = _tempoDeAula ?? TempoDeAula;
            var ordemAula = _ordemAula ?? OrdemAula;
            var url = _url ?? Url;


            Validacoes.ValidarSeVazio(CursoId, "O Id do  curso nao pode estar vazio");
            Validacoes.ValidarSeVazio(descricao, "O campo descricao nao pode estar vazio");
            Validacoes.ValidarTamanho(descricao, 5, 1000, "O campo descricao deve ter entre 10 e 1000 caracteres");
            Validacoes.ValidarSeMenorQuee(tempoAula, 1, "O tempo de aula deve ser maios que 0");
            Validacoes.ValidarSeMenorQuee(ordemAula, 1, "O ordemAula deve ser maios que 0");
            Validacoes.ValidarSeVazio(url, "O campo url nao pode estar vazio");
            Validacoes.ValidarTamanho(url, 10, 2000, "O campo url deve ter entre 10 e 2000 caracteres");

        }
        public override string ToString()
        {
            return $"aula com tempo{TempoDeAula}, na ordem {OrdemAula}, com url{Url}, descricao{Descricao}";
        }






    }
}
