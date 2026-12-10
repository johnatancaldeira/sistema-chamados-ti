using System.ComponentModel.DataAnnotations;

namespace SistemaChamadosTi.Models;

/// <summary>Categorias de chamados de TI.</summary>
public enum CategoriaChamado
{
    [Display(Name = "Hardware")]
    Hardware,

    [Display(Name = "Software")]
    Software,

    [Display(Name = "Rede")]
    Rede,

    [Display(Name = "Impressora")]
    Impressora,

    [Display(Name = "Outro")]
    Outro
}
