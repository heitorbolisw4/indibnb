using api.Domain.Entities;
using api.Domain.Exceptions;

namespace Indibnb.Domain.Tests.Entities;

public class ChacaraTests
{
    [Fact]
    public void Criar_ComDadosValidos_PreenchePropriedades()
    {
        var chacara = Chacara.Criar(7, "Chácara Recanto", 20, 750m);

        Assert.Equal(7, chacara.ProprietarioId);
        Assert.Equal("Chácara Recanto", chacara.Nome);
        Assert.Equal(20, chacara.Capacidade);
        Assert.Equal(750m, chacara.DiariaBase);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemNome_LancaArgumentException(string? nome)
    {
        var ex = Assert.Throws<ArgumentException>(() => Chacara.Criar(1, nome!, 10, 500m));
        Assert.Equal("nome", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Criar_CapacidadeMenorOuIgualAZero_LancaDomainException(int capacidade)
    {
        Assert.Throws<DomainException>(() => Chacara.Criar(1, "Chácara", capacidade, 500m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Criar_DiariaMenorOuIgualAZero_LancaDomainException(decimal diaria)
    {
        Assert.Throws<DomainException>(() => Chacara.Criar(1, "Chácara", 10, diaria));
    }
}
