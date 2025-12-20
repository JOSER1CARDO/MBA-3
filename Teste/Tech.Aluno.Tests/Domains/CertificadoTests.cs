using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Domain.Entities;
using Tech.Core.DomainObjects;

namespace Tech.Aluno.Tests.Domains
{
    public class CertificadoTests
    {
        private readonly Guid _matriculaIdValido = Guid.NewGuid();

        private Certificado CriarCertificadoValido()
        {
            return new Certificado(_matriculaIdValido);
        }

        [Fact]
        public void Constructor_DeveCriarCertificadoValido()
        {
            var certificado = CriarCertificadoValido();

            certificado.MatriculaId.Should().Be(_matriculaIdValido);
        }

        [Fact]
        public void Constructor_DeveLancarExcecao_QuandoMatriculaIdInvalido()
        {
            Action act = () => new Certificado(Guid.Empty);

            act.Should().Throw<DomainException>()
                .WithMessage("O ID da matrícula não pode estar vazio.");
        }

        [Fact]
        public void CriarData_DeveDefinirDataCertificadoParaAgora()
        {
            var certificado = CriarCertificadoValido();
            certificado.CriarData();

            certificado.DataCertificado.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(2));
        }

        [Fact]
        public void Path_DeveDefinirCertificadoPath()
        {
            var certificado = CriarCertificadoValido();
            certificado.Path();

            certificado.CertificadoPath.Should().NotBeNullOrEmpty();
            certificado.CertificadoPath.Should().StartWith("https://");
        }

        [Fact]
        public void SetarMatricula_DeveDefinirMatriculaId()
        {
            var certificado = new Certificado();
            var novoId = Guid.NewGuid();
            certificado.SetarMatricula(novoId);

            certificado.MatriculaId.Should().Be(novoId);
        }

        [Fact]
        public void ValidarCertificado_DeveLancarExcecao_QuandoPathInvalido()
        {
            var certificado = CriarCertificadoValido();
            string pathInvalido = "123"; 

            Action act = () => certificado.ValidarCertificado(_certificadoPath: pathInvalido);

            act.Should().Throw<DomainException>()
                .WithMessage("O caminho do certificado deve ter entre 10 e 2000 caracteres.");
        }

        [Fact]
        public void ToString_DeveRetornarFormatoEsperado_QuandoPathDefinido()
        {
            var certificado = CriarCertificadoValido();
            certificado.Path();
            certificado.CriarData();

            var esperado = $"Certificado: MatriculaId={certificado.MatriculaId}, DataCertificado={certificado.DataCertificado:dd/MM/yyyy}, Path={certificado.CertificadoPath}";

            certificado.ToString().Should().Be(esperado);
        }

        [Fact]
        public void ToString_DeveRetornarFormatoEsperado_QuandoPathNaoDefinido()
        {
            var certificado = CriarCertificadoValido();
            certificado.CriarData();

            var esperado = $"Certificado: MatriculaId={certificado.MatriculaId}, DataCertificado={certificado.DataCertificado:dd/MM/yyyy}, Path=Não definido";

            certificado.ToString().Should().Be(esperado);
        }
    }
}
