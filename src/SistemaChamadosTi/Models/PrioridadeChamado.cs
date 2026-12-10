using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Prioridade de um chamado.</summary>
public enum PrioridadeChamado
{
    [Display(Name = "Baixa")]
    Baixa,

    [Display(Name = "Média")]
    Media,

    [Display(Name = "Alta")]
    Alta,

    [Display(Name = "Crítica")]
    Critica
}
