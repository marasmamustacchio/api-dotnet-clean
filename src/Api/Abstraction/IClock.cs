namespace Api.Abstraction;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
