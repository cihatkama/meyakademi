namespace MeyAkademi.BuildingBlocks.Contracts;

/// <summary>Modüller arası olay işareti.</summary>
public interface IIntegrationEvent;

/// <summary>Olayın kalıcı adı: <c>{module}.{olay}.v{n}</c>.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class IntegrationEventAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
