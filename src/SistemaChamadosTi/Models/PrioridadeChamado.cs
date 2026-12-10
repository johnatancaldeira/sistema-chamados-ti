using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Prioridade de um chamado.</summary>
public enum PrioridadeChamado
{
    Baixa,
    [Display(Name = "Média")]
    Media,
    Alta,
    [Display(Name = "Crítica")]
    Critica
}
