namespace SistemaChamadosTi.Models;

/// <summary>Dados exibidos no dashboard da página inicial.</summary>
public class DashboardViewModel
{
    public int Total { get; set; }
    public int Abertos { get; set; }
    public int EmAtendimento { get; set; }
    public int AguardandoUsuario { get; set; }
    public int Resolvidos { get; set; }
    public int Fechados { get; set; }
    public int Criticos { get; set; }
    public int TotalSolicitantes { get; set; }
    public int TotalTecnicos { get; set; }
    public List<Chamado> UltimosChamados { get; set; } = new();
}
