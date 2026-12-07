using api.Domain.Entities;
using api.Domain.Exceptions;

namespace Indibnb.Domain.Tests.Entities;

public class HospedeTests
{
    [Fact]
    public void Criar_ComDadosValidos_PreenchePropriedades()
    {
        var hospede = Hospede.Criar("José", "11999999999");

        Assert.Equal("José", hospede.Nome);
        Assert.Equal("11999999999", hospede.Telefone);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemNome_LancaDomainException(string? nome)
    {
        Assert.Throws<DomainException>(() => Hospede.Criar(nome!, "11999999999"));
    }
}
