using api.Domain.Enum;

namespace api.Domain.Entities;



public class Reserva
{
    private readonly List<Ocorrencia> _ocorrencias = [];

    private Reserva(int id, int chacaraId, int hospedeId, Periodo periodo, int qtdPessoas, string ocasiao, decimal valorTotal, StatusReserva status)
    {
        Id = id;
        ChacaraId = chacaraId;
        HospedeId = hospedeId;
        Periodo = periodo;
        QtdPessoas = qtdPessoas;
        Ocasiao = ocasiao;
        ValorTotal = valorTotal;
        Status = status;
    }

    public int Id { get; private set; }
    public int ChacaraId { get; private set; }
    public int HospedeId { get; private set; }
    public Periodo Periodo { get; private set; }
    public int QtdPessoas { get; private set; }
    public string Ocasiao { get; private set; }
    public decimal ValorTotal { get; private set; }
    public StatusReserva Status { get; private set; } = StatusReserva.Pendente;
    public Pagamento? Sinal { get; private set; }

    public IReadOnlyCollection<Ocorrencia> Ocorrencias => _ocorrencias.AsReadOnly();

    public static Reserva Criar(Chacara chacara, int hospedeId, Periodo periodo, int qtdPessoas, string ocasiao)
    {
        ArgumentNullException.ThrowIfNull(chacara);
        ArgumentNullException.ThrowIfNull(periodo);

        if (periodo.Saida <= periodo.Entrada)
            throw new ArgumentException("A saída deve ser posterior à entrada.", nameof(periodo));
        if (qtdPessoas <= 0)
            throw new ArgumentOutOfRangeException(nameof(qtdPessoas), "Quantidade de pessoas deve ser maior que zero.");
        if (qtdPessoas > chacara.Capacidade)
            throw new InvalidOperationException("Quantidade de pessoas excede a capacidade da chácara.");

        var diarias = Math.Max(1, (periodo.Saida.Date - periodo.Entrada.Date).Days);
        var valorTotal = chacara.DiariaBase * diarias;

        return new Reserva(0, chacara.Id, hospedeId, periodo, qtdPessoas, ocasiao, valorTotal, StatusReserva.Pendente);
    }

    public void ConfirmarSinal(decimal valor)
    {
        if (Status != StatusReserva.Pendente)
            throw new InvalidOperationException("Só é possível confirmar o sinal de reservas pendentes.");
        if (valor > ValorTotal)
            throw new InvalidOperationException("O sinal não pode ser maior que o valor total.");

        Sinal = Pagamento.Criar(valor);
        Status = StatusReserva.Confirmada;
    }

    public void Cancelar()
    {
        if (Status is not (StatusReserva.Pendente or StatusReserva.Confirmada))
            throw new InvalidOperationException("Só é possível cancelar reservas pendentes ou confirmadas.");

        Status = StatusReserva.Cancelada;
    }

    public void Recusar()
    {
        if (Status != StatusReserva.Pendente)
            throw new InvalidOperationException("Só é possível recusar reservas pendentes.");

        Status = StatusReserva.Recusada;
    }

    public void RegistrarOcorrencia(Ocorrencia ocorrencia)
    {
        ArgumentNullException.ThrowIfNull(ocorrencia);

        if (Status is not (StatusReserva.Confirmada or StatusReserva.EmAndamento))
            throw new InvalidOperationException("Ocorrências só podem ser registradas em reservas confirmadas ou em andamento.");

        _ocorrencias.Add(ocorrencia);
    }
}
