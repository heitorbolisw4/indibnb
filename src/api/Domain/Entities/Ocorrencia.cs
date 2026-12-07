using api.Domain.Enum;
using api.Domain.Exceptions;

namespace api.Domain.Entities;


public class Ocorrencia
{
    private Ocorrencia(TipoOcorrencia tipo, string descricao, DateTime data)
    {
        Tipo = tipo;
        Descricao = descricao;
        Data = data;
    }

    public TipoOcorrencia Tipo { get; private set; }
    public string Descricao { get; private set; }
    public DateTime Data { get; private set; }

    public static Ocorrencia Criar(TipoOcorrencia tipo, string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new DomainException("Descrição é obrigatória.");

        return new Ocorrencia(tipo, descricao, DateTime.UtcNow);
    }
}
