using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages.Destinos;

public class EditModel(AgenciaTurismoContext contexto) : PageModel
{
    public Destino Destino { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Etapa 11 — edição: o GET busca os dados atuais para preencher o formulário.
        var destino = await contexto.Destinos.AsNoTracking().SingleOrDefaultAsync(d => d.Id == id);
        if (destino is null) return NotFound();
        Destino = destino;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var destino = await contexto.Destinos.FindAsync(id);
        if (destino is null) return NotFound();
        Destino = destino;
        // No POST, altera apenas cidade e país do destino carregado pelo ID; os vínculos com pacotes são preservados.
        if (!await TryUpdateModelAsync(Destino, nameof(Destino), d => d.Nome, d => d.Pais))
            return Page();

        await contexto.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
