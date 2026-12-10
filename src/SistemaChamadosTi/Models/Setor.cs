using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Setor / localização de onde partem os chamados (ex.: Secretaria, Escola, Laboratório).</summary>
public class Setor
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Localizacao { get; set; }

    public ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();
    public ICollection<Solicitante> Solicitantes { get; set; } = new List<Solicitante>();
    public ICollection<Tecnico> Tecnicos { get; set; } = new List<Tecnico>();
}
