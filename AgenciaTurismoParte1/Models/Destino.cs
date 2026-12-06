using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismoParte1.Models;

public class Destino
{
    public int Id { get; set; }
    // Etapa 11: o cadastro e a edição validam os campos obrigatórios e o limite de 100 caracteres do banco.
    [Required(ErrorMessage = "Informe a cidade.")]
    [StringLength(100, ErrorMessage = "A cidade deve ter até 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe o país.")]
    [StringLength(100, ErrorMessage = "O país deve ter até 100 caracteres.")]
    public string Pais { get; set; } = string.Empty;
    // Esta navegação fornece os pacotes associados exibidos nos detalhes do destino.
    public List<PacoteTuristico> Pacotes { get; set; } = [];
}
