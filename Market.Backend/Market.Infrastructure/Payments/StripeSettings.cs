using Market.Application.Abstractions;
using Market.Shared.Options;
using Microsoft.Extensions.Options;

namespace Market.Infrastructure.Payments;

public sealed class StripeSettings(IOptions<StripeOptions> options) : IStripeSettings
{
    public bool IsConfigured => options.Value.IsConfigured;

    public string PublishableKey => options.Value.PublishableKey;
}
