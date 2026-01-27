using Microsoft.AspNetCore.Components.Server.Circuits;

namespace InterviewAtlas.Web.Diagnostics;

public sealed class BlazorCircuitLogger : CircuitHandler
{
    private readonly ILogger<BlazorCircuitLogger> _logger;

    public BlazorCircuitLogger(ILogger<BlazorCircuitLogger> logger)
    {
        _logger = logger;
    }

    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Blazor circuit opened: {CircuitId}", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Blazor connection UP: {CircuitId}", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Blazor connection DOWN: {CircuitId}", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Blazor circuit closed: {CircuitId}", circuit.Id);
        return Task.CompletedTask;
    }
}
