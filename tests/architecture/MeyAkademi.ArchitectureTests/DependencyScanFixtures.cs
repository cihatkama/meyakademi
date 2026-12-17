// MT-11 (b) ve MT-15 kurallarını sınayan örnek tipler. Ad alanı, örneklerde derleme adının yerini tutar.
namespace MeyAkademi.Other.Contracts
{
    public interface IOtherQueries
    {
        int Count();
    }

    public interface IOtherSystemQueries;

    public sealed record OtherHappened(Guid Id) : BuildingBlocks.Contracts.IIntegrationEvent;
}

namespace MeyAkademi.Sample.Dependencies
{
    using MeyAkademi.Other.Contracts;
    using Microsoft.Extensions.DependencyInjection;

    internal sealed class ConstructorUser
    {
        public ConstructorUser(IOtherQueries queries) => _ = queries;
    }

    internal sealed class FieldUser
    {
        internal IOtherQueries? Queries = null;
    }

    internal static class MethodUser
    {
        internal static void Use(IOtherQueries queries) => _ = queries;
    }

    internal static class GenericUser
    {
        internal static void Use(IReadOnlyList<Lazy<IOtherQueries>> queries) => _ = queries;
    }

    internal static class LambdaUser
    {
        internal static Delegate Handler() => (IOtherQueries queries) => queries.Count();
    }

    // Parametre olarak görünmez; derleyicinin durum makinesinde alan olur.
    internal static class AsyncLocalUser
    {
        internal static async Task<int> UseAsync(IServiceProvider services)
        {
            var queries = services.GetRequiredService<IOtherQueries>();
            await Task.Yield();
            return queries.Count();
        }
    }
}

namespace MeyAkademi.Sample.Features.Rules
{
    internal static class SystemQueryEndpoint
    {
        internal static Delegate Handler() => (Other.Contracts.IOtherSystemQueries queries) => queries;
    }
}

namespace MeyAkademi.Sample.Integration
{
    internal sealed class OtherHappenedHandler
    {
        internal Task HandleAsync(Other.Contracts.OtherHappened e, CancellationToken ct) => Task.CompletedTask;
    }

    internal sealed class SystemQueryHandler(Other.Contracts.IOtherSystemQueries queries)
    {
        internal object Queries => queries;
    }
}

namespace MeyAkademi.Sample.Jobs
{
    internal static class SystemQueryJob
    {
        internal static Delegate Run() => (Other.Contracts.IOtherSystemQueries queries) => queries;
    }
}
