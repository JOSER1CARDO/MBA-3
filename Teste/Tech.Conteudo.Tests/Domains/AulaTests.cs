using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.DomainObjects;

namespace Tech.Conteudo.Tests.Domains
{
    public class AulaTests
    {

        private Guid CursoIdValido = Guid.NewGuid();
        private const string DescricaoValida = "uma aula que todos devem assisir";
        private const short CargaHorariaValida = 2;
        private const byte OrdemAulaValida = 1;
        private const string UrlValida = "https://site.com/aula-video";


        private Aula CriarAulaValida()
        {
            return new Aula(
                cursoId: CursoIdValido,
                descricao: DescricaoValida,
                tempoDeAula: CargaHorariaValida,
                ordemAula: OrdemAulaValida,
                url: UrlValida
            );
        }

        #region  CRIACAO 


        [Fact]
        public void Deve_Criar_Aula_Valida()
        {
            // Act
            var aula = CriarAulaValida();

            // Assert
            Assert.Equal(CursoIdValido, aula.CursoId);
            Assert.Equal(DescricaoValida, aula.Descricao);
            Assert.Equal(CargaHorariaValida, aula.TempoDeAula);
            Assert.Equal(OrdemAulaValida, aula.OrdemAula);
            Assert.Equal(UrlValida, aula.Url);
        }

        [Fact]
        public void Deve_Falhar_Ao_Criar_Aula_Com_Descricao_Invalida()
        {
            Assert.Throws<DomainException>(() =>
                new Aula(CursoIdValido, "", CargaHorariaValida, OrdemAulaValida, UrlValida)
            );
        }

        [Fact]
        public void Deve_Falhar_Ao_Criar_Aula_Com_CargaHoraria_Invalida()
        {
            Assert.Throws<DomainException>(() =>
                new Aula(CursoIdValido, DescricaoValida, 0, OrdemAulaValida, UrlValida)
            );
        }
        [Fact]
        public void Deve_Falhar_Ao_Criar_Aula_Com_OrdemAula_Invalida()
        {
            Assert.Throws<DomainException>(() =>
                new Aula(CursoIdValido, DescricaoValida, CargaHorariaValida, 0, UrlValida)
            );
        }

        [Fact]
        public void Deve_Falhar_Ao_Criar_Aula_Com_Url_Invalida()
        {
            Assert.Throws<DomainException>(() =>
                new Aula(CursoIdValido, DescricaoValida, CargaHorariaValida, OrdemAulaValida, "abc")
            );
        }

        #endregion

        #region ALTERACAO


        //DESCRICAO
        [Fact]
        public void Deve_Alterar_Descricao_Com_Sucesso()
        {
            var aula = CriarAulaValida();

            aula.AlterarDecricaoAula("Nova descrição válida");

            Assert.Equal("Nova descrição válida", aula.Descricao);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_Descricao_Invalida()
        {
            var aula = CriarAulaValida();

            Assert.Throws<DomainException>(() =>
                aula.AlterarDecricaoAula("abc")
            );
        }

        //CARGA HORARIA
        [Fact]
        public void Deve_Alterar_CargaHoraria_Com_Sucesso()
        {
            var aula = CriarAulaValida();

            aula.AlterarTempoDeAula(3);

            Assert.Equal(3, aula.TempoDeAula);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_CargaHoraria_Invalida()
        {
            var aula = CriarAulaValida();

            Assert.Throws<DomainException>(() =>
                aula.AlterarTempoDeAula(0)
            );
        }


        // ORDEM AULA
        [Fact]
        public void Deve_Alterar_OrdemAula_Com_Sucesso()
        {
            var aula = CriarAulaValida();

            aula.AlterarOrdemAula(3);

            Assert.Equal(3, aula.OrdemAula);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_OrdemAula_Invalida()
        {
            var aula = CriarAulaValida();

            Assert.Throws<DomainException>(() =>
                aula.AlterarOrdemAula(0)
            );
        }


        //URL
        [Fact]
        public void Deve_Alterar_Url_Com_Sucesso()
        {
            var aula = CriarAulaValida();

            aula.AlterarUrl("https://novo-endereco.com/video123");

            Assert.Equal("https://novo-endereco.com/video123", aula.Url);
        }

        [Fact]
        public void Deve_Falhar_Ao_Alterar_Url_Invalida()
        {
            var aula = CriarAulaValida();

            Assert.Throws<DomainException>(() =>
                aula.AlterarUrl("123")
            );
        }

        #endregion

        [Fact]
        public void ToString_deve_retornar_informacoes_da_aula()
        {
            var aula = CriarAulaValida();
            var resultado = aula.ToString();

            // Assert
            resultado.Contains(DescricaoValida);
            resultado.Contains(CargaHorariaValida.ToString());
            resultado.Contains(OrdemAulaValida.ToString());
            resultado.Contains(UrlValida);
        }


    }
}
