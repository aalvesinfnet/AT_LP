using System.ComponentModel.DataAnnotations;
using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using AgenciaTurismoParte1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages;

public class ReservasModel(AgenciaTurismoContext contexto, ReservaService servico, RegistroOperacoes registro) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Selecione um cliente.")]
    public int? ClienteId { get; set; }

    [TempData]
    public string? Confirmacao { get; set; }

    public PacoteTuristico? Pacote { get; private set; }
    public List<Cliente> Clientes { get; private set; } = [];
    public int Vagas { get; private set; }
    public IReadOnlyList<string> LogsEmMemoria { get; private set; } = [];

    public async Task OnGetAsync() => await CarregarAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        await CarregarAsync();
        if (!ModelState.IsValid || ClienteId is not int clienteId || Pacote is null)
        {
            return Page();
        }

        // Parte 1.4: o serviço confere a lotação antes de gravar; a página apresenta a mensagem se a tentativa for recusada.
        var erro = await servico.ReservarAsync(clienteId, Pacote.Id);
        if (erro is not null)
        {
            ModelState.AddModelError(string.Empty, erro);
            await CarregarAsync();
            return Page();
        }

        Confirmacao = "Reserva criada.";
        return RedirectToPage();
    }

    private async Task CarregarAsync()
    {
        Pacote = await contexto.PacotesTuristicos.AsNoTracking().OrderBy(pacote => pacote.Id).FirstOrDefaultAsync();
        Clientes = await contexto.Clientes.AsNoTracking().OrderBy(cliente => cliente.Nome).ToListAsync();
        Vagas = Pacote is null ? 0 : Pacote.CapacidadeMaxima -
            await contexto.Reservas.CountAsync(reserva => reserva.PacoteTuristicoId == Pacote.Id);
        // Parte 1.2: consulta as mensagens mantidas pelo mesmo serviço que recebeu os registros.
        LogsEmMemoria = registro.ConsultarMemoria();
    }
}
