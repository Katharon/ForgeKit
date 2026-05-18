namespace Project.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
