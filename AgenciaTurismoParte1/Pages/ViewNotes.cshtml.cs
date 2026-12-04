using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismoParte1.Pages;

public class ViewNotesModel(IWebHostEnvironment environment) : PageModel
{
    [BindProperty]
    public NotaInput NovaNota { get; set; } = new();

    [TempData]
    public string? MensagemSucesso { get; set; }

    public List<string> ArquivosDisponiveis { get; private set; } = [];
    public string? ArquivoSelecionado { get; private set; }
    public string? ConteudoSelecionado { get; private set; }

    public class NotaInput
    {
        [Required(ErrorMessage = "Informe um título para o arquivo.")]
        [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres.")]
        [StringLength(50, ErrorMessage = "O título deve ter no máximo 50 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O conteúdo da anotação não pode estar vazio.")]
        [MinLength(3, ErrorMessage = "A anotação deve ter pelo menos 3 caracteres.")]
        public string Conteudo { get; set; } = string.Empty;
    }

    private string ObterPastaArquivos()
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var pasta = Path.Combine(webRoot, "files");
        Directory.CreateDirectory(pasta);
        return pasta;
    }

    public async Task OnGetAsync(string? arquivo)
    {
        var pasta = ObterPastaArquivos();
        ListarArquivos(pasta);

        if (!string.IsNullOrWhiteSpace(arquivo))
        {
            var nomeSeguro = Path.GetFileName(arquivo);
            var caminhoCompleto = Path.Combine(pasta, nomeSeguro);

            if (nomeSeguro.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(caminhoCompleto))
            {
                ArquivoSelecionado = nomeSeguro;
                ConteudoSelecionado = await System.IO.File.ReadAllTextAsync(caminhoCompleto);
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var pasta = ObterPastaArquivos();

        if (!ModelState.IsValid)
        {
            ListarArquivos(pasta);
            return Page();
        }

        var nomeLimpo = string.Concat(NovaNota.Titulo.Trim()
            .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

        if (!nomeLimpo.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
        {
            nomeLimpo += ".txt";
        }

        var caminhoArquivo = Path.Combine(pasta, nomeLimpo);
        await System.IO.File.WriteAllTextAsync(caminhoArquivo, NovaNota.Conteudo);

        MensagemSucesso = $"Anotação '{nomeLimpo}' salva em wwwroot/files.";
        return RedirectToPage(new { arquivo = nomeLimpo });
    }

    private void ListarArquivos(string pasta)
    {
        ArquivosDisponiveis = Directory.GetFiles(pasta, "*.txt")
            .Select(Path.GetFileName)
            .Where(nome => nome is not null)
            .Cast<string>()
            .OrderBy(nome => nome)
            .ToList();
    }
}