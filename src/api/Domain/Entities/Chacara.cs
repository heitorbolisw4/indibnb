using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Chacara
{
    private Chacara(int proprietarioId, string nome, int capacidade, decimal diariaBase)
    {
        ProprietarioId = proprietarioId;
        Nome = nome;
        Capacidade = capacidade;
        DiariaBase = diariaBase;
    }

    public int Id { get; private set; }
    public int ProprietarioId { get; private set; }
    public string Nome { get; private set; }
    public int Capacidade { get; private set; }
    public decimal DiariaBase { get; private set; }

    public static Chacara Criar(int proprietarioId, string nome, int capacidade, decimal diariaBase)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        if (capacidade <= 0)
            throw new DomainException("Capacidade deve ser maior que zero.");
        if (diariaBase <= 0)
            throw new DomainException("Diária deve ser maior que zero.");

        return new Chacara(proprietarioId, nome, capacidade, diariaBase);
    }
}
