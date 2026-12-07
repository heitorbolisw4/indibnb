using api.Domain.Entities;
using api.Domain.Enum;
using api.Domain.Exceptions;
using Indibnb.Domain.Tests.Helpers;

namespace Indibnb.Domain.Tests.Entities;

public class ReservaTests
{
    // ---------- Criar ----------

    [Fact]
    public void Criar_ComDadosValidos_IniciaPendenteECalculaValorTotal()
    {
        var chacara = DomainFactory.Chacara(diariaBase: 500m).ComId(3);
        var periodo = DomainFactory.Periodo(diarias: 3);

        var reserva = Reserva.Criar(chacara, 9, periodo, 8, "Réveillon");

        Assert.Equal(3, reserva.ChacaraId);
        Assert.Equal(9, reserva.HospedeId);
        Assert.Same(periodo, reserva.Periodo);
        Assert.Equal(8, reserva.QtdPessoas);
        Assert.Equal("Réveillon", reserva.Ocasiao);
        Assert.Equal(1500m, reserva.ValorTotal);
        Assert.Equal(StatusReserva.Pendente, reserva.Status);
        Assert.Null(reserva.Sinal);
        Assert.Empty(reserva.Ocorrencias);
    }

    [Fact]
    public void Criar_PeriodoNoMesmoDia_CobraUmaDiaria()
    {
        var chacara = DomainFactory.Chacara(diariaBase: 400m);
        var entrada = new DateTime(2026, 12, 20, 8, 0, 0);
        var periodo = new Periodo { Entrada = entrada, Saida = entrada.AddHours(10) };

        var reserva = Reserva.Criar(chacara, 1, periodo, 2, "Confraternização");

        Assert.Equal(400m, reserva.ValorTotal);
    }

    [Fact]
    public void Criar_QtdPessoasIgualACapacidade_Permite()
    {
        var reserva = DomainFactory.Reserva(DomainFactory.Chacara(capacidade: 10), qtdPessoas: 10);

        Assert.Equal(10, reserva.QtdPessoas);
    }

