using System.ComponentModel.DataAnnotations;
using System.Globalization;
using AgenciaTurismoParte1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismoParte1.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    [Display(Name = "Preço da diária (R$)")]
    [Required(ErrorMessage = "Informe o preço da diária.")]
    [RegularExpression(@"[0-9]{1,8}([,.][0-9]{1,2})?", ErrorMessage = "Informe um preço como 120,50, sem separador de milhar.")]
    public string Preco { get; set; } = string.Empty;

    [BindProperty]
    [Display(Name = "Quantidade de diárias")]
    [Required(ErrorMessage = "Informe a quantidade de diárias.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe pelo menos uma diária.")]
    public int? QuantidadeDiarias { get; set; } = 1;

    public decimal? PrecoComDesconto { get; private set; }
    public decimal? TotalReserva { get; private set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid || QuantidadeDiarias is not int diarias)
        {
            return Page();
        }

        // Partes 1.1 e 1.3: o mesmo preço informado no formulário alimenta os dois cálculos.
        var preco = decimal.Parse(Preco.Replace(',', '.'), CultureInfo.InvariantCulture);
        // O segundo parâmetro da Func é int; valide o limite antes de converter a diária para centavos.
        if (preco * 100m > int.MaxValue)
        {
            ModelState.AddModelError(nameof(Preco), "A diária deve ser de até R$ 21.474.836,47.");
            return Page();
        }

        // Invoca o delegate personalizado com o preço original.
        PrecoComDesconto = CalculosPacote.AplicarDesconto(preco);
        // A lambda calcula o total da estadia pelo preço original da diária.
        TotalReserva = CalculosPacote.CalcularTotal(diarias, (int)(preco * 100m));
        return Page();
    }
}
