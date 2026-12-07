namespace api.Domain.Entities;


public class Periodo
{
    public DateTime Entrada { get; set; }
    public DateTime Saida { get; set; }


    public bool SeSobrepoe(Periodo periodo)
        => periodo.Entrada < Saida && periodo.Saida > Entrada;
}