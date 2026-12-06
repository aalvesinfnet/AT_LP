using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages.Destinos;

public class IndexModel(AgenciaTurismoContext contexto) : PageModel
{
    public record Linha(int Id, string Cidade, string Pais, int QuantidadePacotes);
    public List<Linha> Destinos { get; private set; } = [];

    public async Task OnGetAsync()
    {
        // Etapa 11 — listagem: a consulta traz apenas os campos da tabela e a contagem de pacotes por destino.
        Destinos = await contexto.Destinos.OrderBy(d => d.Pais).ThenBy(d => d.Nome)
            .Select(d => new Linha(d.Id, d.Nome, d.Pais, d.Pacotes.Count)).ToListAsync();
    }
}
