using api.Domain.Entities;
using api.Domain.Enum;

namespace Indibnb.Domain.Tests.Helpers;

/// <summary>
/// Fábricas de objetos válidos para os testes, evitando repetir os mesmos dados.
/// </summary>
internal static class DomainFactory
{
    public static readonly DateTime Base = new(2026, 12, 20, 14, 0, 0);

    public static Periodo Periodo(int diasAteEntrada = 0, int diarias = 2)
        => new()
        {
            Entrada = Base.AddDays(diasAteEntrada),
            Saida = Base.AddDays(diasAteEntrada + diarias)
        };

    public static Chacara Chacara(int proprietarioId = 0, int capacidade = 10, decimal diariaBase = 500m)
        => api.Domain.Entities.Chacara.Criar(proprietarioId, "Chácara Recanto", capacidade, diariaBase);

    public static Reserva Reserva(Chacara? chacara = null, int hospedeId = 1, int qtdPessoas = 5, int diarias = 2)
        => api.Domain.Entities.Reserva.Criar(chacara ?? Chacara(), hospedeId, Periodo(diarias: diarias), qtdPessoas, "Aniversário");

    /// <summary>
    /// Os status EmAndamento e Encerrada ainda não possuem transição pública no domínio,
    /// então são atribuídos via reflexão para permitir testar as regras que dependem deles.
    /// </summary>
    public static Reserva ComStatus(this Reserva reserva, StatusReserva status)
    {
        typeof(Reserva).GetProperty(nameof(api.Domain.Entities.Reserva.Status))!.SetValue(reserva, status);
        return reserva;
    }

    public static T ComId<T>(this T entidade, int id) where T : class
    {
        typeof(T).GetProperty("Id")!.SetValue(entidade, id);
        return entidade;
    }
}
