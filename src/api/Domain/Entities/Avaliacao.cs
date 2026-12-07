using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Avaliacao
{
    private Avaliacao(int proprietarioId, int hospedeId, int reservaId, int nota, string observacao)
    {
        ProprietarioId = proprietarioId;
        HospedeId = hospedeId;
        ReservaId = reservaId;
        Nota = nota;
        Observacao = observacao;
    }

    public int Id { get; private set; }
    public int ProprietarioId { get; private set; }
    public int HospedeId { get; private set; }
    public int ReservaId { get; private set; }
    public int Nota { get; private set; }
    public string Observacao { get; private set; }

    internal static Avaliacao Criar(int proprietarioId, int hospedeId, int reservaId, int nota, string observacao)
    {
        if (nota is < 1 or > 5)
            throw new DomainException("Nota deve ser entre 1 e 5.");

        return new Avaliacao(proprietarioId, hospedeId, reservaId, nota, observacao);
    }
}
