using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;

public class OfertaCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public OfertaCleanupService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<IGenericRepository<Oferta>>();

                // RNF-04: Buscar ofertas donde FechaCaducidad < Hoy
                var vencidas = await repo.GetAllAsync(o => o.FechaCaducidad < DateTime.Now && o.Activa);

                foreach (var oferta in vencidas)
                {
                    oferta.Activa = false; // O repo.Delete(oferta) según RF-E05
                    await repo.UpdateAsync(oferta);
                }
            }
            // Esperar 24 horas para la siguiente ejecución
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }
}