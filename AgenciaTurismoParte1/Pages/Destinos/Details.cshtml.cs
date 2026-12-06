using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages.Destinos;

public class DetailsModel(AgenciaTurismoContext contexto) : PageModel
{
    public Destino Destino { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Etapa 11 — detalhes: busca o destino pelo ID da rota e carrega seus pacotes em ordem de saída.
        var destino = await contexto.Destinos.AsNoTracking()
            .Include(d => d.Pacotes.OrderBy(p => p.DataInicio)).SingleOrDefaultAsync(d => d.Id == id);
        if (destino is null) return NotFound();
        Destino = destino;
        return Page();
    }
}
