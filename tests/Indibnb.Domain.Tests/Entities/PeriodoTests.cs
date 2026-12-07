using api.Domain.Entities;

namespace Indibnb.Domain.Tests.Entities;

public class PeriodoTests
{
    private static readonly DateTime D = new(2026, 12, 1);

    private static Periodo P(int entrada, int saida)
        => new() { Entrada = D.AddDays(entrada), Saida = D.AddDays(saida) };

    [Fact]
    public void SeSobrepoe_PeriodoTotalmenteAntes_RetornaFalse()
    {
        Assert.False(P(10, 15).SeSobrepoe(P(1, 5)));
    }

    [Fact]
    public void SeSobrepoe_PeriodoTotalmenteDepois_RetornaFalse()
    {
        Assert.False(P(1, 5).SeSobrepoe(P(10, 15)));
    }

    [Fact]
    public void SeSobrepoe_PeriodoQueComecaAntesETerminaDentro_RetornaTrue()
    {
        Assert.True(P(5, 10).SeSobrepoe(P(3, 7)));
    }

    [Fact]
    public void SeSobrepoe_PeriodoQueComecaDentroETerminaDepois_RetornaTrue()
    {
        Assert.True(P(5, 10).SeSobrepoe(P(8, 12)));
    }

    [Fact]
    public void SeSobrepoe_PeriodoContidoNoOutro_RetornaTrue()
    {
        Assert.True(P(1, 10).SeSobrepoe(P(3, 5)));
    }

    [Fact]
    public void SeSobrepoe_PeriodoQueContemOOutro_RetornaTrue()
    {
        Assert.True(P(3, 5).SeSobrepoe(P(1, 10)));
    }

    [Fact]
    public void SeSobrepoe_PeriodosIguais_RetornaTrue()
    {
        Assert.True(P(1, 5).SeSobrepoe(P(1, 5)));
    }

    [Fact]
    public void SeSobrepoe_EhSimetrico()
    {
        var a = P(1, 6);
        var b = P(4, 9);

        Assert.Equal(a.SeSobrepoe(b), b.SeSobrepoe(a));
    }
}
