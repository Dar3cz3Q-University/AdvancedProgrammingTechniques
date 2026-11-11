namespace AdvancedApp.Domain.Common.Models;

public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    protected Entity(TId id)
    {
        Id = id;
    }

    public TId Id { get; protected set; }

    public static bool operator ==(Entity<TId> one, Entity<TId> two)
    {
        return Equals(one, two);
    }

    public static bool operator !=(Entity<TId> one, Entity<TId> two)
    {
        return !Equals(one, two);
    }

    public override bool Equals(object? obj)
    {
        return obj is Entity<TId> entity && GetType() == entity.GetType() && Id.Equals(entity.Id);
    }

    public bool Equals(Entity<TId>? other)
    {
        return Equals((object?)other);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
