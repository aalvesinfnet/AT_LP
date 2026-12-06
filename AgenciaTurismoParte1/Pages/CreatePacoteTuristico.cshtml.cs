using System.ComponentModel.DataAnnotations;
using AgenciaTurismoParte1.Data;
using AgenciaTurismoParte1.Models;
using AgenciaTurismoParte1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismoParte1.Pages;

public class CreatePacoteTuristicoModel(AgenciaTurismoContext contexto, RegistroOperacoes registro) : PageModel
{
    [BindProperty]
    public PacoteInput Input { get; set; } = new();

    [TempData]
    public string? MensagemSucesso { get; set; }

    public class PacoteInput
    {
        [Required(ErrorMessage = "O título do pacote é obrigatório.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de início é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataInicio { get; set; } = DateTime.Today.AddDays(7);

        [Range(1, 500, ErrorMessage = "A capacidade máxima deve ser entre 1 e 500 vagas.")]
        public int CapacidadeMaxima { get; set; } = 10;

        [Range(0.01, 1000000, ErrorMessage = "O preço da diária deve ser maior que zero.")]
        public decimal Preco { get; set; }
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

        var novoPacote = new PacoteTuristico
        {
            Titulo = Input.Titulo.Trim(),
            DataInicio = Input.DataInicio,
            CapacidadeMaxima = Input.CapacidadeMaxima,
            Preco = Input.Preco
        };

        contexto.PacotesTuristicos.Add(novoPacote);
        await contexto.SaveChangesAsync();

        // Parte 1.2: o cadastro do pacote também utiliza os três destinos de log.
        registro.Registrar($"Pacote turístico '{novoPacote.Titulo}' (ID {novoPacote.Id}) cadastrado.");
        MensagemSucesso = $"Pacote '{novoPacote.Titulo}' cadastrado com sucesso! (ID: {novoPacote.Id})";

        return RedirectToPage();
    }
}