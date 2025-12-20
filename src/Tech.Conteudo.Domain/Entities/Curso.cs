using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.DomainObjects;

namespace Tech.Conteudo.Domain.Entities
{
    public class Curso : Entity, IAggregateRoot
    {

        public string Titulo { get; private set; }
        public string Descricao { get; private set; }
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public decimal Preco { get; private set; }

        private readonly List<Aula> _aulas = [];
        public IReadOnlyCollection<Aula> Aulas => _aulas.AsReadOnly();




        public Curso(){}

        public Curso(string titulo, string descricao, bool ativo, DateTime dataCriacao, decimal preco)
        {
            Titulo = titulo;
            Descricao = descricao;
            Ativo = ativo;
            DataCriacao = dataCriacao;
            Preco = preco;

            ValidarCurso();
        }

        public void Ativar() => Ativo = true;
        public void Desativar() => Ativo = false;

        public void AlterarTituloCurso(string titulo)
        {
            ValidarCurso(_titulo: titulo);
            Titulo = titulo;
        }
        public void AlterarDecricaoCurso(string descricao)
        {
            ValidarCurso(_descricao: descricao);
            Descricao = descricao;
        }

        public void AlterarPrecoCurso(decimal preco)
        {
            ValidarCurso(_preco: preco);
            Preco = preco;
        }
        public void AdicionarAula(string descricao, short cargaHoraria, byte ordemAula, string url)
        {
            _aulas.Add(new Aula(Guid.NewGuid(), descricao, cargaHoraria, ordemAula, url));
        }

        public void ValidarCurso(string? _titulo = null, string? _descricao = null, decimal? _preco = null)
        {
            var titulo = _titulo ?? Titulo;
            var descricao = _descricao ?? Descricao;
            var preco = _preco ?? Preco;


            Validacoes.ValidarSeVazio(titulo, "O campo titulo nao pode estar vazio");
            Validacoes.ValidarTamanho(titulo, 5, 100, "O campo titulo deve ter entre 5 e 100 caracteres");

            Validacoes.ValidarSeVazio(descricao, "O campo descricao nao pode estar vazio");
            Validacoes.ValidarTamanho(descricao, 5, 1000, "O campo descricao deve ter entre 10 e 1000 caracteres");

            Validacoes.ValidarSeNulo(preco, "o preco nao pode estar nulo");
            Validacoes.ValidarSeMenorQue(preco, 0, "O preço nao pode ter um valor negativo ");
        }

        public override string ToString()
        {
            string cursoAtivo = Ativo ? "Sim" : "Não";
            return $"Curso {Titulo} com valor de {Preco:N2} (Ativo? {cursoAtivo}) criado em {DataCriacao}";
        }










    }
}
