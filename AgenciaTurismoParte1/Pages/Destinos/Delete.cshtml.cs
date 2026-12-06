using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages.Destinos;

public class DeleteModel(AgenciaTurismoContext contexto) : PageModel
{
    public Destino Destino { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Etapa 11 — exclusão: o GET carrega os vínculos para mostrar o impacto antes da confirmação.
        var destino = await contexto.Destinos.AsNoTracking()
            .Include(d => d.Pacotes.OrderBy(p => p.DataInicio)).SingleOrDefaultAsync(d => d.Id == id);
        if (destino is null) return NotFound();
        Destino = destino;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var destino = await contexto.Destinos.FindAsync(id);
        if (destino is null) return NotFound();
        // O POST confirmado remove o destino. O banco elimina os vínculos da tabela intermediária e mantém os pacotes.
        contexto.Destinos.Remove(destino);
        await contexto.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
