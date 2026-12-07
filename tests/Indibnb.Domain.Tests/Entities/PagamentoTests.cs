using api.Domain.Entities;
using api.Domain.Exceptions;

namespace Indibnb.Domain.Tests.Entities;

public class PagamentoTests
{
    [Fact]
    public void Criar_ComValorValido_PreenchePropriedadesEDataAtual()
    {
        var antes = DateTime.UtcNow;

        var pagamento = Pagamento.Criar(250m);

        Assert.Equal(250m, pagamento.Valor);
        Assert.InRange(pagamento.Data, antes, DateTime.UtcNow);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Criar_ValorMenorOuIgualAZero_LancaDomainException(decimal valor)
    {
        Assert.Throws<DomainException>(() => Pagamento.Criar(valor));
    }
}
