using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Services;

public class ReservaService(AgenciaTurismoContext contexto, RegistroOperacoes registro)
{
    public async Task<string?> ReservarAsync(int clienteId, int pacoteId)
    {
        if (!await contexto.Clientes.AnyAsync(cliente => cliente.Id == clienteId))
        {
            return "Selecione um cliente válido.";
        }

        await using var transacao = await contexto.Database.BeginTransactionAsync();

        // Serializa a conferência e a gravação para um mesmo pacote.
        var pacote = await contexto.PacotesTuristicos
            .FromSqlInterpolated($"SELECT * FROM [PacotesTuristicos] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {pacoteId}")
            .AsNoTracking()
            .SingleOrDefaultAsync();

        if (pacote is null || pacote.DataInicio.Date <= DateTime.Today)
        {
            return "Selecione um pacote com saída em data futura.";
        }

        var reservas = contexto.Reservas.Where(reserva => reserva.PacoteTuristicoId == pacoteId);
        if (await reservas.AnyAsync(reserva => reserva.ClienteId == clienteId))
        {
            return "Este cliente já reservou esse pacote.";
        }

        var tentativa = new Reserva
        {
            ClienteId = clienteId,
            PacoteTuristicoId = pacoteId,
            DataReserva = DateTime.Now
        };

        tentativa.CapacityReached += registro.LogToConsole;
        if (tentativa.UltrapassaCapacidade(await reservas.CountAsync(), pacote))
        {
            return "O pacote está lotado.";
        }

        contexto.Reservas.Add(tentativa);
        await contexto.SaveChangesAsync();
        await transacao.CommitAsync();

        registro.Registrar($"Reserva {tentativa.Id} criada para o pacote {pacote.Titulo}.");
        return null;
    }
}
