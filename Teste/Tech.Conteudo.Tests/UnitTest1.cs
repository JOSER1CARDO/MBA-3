using Tech.Conteudo.Domain.Entities;
using Tech.Core.DomainObjects;

namespace Tech.Conteudo.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Produto_Validar_ValidacoesDevemRetornarExceptions()
        {

            var ex = Assert.Throws<DomainException>(() =>
               new Curso(string.Empty, string.Empty, true, DateTime.Now, 0)
             );Assert.Equal("O campo Titulo do curso não pode estar vazio", ex.Message);


            ex = Assert.Throws<DomainException>(() =>
               new Curso("UM TITULO QUALQUER", string.Empty, true, DateTime.Now, 0)
             ); Assert.Equal("O campo Titulo do curso não pode estar vazio", ex.Message);





        }
    }
}