using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Pagamento
{
    private Pagamento(decimal valor, DateTime data)
    {
        Valor = valor;
        Data = data;
    }

    public decimal Valor { get; private set; }
    public DateTime Data { get; private set; }

    public static Pagamento Criar(decimal valor)
    {
        if (valor <= 0)
            throw new DomainException("Valor deve ser maior que zero.");

        return new Pagamento(valor, DateTime.UtcNow);
    }
}
