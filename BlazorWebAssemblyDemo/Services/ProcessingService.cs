using Microsoft.Extensions.Hosting;

namespace BlazorWebAssemblyDemo.Services;

public sealed class ProcessingService : IHostedService, IDisposable
{
    private Timer? timer;

    public long ProcessedCount { get; private set; }

    public event Action? Updated;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        timer = new Timer(Process, null, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(2));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        timer?.Dispose();
        timer = null;
        return Task.CompletedTask;
    }

    private void Process(object? state)
    {
        ProcessedCount++;
        Updated?.Invoke();
    }

    public void Dispose() => timer?.Dispose();
}
