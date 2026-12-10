using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Quem abre um chamado: funcionário de um setor da instituição.</summary>
public class Solicitante
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [StringLength(80)]
    public string? Cargo { get; set; }

    public int? SetorId { get; set; }
    public Setor? Setor { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
}
