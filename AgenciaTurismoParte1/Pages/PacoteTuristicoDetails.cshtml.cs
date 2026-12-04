using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages;

public class PacoteTuristicoDetailsModel(AgenciaTurismoContext contexto) : PageModel
{
    public PacoteTuristico? Pacote { get; private set; }
    public int ReservasConfirmadas { get; private set; }
    public List<PacoteTuristico> TodosPacotes { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        TodosPacotes = await contexto.PacotesTuristicos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync();

        Pacote = await contexto.PacotesTuristicos
            .Include(p => p.Destinos)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (Pacote is not null)
        {
            ReservasConfirmadas = await contexto.Reservas
                .CountAsync(r => r.PacoteTuristicoId == Pacote.Id);
        }

        return Page();
    }
}