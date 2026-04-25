using SistemaRelatorios.Services;

namespace SistemasRelatorios.Worker;

public class RelatorioWorker: BackgroundService
{
    private readonly FilaGeracaoRelatorios _fila;

    public RelatorioWorker(FilaGeracaoRelatorios fila)
    {
        _fila = fila;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("[Worker] Arguandando novos pedidos de relatório...");

        await foreach(var pedido in _fila.LerDaFila(stoppingToken))
        {
            Console.WriteLine($"[Worker] Iniciando geração de relatórios para: {pedido.Nome}");

            await Task.Delay(10000, stoppingToken);

            Console.WriteLine($"[Worker] Relatório de {pedido.Nome} concluído e enviado para {pedido.Email}");
        }
    }
}
