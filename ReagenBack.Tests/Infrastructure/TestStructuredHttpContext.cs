using ReagenBack.Core.Utils;

namespace ReagenBack.Tests.Infrastructure;

internal sealed class TestStructuredHttpContext : IStructuredHttpContext
{
    public int? UserId { get; set; }
    public string? AuthProviderId { get; init; }
}
