namespace AgenciaTurismoParte1.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; } = null!;
    public DateTime DataReserva { get; set; }

    public event Action<string>? CapacityReached;

    public bool UltrapassaCapacidade(int reservasConfirmadas, PacoteTuristico pacote)
    {
        if (reservasConfirmadas < pacote.CapacidadeMaxima)
        {
            return false;
        }

        CapacityReached?.Invoke($"Capacidade excedida: {pacote.Titulo} ({reservasConfirmadas}/{pacote.CapacidadeMaxima}).");
        return true;
    }
}
