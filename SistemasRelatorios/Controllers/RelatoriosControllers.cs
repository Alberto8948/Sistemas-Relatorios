using Microsoft.AspNetCore.Mvc;
using SistemaRelatorios.Services;
using SistemasRelatorios.modulos;

namespace SistemasRelatorios.Controllers;

[ApiController]
[Route("[controller]")]

public class RelatoriosControllers : ControllerBase
{
    private readonly FilaGeracaoRelatorios _fila;

    public RelatoriosControllers(FilaGeracaoRelatorios fila)
    {
        _fila = fila;
    }

    [HttpPost]
    public async Task<IActionResult> SolicitarRelatorio([FromBody] RelatorioRequest request)
        { 

            Console.WriteLine($"[API] Recebido pedido para: {request.Nome}. Enviando para a fila...");

            await _fila.EscreverNaFila(request);

            return Ok(new {mensagem = $"Seu relatório entrou na fila de processamento." });
        }
        
        
          
}
