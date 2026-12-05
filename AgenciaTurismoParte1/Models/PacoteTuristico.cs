namespace AgenciaTurismoParte1.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public int CapacidadeMaxima { get; set; }
    public decimal Preco { get; set; }
    public List<Destino> Destinos { get; set; } = [];
    public List<Reserva> Reservas { get; set; } = [];
}
