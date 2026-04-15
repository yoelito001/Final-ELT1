using VentasETL.Worker.Models;
using VentasETL.Worker.Interfaces;


public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEnumerable<IExtractor<SalesData>> _extractors;

    public Worker(ILogger<Worker> logger, IEnumerable<IExtractor<SalesData>> extractors)
    {
        _logger = logger;
        _extractors = extractors;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Iniciando proceso de extracción de ventas: {time}", DateTimeOffset.Now);

            [cite_start]// Ejecución en paralelo para máximo rendimiento 
            var tasks = _extractors.Select(e => e.ExtractAsync());
            var results = await Task.WhenAll(tasks);

            foreach (var dataList in results)
            {
                foreach (var item in dataList)
                {
                    _logger.LogInformation("Dato extraído de {Source} a las {Date}", item.Source, item.ExtractionDate);
                    [cite_start]// Aquí guardarías en tablas Staging o archivos temporales [cite: 28]
                }
            }

            await Task.Delay(10000, stoppingToken); // Espera 10 segundos
        }
    }
}