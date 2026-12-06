using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages.Destinos;

public class CreateModel(AgenciaTurismoContext contexto) : PageModel
{
    public Destino Destino { get; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await TryUpdateModelAsync(Destino, nameof(Destino), d => d.Nome, d => d.Pais))
            return Page();

        contexto.Destinos.Add(Destino);
        await contexto.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
