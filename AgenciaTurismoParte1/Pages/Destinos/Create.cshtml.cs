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
        // Etapa 11 — criação: vincula e valida somente cidade e país; os erros voltam para o formulário.
        if (!await TryUpdateModelAsync(Destino, nameof(Destino), d => d.Nome, d => d.Pais))
            return Page();

        // Add marca o novo destino para inclusão; SaveChangesAsync efetiva a gravação.
        contexto.Destinos.Add(Destino);
        await contexto.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
