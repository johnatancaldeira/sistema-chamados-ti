using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Chamado de suporte de TI: um problema ou pedido feito por um solicitante.</summary>
public class Chamado
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public CategoriaChamado Categoria { get; set; }

    [Required]
    public PrioridadeChamado Prioridade { get; set; } = PrioridadeChamado.Media;

    [Required]
    public StatusChamado Status { get; set; } = StatusChamado.Aberto;

    public int? SolicitanteId { get; set; }
    public Solicitante? Solicitante { get; set; }

    public int? TecnicoId { get; set; }
    [Display(Name = "Técnico responsável")]
    public Tecnico? Tecnico { get; set; }

    public int? SetorId { get; set; }
    public Setor? Setor { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Data de abertura")]
    public DateTime DataAbertura { get; set; } = DateTime.Now;

    [DataType(DataType.DateTime)]
    [Display(Name = "Última atualização")]
    public DateTime DataAtualizacao { get; set; } = DateTime.Now;

    public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

    /// <summary>Um chamado é considerado resolvido quando está Resolvido ou Fechado.</summary>
    public bool EstaResolvido => Status == StatusChamado.Resolvido || Status == StatusChamado.Fechado;
}
