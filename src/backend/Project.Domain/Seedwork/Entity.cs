namespace Project.Domain.Seedwork;

public abstract class Entity<TId>(TId id)
    where TId : notnull
{
    public TId Id { get; protected init; } = id;
}
