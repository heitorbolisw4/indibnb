using api.Domain.Enum;
using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Proprietario
{
    private readonly List<Chacara> _chacaras = [];
    private readonly List<Avaliacao> _avaliacoes = [];

    private Proprietario(int userId, string nome, string telefone)
    {

        UserId = userId;
        Nome = nome;
        Telefone = telefone;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Nome { get; private set; }
    public string Telefone { get; private set; }

    public IReadOnlyCollection<Chacara> Chacaras => _chacaras.AsReadOnly();
    public IReadOnlyCollection<Avaliacao> Avaliacoes => _avaliacoes.AsReadOnly();

    public static Proprietario Criar(int userId, string nome, string telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome é obrigatório.");

        return new Proprietario(userId, nome, telefone);
    }

    public void CadastraChacara(Chacara chacara)
    {
        ArgumentNullException.ThrowIfNull(chacara);

        if (chacara.ProprietarioId != Id)
            throw new InvalidOperationException("A chácara pertence a outro proprietário.");

        _chacaras.Add(chacara);
    }

    public Avaliacao Avaliar(Reserva reserva, int nota, string obs)
    {

        if (!_chacaras.Any(c => c.Id == reserva.ChacaraId))
            throw new DomainException("A reserva não é de uma chácara deste proprietário.");
        if (reserva.Status != StatusReserva.Encerrada)
            throw new DomainException("Só é possível avaliar reservas encerradas.");

        var avaliacao = Avaliacao.Criar(Id, reserva.HospedeId, reserva.Id, nota, obs);
        _avaliacoes.Add(avaliacao);
        return avaliacao;
    }
}
