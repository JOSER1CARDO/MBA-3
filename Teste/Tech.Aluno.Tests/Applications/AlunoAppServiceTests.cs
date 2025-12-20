using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Application.Services;
using Tech.Aluno.Application.ViewModel;
using Tech.Aluno.Domain.Interface;
using Tech.Core.DomainObjects;
using Tech.Core.SharedDTO.Aluno;

namespace Tech.Aluno.Tests.Applications
{
    public class AlunoAppServiceTests
    {
        private readonly Mock<IAlunoRepository> _repo;
        private readonly IMapper _mapper;
        private readonly AlunoAppService _service;

        public AlunoAppServiceTests()
        {
            _repo = new Mock<IAlunoRepository>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<AlunoViewModel, Domain.Entities.Aluno>()
                   .ConstructUsing(src => new Domain.Entities.Aluno(
                       Guid.NewGuid(),
                       src.Nome!,
                       src.Email!,
                       src.Ativo,
                       src.Adm,
                       DateTime.Now));

                cfg.CreateMap<AtualizarAlunoViewModel, Domain.Entities.Aluno>()
                   .ConstructUsing(src => new Domain.Entities.Aluno(
                       src.Id,
                       src.Nome!,
                       src.Email!,
                       src.Ativo,
                       src.Adm,
                       DateTime.Now));

                cfg.CreateMap<Domain.Entities.Aluno, AlunoDto>();
            });

            _mapper = mapperConfig.CreateMapper();
            _service = new AlunoAppService(_repo.Object, _mapper);
        }

        [Fact]
        public async Task CadastrarAlunoAsync_DeveCadastrar_QuandoEmailNaoExiste()
        {
            var view = new AlunoViewModel
            {
                Nome = "José",
                Email = "jose@test.com",
                Ativo = true,
                Adm = false
            };

            _repo.Setup(r => r.ExisteEmailAsync(view.Email)).ReturnsAsync(false);
            _repo.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            var id = await _service.CadastrarAlunoAsync(view);

            Assert.NotEqual(Guid.Empty, id);
            _repo.Verify(r => r.AdicionarAsync(It.IsAny<Domain.Entities.Aluno>()), Times.Once);
            _repo.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task CadastrarAlunoAsync_DeveLancarErro_QuandoEmailJaExiste()
        {
            var view = new AlunoViewModel
            {
                Nome = "José",
                Email = "duplicado@test.com",
                Ativo = true,
                Adm = true
            };

            _repo.Setup(r => r.ExisteEmailAsync(view.Email)).ReturnsAsync(true);

            await Assert.ThrowsAsync<DomainException>(() =>
                _service.CadastrarAlunoAsync(view)
            );
        }

        [Fact]
        public async Task AtualizarAlunoAsync_DeveAtualizarComSucesso()
        {
            var alunoId = Guid.NewGuid();

            var alunoExistente = new Domain.Entities.Aluno(
                alunoId, "José", "old@mail.com", true, false, DateTime.Now);

            var alunoMesmoEmail = alunoExistente; // email pertence ao mesmo aluno

            _repo.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(alunoExistente);
            _repo.Setup(r => r.ObterPorEmailAsync("novo@mail.com")).ReturnsAsync(alunoMesmoEmail);
            _repo.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            var dto = new AtualizarAlunoViewModel
            {
                Id = alunoId,
                Nome = "José atualizado",
                Email = "novo@mail.com",
                Ativo = true,
                Adm = false
            };

            await _service.AtualizarAlunoAsync(alunoId, dto);

            _repo.Verify(r => r.AtualizarAsync(It.IsAny<Domain.Entities.Aluno>()), Times.Once);
            _repo.Verify(r => r.UnitOfWork.Commit(), Times.Once);
        }

        [Fact]
        public async Task AtualizarAlunoAsync_DeveErro_QuandoAlunoNaoExiste()
        {
            _repo.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>()))
                 .ReturnsAsync((Domain.Entities.Aluno?)null);

            var dto = new AtualizarAlunoViewModel
            {
                Id = Guid.NewGuid(),
                Nome = "Teste",
                Email = "email@mail.com",
                Ativo = true,
                Adm = false
            };

            await Assert.ThrowsAsync<DomainException>(() =>
                _service.AtualizarAlunoAsync(dto.Id, dto)
            );
        }

        [Fact]
        public async Task AtualizarAlunoAsync_DeveErro_QuandoEmailPertenceAOutroAluno()
        {
            var id = Guid.NewGuid();

            var alunoExistente = new Domain.Entities.Aluno(id, "José", "old@mail.com", true, false, DateTime.Now);

            var outroAluno = new Domain.Entities.Aluno(Guid.NewGuid(), "Outro", "novo@mail.com", true, false, DateTime.Now);

            _repo.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync(alunoExistente);
            _repo.Setup(r => r.ObterPorEmailAsync("novo@mail.com")).ReturnsAsync(outroAluno);

            var dto = new AtualizarAlunoViewModel
            {
                Id = id,
                Nome = "José",
                Email = "novo@mail.com",
                Ativo = true,
                Adm = true
            };

            await Assert.ThrowsAsync<DomainException>(() =>
                _service.AtualizarAlunoAsync(id, dto)
            );
        }

        [Fact]
        public async Task DesativarAlunoAsync_DeveDesativarAluno()
        {
            var id = Guid.NewGuid();

            var aluno = new Domain.Entities.Aluno(id, "José", "email@mail.com", true, false, DateTime.Now);

            _repo.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync(aluno);
            _repo.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            var result = await _service.DesativarAlunoAsync(id);

            Assert.False(result.Ativo);
            _repo.Verify(r => r.AtualizarAsync(It.IsAny<Domain.Entities.Aluno>()), Times.Once);
        }

        [Fact]
        public async Task AtivarAlunoAsync_DeveAtivarAluno()
        {
            var id = Guid.NewGuid();

            var aluno = new Domain.Entities.Aluno(id, "José", "mail@mail.com", false, false, DateTime.Now);

            _repo.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync(aluno);
            _repo.Setup(r => r.UnitOfWork.Commit()).ReturnsAsync(true);

            var result = await _service.AtivarAlunoAsync(id);

            Assert.True(result.Ativo);
            _repo.Verify(r => r.AtualizarAsync(aluno), Times.Once);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarAluno()
        {
            var id = Guid.NewGuid();

            var aluno = new Domain.Entities.Aluno(id, "José", "mail@mail.com", true, false, DateTime.Now);

            _repo.Setup(r => r.ObterPorIdAsync(id)).ReturnsAsync(aluno);

            var result = await _service.ObterPorIdAsync(id);

            Assert.Equal(id, result.Id);
            Assert.Equal("José", result.Nome);
            Assert.Equal("mail@mail.com", result.Email);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveErro_QuandoNaoEncontrado()
        {
            _repo.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>()))
                 .ReturnsAsync((Domain.Entities.Aluno?)null);

            await Assert.ThrowsAsync<DomainException>(() =>
                _service.ObterPorIdAsync(Guid.NewGuid())
            );
        }

    }
}
