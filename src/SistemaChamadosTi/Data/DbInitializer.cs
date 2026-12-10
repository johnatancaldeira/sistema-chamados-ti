using SistemaChamadosTi.Models;

namespace SistemaChamadosTi.Data;

/// <summary>
/// Dados de exemplo para a primeira execução.
/// ATENÇÃO: todos os nomes, setores e chamados abaixo são FICTÍCIOS,
/// criados apenas para demonstrar o sistema. Troque pelos dados reais
/// ao usar o projeto de verdade.
/// </summary>
public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Chamados.Any() || context.Setores.Any())
        {
            return; // Banco já populado: não duplica os dados.
        }

        var setores = new List<Setor>
        {
            new() { Nome = "Secretaria de Educação (exemplo)", Localizacao = "Prédio central — 2º andar" },
            new() { Nome = "Escola Municipal Exemplo", Localizacao = "Laboratório de informática" },
            new() { Nome = "Almoxarifado de TI (exemplo)", Localizacao = "Depósito" },
        };
        context.Setores.AddRange(setores);
        context.SaveChanges();

        var solicitantes = new List<Solicitante>
        {
            new() { Nome = "Ana Silva (exemplo)", Email = "ana.exemplo@email.com", Cargo = "Técnica de TI", SetorId = setores[0].Id },
            new() { Nome = "Carlos Souza (exemplo)", Email = "carlos.exemplo@email.com", Cargo = "Professor", SetorId = setores[1].Id },
            new() { Nome = "Mariana Lima (exemplo)", Email = "mariana.exemplo@email.com", Cargo = "Auxiliar administrativo", SetorId = setores[0].Id },
            new() { Nome = "Pedro Rocha (exemplo)", Email = "pedro.exemplo@email.com", Cargo = "Auxiliar de almoxarifado", SetorId = setores[2].Id },
        };
        context.Solicitantes.AddRange(solicitantes);
        context.SaveChanges();

        var tecnicos = new List<Tecnico>
        {
            new() { Nome = "Rafael Mendes (exemplo)", Email = "rafael.exemplo@email.com", Especialidade = "Hardware", SetorId = setores[0].Id },
            new() { Nome = "Juliana Costa (exemplo)", Email = "juliana.exemplo@email.com", Especialidade = "Redes", SetorId = setores[0].Id },
            new() { Nome = "Thiago Alves (exemplo)", Email = "thiago.exemplo@email.com", Especialidade = "Software", SetorId = setores[1].Id },
        };
        context.Tecnicos.AddRange(tecnicos);
        context.SaveChanges();

        var chamados = new List<Chamado>
        {
            new() { Titulo = "Impressora não imprime", Descricao = "A impressora da secretaria liga, mas não imprime nenhum documento. Já reiniciei o computador e nada mudou.", Categoria = CategoriaChamado.Impressora, Prioridade = PrioridadeChamado.Alta, Status = StatusChamado.Aberto, SolicitanteId = solicitantes[1].Id, SetorId = setores[1].Id, DataAbertura = new DateTime(2026, 12, 8, 9, 15, 0), DataAtualizacao = new DateTime(2026, 12, 8, 9, 15, 0) },
            new() { Titulo = "Computador não liga", Descricao = "O computador do laboratório não liga nem com o botão de power. A luz da fonte não acende.", Categoria = CategoriaChamado.Hardware, Prioridade = PrioridadeChamado.Critica, Status = StatusChamado.EmAtendimento, SolicitanteId = solicitantes[0].Id, TecnicoId = tecnicos[0].Id, SetorId = setores[0].Id, DataAbertura = new DateTime(2026, 12, 7, 10, 30, 0), DataAtualizacao = new DateTime(2026, 12, 8, 11, 0, 0) },
            new() { Titulo = "Wi-Fi instável no laboratório", Descricao = "A rede sem fio do laboratório cai a cada poucos minutos e volta sozinha. Acontece em todos os notebooks.", Categoria = CategoriaChamado.Rede, Prioridade = PrioridadeChamado.Alta, Status = StatusChamado.EmAtendimento, SolicitanteId = solicitantes[1].Id, TecnicoId = tecnicos[1].Id, SetorId = setores[1].Id, DataAbertura = new DateTime(2026, 12, 6, 14, 0, 0), DataAtualizacao = new DateTime(2026, 12, 8, 8, 45, 0) },
            new() { Titulo = "Instalar pacote Office", Descricao = "Preciso do pacote Office instalado no computador novo da secretaria.", Categoria = CategoriaChamado.Software, Prioridade = PrioridadeChamado.Baixa, Status = StatusChamado.Resolvido, SolicitanteId = solicitantes[2].Id, TecnicoId = tecnicos[2].Id, SetorId = setores[0].Id, DataAbertura = new DateTime(2026, 12, 5, 8, 0, 0), DataAtualizacao = new DateTime(2026, 12, 5, 15, 20, 0) },
            new() { Titulo = "Esqueci a senha do e-mail", Descricao = "Não consigo entrar no e-mail institucional, esqueci a senha e o link de recuperação não chega.", Categoria = CategoriaChamado.Software, Prioridade = PrioridadeChamado.Media, Status = StatusChamado.Fechado, SolicitanteId = solicitantes[0].Id, TecnicoId = tecnicos[1].Id, SetorId = setores[0].Id, DataAbertura = new DateTime(2026, 12, 3, 13, 40, 0), DataAtualizacao = new DateTime(2026, 12, 4, 9, 10, 0) },
            new() { Titulo = "Monitor com tela piscando", Descricao = "O monitor do almoxarifado fica piscando e às vezes apaga por alguns segundos.", Categoria = CategoriaChamado.Hardware, Prioridade = PrioridadeChamado.Media, Status = StatusChamado.AguardandoUsuario, SolicitanteId = solicitantes[3].Id, TecnicoId = tecnicos[0].Id, SetorId = setores[2].Id, DataAbertura = new DateTime(2026, 12, 4, 16, 5, 0), DataAtualizacao = new DateTime(2026, 12, 7, 10, 0, 0) },
            new() { Titulo = "Atualizar sistema operacional", Descricao = "Atualizar o sistema operacional dos computadores da secretaria para a versão mais recente.", Categoria = CategoriaChamado.Software, Prioridade = PrioridadeChamado.Baixa, Status = StatusChamado.Aberto, SolicitanteId = solicitantes[2].Id, SetorId = setores[0].Id, DataAbertura = new DateTime(2026, 12, 9, 8, 30, 0), DataAtualizacao = new DateTime(2026, 12, 9, 8, 30, 0) },
            new() { Titulo = "Trocar toner da impressora", Descricao = "A impressora da escola está imprimindo falhado, provavelmente o toner acabou.", Categoria = CategoriaChamado.Impressora, Prioridade = PrioridadeChamado.Media, Status = StatusChamado.Resolvido, SolicitanteId = solicitantes[1].Id, TecnicoId = tecnicos[2].Id, SetorId = setores[1].Id, DataAbertura = new DateTime(2026, 12, 2, 11, 25, 0), DataAtualizacao = new DateTime(2026, 12, 3, 10, 0, 0) },
        };
        context.Chamados.AddRange(chamados);
        context.SaveChanges();

        context.Comentarios.AddRange(
            new Comentario { ChamadoId = chamados[1].Id, Autor = "Rafael Mendes (exemplo)", Mensagem = "Fonte testada e com defeito. Vou trocar a peça e testar o computador novamente.", Data = new DateTime(2026, 12, 8, 11, 0, 0) },
            new Comentario { ChamadoId = chamados[2].Id, Autor = "Juliana Costa (exemplo)", Mensagem = "Identifiquei interferência no canal do roteador. Vou trocar o canal e monitorar a rede.", Data = new DateTime(2026, 12, 8, 8, 45, 0) },
            new Comentario { ChamadoId = chamados[5].Id, Autor = "Rafael Mendes (exemplo)", Mensagem = "Troquei o cabo de vídeo, mas preciso que o solicitante confirme se o problema persiste.", Data = new DateTime(2026, 12, 7, 10, 0, 0) },
            new Comentario { ChamadoId = chamados[3].Id, Autor = "Thiago Alves (exemplo)", Mensagem = "Pacote Office instalado e ativado. Chamado resolvido.", Data = new DateTime(2026, 12, 5, 15, 20, 0) }
        );
        context.SaveChanges();
    }
}
