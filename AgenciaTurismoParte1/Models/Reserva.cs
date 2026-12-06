namespace AgenciaTurismoParte1.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; } = null!;
    public DateTime DataReserva { get; set; }

    // Parte 1.4: a reserva publica o alerta; os métodos inscritos recebem o texto pelo delegate Action<string>.
    public event Action<string>? CapacityReached;

    public bool UltrapassaCapacidade(int reservasConfirmadas, PacoteTuristico pacote)
    {
        if (reservasConfirmadas < pacote.CapacidadeMaxima)
        {
            return false;
        }

        // Já não há vaga para esta tentativa. Invoke notifica os inscritos antes de o serviço recusar a reserva.
        CapacityReached?.Invoke($"Capacidade excedida: {pacote.Titulo} ({reservasConfirmadas}/{pacote.CapacidadeMaxima}).");
        return true;
    }
}
