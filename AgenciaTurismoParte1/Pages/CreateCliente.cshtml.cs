using System.ComponentModel.DataAnnotations;
using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using AgenciaTurismoParte1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismoParte1.Pages;

public class CreateClienteModel(AgenciaTurismoContext contexto, RegistroOperacoes registro) : PageModel
{
    [BindProperty]
    public ClienteInput Cliente { get; set; } = new();

    [TempData]
    public string? MensagemSucesso { get; set; }

    public class ClienteInput
    {
        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail do cliente é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um endereço de e-mail válido.")]
        [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
        public string Email { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var novoCliente = new Cliente
        {
            Nome = Cliente.Nome.Trim(),
            Email = Cliente.Email.Trim()
        };

        contexto.Clientes.Add(novoCliente);
        await contexto.SaveChangesAsync();

        // Parte 1.2: envia o registro do cadastro ao mesmo delegate multicast usado pelas reservas.
        registro.Registrar($"Cliente '{novoCliente.Nome}' (ID {novoCliente.Id}) cadastrado.");
        MensagemSucesso = $"Cliente '{novoCliente.Nome}' cadastrado com sucesso! (ID: {novoCliente.Id})";

        return RedirectToPage();
    }
}