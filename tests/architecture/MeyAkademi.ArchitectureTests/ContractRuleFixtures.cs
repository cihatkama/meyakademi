// MT-05 kuralını sınayan örnek tipler.
using MeyAkademi.BuildingBlocks.Contracts;

namespace MeyAkademi.Sample.Contracts;

public interface IQueries;

public sealed record Summary(Guid Id);

public enum Kind { None }

public static class Permissions
{
    public const string Read = "sample.items.read";
}

[IntegrationEvent("sample.happened.v1")]
public sealed record Happened(Guid Id) : IIntegrationEvent;

[IntegrationEvent("sample.happened.v1")]
public sealed record HappenedCopy(Guid Id) : IIntegrationEvent;

public record OpenRecord(Guid Id);

public sealed class Service;

public static class Helper
{
    public static int Twice(int value) => value * 2;
}

public readonly record struct ValueRecord(Guid Id);

public sealed record Unnamed(Guid Id) : IIntegrationEvent;

[IntegrationEvent("sample.not-an-event.v1")]
public sealed record NotAnEvent(Guid Id);

[IntegrationEvent("other.happened.v1")]
public sealed record WrongModule(Guid Id) : IIntegrationEvent;

[IntegrationEvent("sample.happened")]
public sealed record Unversioned(Guid Id) : IIntegrationEvent;
