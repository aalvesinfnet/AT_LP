using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismoParte1.Models;

public class Destino
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe a cidade.")]
    [StringLength(100, ErrorMessage = "A cidade deve ter até 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe o país.")]
    [StringLength(100, ErrorMessage = "O país deve ter até 100 caracteres.")]
    public string Pais { get; set; } = string.Empty;
    public List<PacoteTuristico> Pacotes { get; set; } = [];
}
