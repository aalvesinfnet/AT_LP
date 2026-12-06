using System.ComponentModel.DataAnnotations;
using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using AgenciaTurismoParte1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismoParte1.Pages;

public class CreateReservaModel(
    AgenciaTurismoContext contexto,
    ReservaService reservaService,
    RegistroOperacoes registro) : PageModel
{
    [BindProperty]
    public ReservaInput Input { get; set; } = new();

    [TempData]
    public string? MensagemSucesso { get; set; }

    public List<Cliente> Clientes { get; private set; } = [];
    public List<PacoteTuristico> Pacotes { get; private set; } = [];

    public class ReservaInput
    {
        [Required(ErrorMessage = "Selecione um cliente.")]
        public int? ClienteId { get; set; }

        [Required(ErrorMessage = "Selecione um pacote turístico.")]
        public int? PacoteTuristicoId { get; set; }

        [Required(ErrorMessage = "As observações da reserva são obrigatórias.")]
        [MinLength(3, ErrorMessage = "As observações devem ter pelo menos 3 caracteres.")]
        [StringLength(200, ErrorMessage = "As observações devem ter no máximo 200 caracteres.")]
        public string Observacoes { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await CarregarListasAsync();

        if (!ModelState.IsValid || Input.ClienteId is not int clienteId || Input.PacoteTuristicoId is not int pacoteId)
        {
            return Page();
        }

        // Parte 1.4: o cadastro completo usa a mesma conferência de capacidade da página de demonstração.
        var erro = await reservaService.ReservarAsync(clienteId, pacoteId);
        if (erro is not null)
        {
            ModelState.AddModelError(string.Empty, erro);
            return Page();
        }

        // Parte 1.2: a observação também é enviada ao console, ao arquivo e à memória.
        registro.Registrar($"Observação da reserva (Cliente {clienteId} / Pacote {pacoteId}): {Input.Observacoes.Trim()}");
        MensagemSucesso = "Reserva cadastrada com sucesso!";
        return RedirectToPage();
    }

    private async Task CarregarListasAsync()
    {
        Clientes = await contexto.Clientes.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();
        Pacotes = await contexto.PacotesTuristicos.AsNoTracking().OrderBy(p => p.Titulo).ToListAsync();
    }
}