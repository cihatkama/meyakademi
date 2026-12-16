// MT-04 kuralını sınayan örnek tipler.
namespace MeyAkademi.Sample.Features.Rules
{
    public sealed record PublicRequest(string Code);

    public sealed record ValidatedRequest([System.ComponentModel.DataAnnotations.Required] string? Code);

    internal sealed record HiddenItem([System.ComponentModel.DataAnnotations.Required] string? Code);

    internal sealed record ListRequest(IReadOnlyList<HiddenItem> Items);

    public enum PublicKind { None }

    public record UnsealedRecord(string Code);

    public sealed class SealedClass;

    public static class PublicContainer
    {
        public sealed record NestedRequest(string Code);
    }
}

namespace MeyAkademi.Sample.Data
{
    public sealed record RecordOutsideFeatures(string Code);
}
