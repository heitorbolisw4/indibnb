using api.Domain.Entities;
using api.Domain.Enum;
using api.Domain.Exceptions;

namespace Indibnb.Domain.Tests.Entities;

public class OcorrenciaTests
{
    [Fact]
    public void Criar_ComDadosValidos_PreenchePropriedadesEDataAtual()
    {
        var antes = DateTime.UtcNow;

        var ocorrencia = Ocorrencia.Criar(TipoOcorrencia.Barulho, "Som alto após as 22h");

        Assert.Equal(TipoOcorrencia.Barulho, ocorrencia.Tipo);
        Assert.Equal("Som alto após as 22h", ocorrencia.Descricao);
        Assert.InRange(ocorrencia.Data, antes, DateTime.UtcNow);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemDescricao_LancaDomainException(string? descricao)
    {
        Assert.Throws<DomainException>(() => Ocorrencia.Criar(TipoOcorrencia.Dano, descricao!));
    }
}