    [Fact]
    public void Criar_ChacaraNula_LancaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Reserva.Criar(null!, 1, DomainFactory.Periodo(), 2, "Festa"));
    }

    [Fact]
    public void Criar_PeriodoNulo_LancaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            Reserva.Criar(DomainFactory.Chacara(), 1, null!, 2, "Festa"));
    }

    [Theory]
    [InlineData(0)]   // saída igual à entrada
    [InlineData(-1)]  // saída antes da entrada
    public void Criar_SaidaNaoPosteriorAEntrada_LancaArgumentException(int dias)
    {
        var periodo = new Periodo { Entrada = DomainFactory.Base, Saida = DomainFactory.Base.AddDays(dias) };

        var ex = Assert.Throws<ArgumentException>(() =>
            Reserva.Criar(DomainFactory.Chacara(), 1, periodo, 2, "Festa"));
        Assert.Equal("periodo", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Criar_QtdPessoasMenorOuIgualAZero_LancaArgumentOutOfRangeException(int qtd)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Reserva.Criar(DomainFactory.Chacara(), 1, DomainFactory.Periodo(), qtd, "Festa"));
    }

    [Fact]
    public void Criar_QtdPessoasAcimaDaCapacidade_LancaInvalidOperationException()
    {
        var chacara = DomainFactory.Chacara(capacidade: 10);

        Assert.Throws<InvalidOperationException>(() =>
            Reserva.Criar(chacara, 1, DomainFactory.Periodo(), 11, "Festa"));
    }

    // ---------- ConfirmarSinal ----------

    [Fact]
    public void ConfirmarSinal_ReservaPendente_RegistraSinalEConfirma()
    {
        var reserva = DomainFactory.Reserva(); // valor total 1000

        reserva.ConfirmarSinal(300m);

        Assert.Equal(StatusReserva.Confirmada, reserva.Status);
        Assert.NotNull(reserva.Sinal);
        Assert.Equal(300m, reserva.Sinal!.Valor);
    }

    [Fact]
    public void ConfirmarSinal_ValorIgualAoTotal_Permite()
    {
        var reserva = DomainFactory.Reserva();

        reserva.ConfirmarSinal(reserva.ValorTotal);

        Assert.Equal(StatusReserva.Confirmada, reserva.Status);
    }

    [Fact]
    public void ConfirmarSinal_ValorMaiorQueTotal_LancaInvalidOperationException()
    {
        var reserva = DomainFactory.Reserva();

        Assert.Throws<InvalidOperationException>(() => reserva.ConfirmarSinal(reserva.ValorTotal + 1));
        Assert.Equal(StatusReserva.Pendente, reserva.Status);
        Assert.Null(reserva.Sinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void ConfirmarSinal_ValorMenorOuIgualAZero_LancaDomainExceptionEMantemPendente(decimal valor)
    {
        var reserva = DomainFactory.Reserva();

        Assert.Throws<DomainException>(() => reserva.ConfirmarSinal(valor));
        Assert.Equal(StatusReserva.Pendente, reserva.Status);
    }

    [Theory]
    [InlineData(StatusReserva.Confirmada)]
    [InlineData(StatusReserva.EmAndamento)]
    [InlineData(StatusReserva.Encerrada)]
    [InlineData(StatusReserva.Cancelada)]
    [InlineData(StatusReserva.Recusada)]
    public void ConfirmarSinal_ReservaNaoPendente_LancaInvalidOperationException(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);

        Assert.Throws<InvalidOperationException>(() => reserva.ConfirmarSinal(100m));
    }

    // ---------- Cancelar ----------

    [Theory]
    [InlineData(StatusReserva.Pendente)]
    [InlineData(StatusReserva.Confirmada)]
    public void Cancelar_ReservaPendenteOuConfirmada_Cancela(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);

        reserva.Cancelar();

        Assert.Equal(StatusReserva.Cancelada, reserva.Status);
    }

    [Fact]
    public void Cancelar_AposConfirmarSinal_Cancela()
    {
        var reserva = DomainFactory.Reserva();
        reserva.ConfirmarSinal(100m);

        reserva.Cancelar();

        Assert.Equal(StatusReserva.Cancelada, reserva.Status);
    }

    [Theory]
    [InlineData(StatusReserva.EmAndamento)]
    [InlineData(StatusReserva.Encerrada)]
    [InlineData(StatusReserva.Cancelada)]
    [InlineData(StatusReserva.Recusada)]
    public void Cancelar_ReservaEmOutroStatus_LancaInvalidOperationException(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);

        Assert.Throws<InvalidOperationException>(reserva.Cancelar);
        Assert.Equal(status, reserva.Status);
    }

    // ---------- Recusar ----------

    [Fact]
    public void Recusar_ReservaPendente_Recusa()
    {
        var reserva = DomainFactory.Reserva();

        reserva.Recusar();

        Assert.Equal(StatusReserva.Recusada, reserva.Status);
    }

    [Theory]
    [InlineData(StatusReserva.Confirmada)]
    [InlineData(StatusReserva.EmAndamento)]
    [InlineData(StatusReserva.Encerrada)]
    [InlineData(StatusReserva.Cancelada)]
    [InlineData(StatusReserva.Recusada)]
    public void Recusar_ReservaNaoPendente_LancaInvalidOperationException(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);

        Assert.Throws<InvalidOperationException>(reserva.Recusar);
        Assert.Equal(status, reserva.Status);
    }

    // ---------- RegistrarOcorrencia ----------

    [Theory]
    [InlineData(StatusReserva.Confirmada)]
    [InlineData(StatusReserva.EmAndamento)]
    public void RegistrarOcorrencia_ReservaConfirmadaOuEmAndamento_Adiciona(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);
        var ocorrencia = Ocorrencia.Criar(TipoOcorrencia.Barulho, "Som alto");

        reserva.RegistrarOcorrencia(ocorrencia);

        Assert.Same(ocorrencia, Assert.Single(reserva.Ocorrencias));
    }

    [Theory]
    [InlineData(StatusReserva.Pendente)]
    [InlineData(StatusReserva.Encerrada)]
    [InlineData(StatusReserva.Cancelada)]
    [InlineData(StatusReserva.Recusada)]
    public void RegistrarOcorrencia_ReservaEmOutroStatus_LancaInvalidOperationException(StatusReserva status)
    {
        var reserva = DomainFactory.Reserva().ComStatus(status);
        var ocorrencia = Ocorrencia.Criar(TipoOcorrencia.Dano, "Janela quebrada");

        Assert.Throws<InvalidOperationException>(() => reserva.RegistrarOcorrencia(ocorrencia));
        Assert.Empty(reserva.Ocorrencias);
    }

    [Fact]
    public void RegistrarOcorrencia_Nula_LancaArgumentNullException()
    {
        var reserva = DomainFactory.Reserva().ComStatus(StatusReserva.Confirmada);

        Assert.Throws<ArgumentNullException>(() => reserva.RegistrarOcorrencia(null!));
    }

    [Fact]
    public void Ocorrencias_NaoPodeSerAlteradaExternamente()
    {
        var reserva = DomainFactory.Reserva();

        Assert.IsNotType<List<Ocorrencia>>(reserva.Ocorrencias);
    }
}
