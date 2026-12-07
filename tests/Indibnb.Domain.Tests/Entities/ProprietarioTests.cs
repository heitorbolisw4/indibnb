using api.Domain.Entities;
using api.Domain.Enum;
using api.Domain.Exceptions;
using Indibnb.Domain.Tests.Helpers;

namespace Indibnb.Domain.Tests.Entities;

public class ProprietarioTests
{
    private static Proprietario CriarProprietario(int id = 1)
        => Proprietario.Criar(10, "Luciane", "11988887777").ComId(id);

    /// <summary>Proprietário com uma chácara cadastrada e uma reserva encerrada nela.</summary>
    private static (Proprietario proprietario, Reserva reserva) CenarioAvaliacao(StatusReserva status = StatusReserva.Encerrada)
    {
        var proprietario = CriarProprietario(id: 1);
        var chacara = DomainFactory.Chacara(proprietarioId: 1).ComId(5);
        proprietario.CadastraChacara(chacara);

        var reserva = DomainFactory.Reserva(chacara, hospedeId: 42).ComId(99).ComStatus(status);
        return (proprietario, reserva);
    }

    // ---------- Criar ----------

    [Fact]
    public void Criar_ComDadosValidos_PreenchePropriedades()
    {
        var proprietario = Proprietario.Criar(10, "Luciane", "11988887777");

        Assert.Equal(10, proprietario.UserId);
        Assert.Equal("Luciane", proprietario.Nome);
        Assert.Equal("11988887777", proprietario.Telefone);
        Assert.Empty(proprietario.Chacaras);
        Assert.Empty(proprietario.Avaliacoes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_SemNome_LancaDomainException(string? nome)
    {
        Assert.Throws<DomainException>(() => Proprietario.Criar(10, nome!, "11988887777"));
    }

    // ---------- CadastraChacara ----------

    [Fact]
    public void CadastraChacara_DoProprioProprietario_Adiciona()
    {
        var proprietario = CriarProprietario(id: 1);
        var chacara = DomainFactory.Chacara(proprietarioId: 1);

        proprietario.CadastraChacara(chacara);

        Assert.Same(chacara, Assert.Single(proprietario.Chacaras));
    }

    [Fact]
    public void CadastraChacara_DeOutroProprietario_LancaInvalidOperationException()
    {
        var proprietario = CriarProprietario(id: 1);
        var chacara = DomainFactory.Chacara(proprietarioId: 2);

        Assert.Throws<InvalidOperationException>(() => proprietario.CadastraChacara(chacara));
        Assert.Empty(proprietario.Chacaras);
    }

    [Fact]
    public void CadastraChacara_Nula_LancaArgumentNullException()
    {
        var proprietario = CriarProprietario();

        Assert.Throws<ArgumentNullException>(() => proprietario.CadastraChacara(null!));
    }

    // ---------- Avaliar ----------

    [Fact]
    public void Avaliar_ReservaEncerradaDeChacaraPropria_CriaEGuardaAvaliacao()
    {
        var (proprietario, reserva) = CenarioAvaliacao();

        var avaliacao = proprietario.Avaliar(reserva, 2, "Som alto até de madrugada");

        Assert.Equal(1, avaliacao.ProprietarioId);
        Assert.Equal(42, avaliacao.HospedeId);
        Assert.Equal(99, avaliacao.ReservaId);
        Assert.Equal(2, avaliacao.Nota);
        Assert.Equal("Som alto até de madrugada", avaliacao.Observacao);
        Assert.Same(avaliacao, Assert.Single(proprietario.Avaliacoes));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Avaliar_NotaNosLimites_Permite(int nota)
    {
        var (proprietario, reserva) = CenarioAvaliacao();

        var avaliacao = proprietario.Avaliar(reserva, nota, "ok");

        Assert.Equal(nota, avaliacao.Nota);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Avaliar_NotaForaDoIntervalo_LancaDomainException(int nota)
    {
        var (proprietario, reserva) = CenarioAvaliacao();

        Assert.Throws<DomainException>(() => proprietario.Avaliar(reserva, nota, "obs"));
        Assert.Empty(proprietario.Avaliacoes);
    }

    [Fact]
    public void Avaliar_ReservaDeChacaraDeOutroProprietario_LancaDomainException()
    {
        var (proprietario, _) = CenarioAvaliacao();
        var outraChacara = DomainFactory.Chacara(proprietarioId: 2).ComId(77);
        var reserva = DomainFactory.Reserva(outraChacara).ComStatus(StatusReserva.Encerrada);

        Assert.Throws<DomainException>(() => proprietario.Avaliar(reserva, 4, "obs"));
        Assert.Empty(proprietario.Avaliacoes);
    }

    [Theory]
    [InlineData(StatusReserva.Pendente)]
    [InlineData(StatusReserva.Confirmada)]
    [InlineData(StatusReserva.EmAndamento)]
    [InlineData(StatusReserva.Cancelada)]
    [InlineData(StatusReserva.Recusada)]
    public void Avaliar_ReservaNaoEncerrada_LancaDomainException(StatusReserva status)
    {
        var (proprietario, reserva) = CenarioAvaliacao(status);

        Assert.Throws<DomainException>(() => proprietario.Avaliar(reserva, 4, "obs"));
        Assert.Empty(proprietario.Avaliacoes);
    }
}
