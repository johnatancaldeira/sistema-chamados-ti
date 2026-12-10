using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Comentário / interação no histórico de um chamado.</summary>
public class Comentario
{
    public int Id { get; set; }

    [Required]
    public int ChamadoId { get; set; }
    public Chamado? Chamado { get; set; }

    [Required, StringLength(120)]
    public string Autor { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Mensagem { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    public DateTime Data { get; set; } = DateTime.Now;
}
