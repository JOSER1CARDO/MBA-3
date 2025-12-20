using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Conteudo.Application.AutoMapper;
using Tech.Conteudo.Application.ViewModel;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.SharedDTO.Conteudo;

namespace Tech.Conteudo.Tests.Applications.AutoMapper
{
    public class DomainToViewModelMappingProfileTests
    {
        private readonly IMapper _mapper;

        public DomainToViewModelMappingProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<DomainToViewModelMappingProfile>();
            });

            config.AssertConfigurationIsValid(); 

            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Deve_Mapear_Curso_Para_CursoViewModel()
        {
            var curso = new Curso(
                "Curso Teste",
                "Descrição ok",
                true,
                DateTime.UtcNow,
                99.90m
            );

            var result = _mapper.Map<CursoViewModel>(curso);

            Assert.Equal(curso.Titulo, result.Titulo);
            Assert.Equal(curso.Descricao, result.Descricao);
            Assert.Equal(curso.Ativo, result.ativo);
            Assert.Equal(curso.Preco, result.Preco);
        }

        [Fact]
        public void Deve_Mapear_Curso_Para_AtualizaCursoViewModel()
        {
            var curso = new Curso(
                "Curso Teste",
                "Descrição ok",
                true,
                DateTime.UtcNow,
                150.00m
            );

            var result = _mapper.Map<AtualizaCursoViewModel>(curso);

            Assert.Equal(curso.Id, result.Id);
            Assert.Equal(curso.Titulo, result.Titulo);
            Assert.Equal(curso.Descricao, result.Descricao);
            Assert.Equal(curso.Ativo, result.ativo);
            Assert.Equal(curso.Preco, result.Preco);
        }

        [Fact]
        public void Deve_Mapear_Curso_Para_CursoDto_Com_CargaHoraria_QuantidadeAulas()
        {
            var curso = new Curso(
                "Curso Teste",
                "Descrição ok",
                true,
                DateTime.UtcNow,
                200m
            );

            curso.AdicionarAula( "Aula 1sss", 30, 1, "url1 edsqsadasda");
            curso.AdicionarAula("Aula 2sss", 45, 2, "url2sdasdasdasdasd");

            var result = _mapper.Map<CursoDto>(curso);

            Assert.Equal(2, result.QuantidadeAulas);
            Assert.Equal(75, result.CargaHoraria); // 30 + 45
            Assert.Equal(curso.Titulo, result.Titulo);
            Assert.Equal(curso.Preco, result.Preco);
            Assert.Equal(curso.Ativo, result.Ativo);
            Assert.Equal(curso.DataCriacao, result.DataCriacao);
        }

        [Fact]
        public void Deve_Mapear_CursoDto_Para_Curso_ReverseMap()
        {
            var dto = new CursoDto
            {
                Id = Guid.NewGuid(),
                Titulo = "Curso DTO",
                Preco = 123.45m,
                Ativo = true,
                CargaHoraria = 120,
                QuantidadeAulas = 5,
                DataCriacao = DateTime.UtcNow,
            };

            var result = _mapper.Map<Curso>(dto);

            Assert.Equal(dto.Id, result.Id);
            Assert.Equal(dto.Titulo, result.Titulo);
            Assert.Equal(dto.Preco, result.Preco);
            Assert.Equal(dto.Ativo, result.Ativo);

        }

        [Fact]
        public void Deve_Mapear_Aula_Para_AulaViewModel()
        {
            var aula = new Aula(Guid.NewGuid(), "Descrição teste", 50, 1, "url-test url1sadasdasdasdasdasd");

            var result = _mapper.Map<AulaViewModel>(aula);

            Assert.Equal(aula.CursoId, result.cursoId);
            Assert.Equal(aula.Descricao, result.Descricao);
            Assert.Equal(aula.TempoDeAula, result.TempoDeAula);
            Assert.Equal(aula.OrdemAula, result.OrdemAula);
            Assert.Equal(aula.Url, result.url);
        }

        [Fact]
        public void Deve_Mapear_Aula_Para_AtualizaAulaViewModel()
        {
            var aula = new Aula(Guid.NewGuid(), "Desc teste", 55, 2, "video.comurl1sadasdasdasdasdasd");

            var result = _mapper.Map<AtualizaAulaViewModel>(aula);

            Assert.Equal(aula.Id, result.Id);
            Assert.Equal(aula.CursoId, result.cursoId);
            Assert.Equal(aula.Descricao, result.Descricao);
            Assert.Equal(aula.TempoDeAula, result.TempoDeAula);
            Assert.Equal(aula.OrdemAula, result.OrdemAula);
            Assert.Equal(aula.Url, result.url);
        }

        [Fact]
        public void Deve_Mapear_Aula_Para_AulaDto()
        {
            var aula = new Aula(Guid.NewGuid(), "Aula DTO dddddd", 40, 3, "url-dto url1sadasdasdasdasdasd");

            var result = _mapper.Map<AulaDto>(aula);

            Assert.Equal(aula.Id, result.Id);
            Assert.Equal(aula.CursoId, result.CursoId);
            Assert.Equal(aula.Descricao, result.Descricao);
            Assert.Equal(aula.TempoDeAula, result.TempodeAula);
            Assert.Equal(aula.OrdemAula, result.OrdemAula);
            Assert.Equal(aula.Url, result.Url);
        }

        [Fact]
        public void Deve_Mapear_AulaDto_Para_Aula_ReverseMap()
        {
            var dto = new AulaDto
            {
                Id = Guid.NewGuid(),
                CursoId = Guid.NewGuid(),
                Descricao = "Aula DTOddd",
                TempodeAula = 20,
                OrdemAula = 1,
                Url = "video.com url1sadasdasdasdasdasd"
            };

            var result = _mapper.Map<Aula>(dto);

            Assert.Equal(dto.Id, result.Id);
            Assert.Equal(dto.CursoId, result.CursoId);
            Assert.Equal(dto.Descricao, result.Descricao);
            Assert.Equal(dto.TempodeAula, result.TempoDeAula);
            Assert.Equal(dto.OrdemAula, result.OrdemAula);
            Assert.Equal(dto.Url, result.Url);
        }


    }
}
