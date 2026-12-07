using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Hospede
{
    private Hospede(string nome, string telefone)
    {
        Nome = nome;
        Telefone = telefone;
    }

    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Telefone { get; private set; }

    public static Hospede Criar(string nome, string telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome é obrigatório.");

        return new Hospede(nome, telefone);
    }
}
