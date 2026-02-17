namespace Zkyc.Domain.Common;

/// <summary>
/// Generic base entity class that provides a unique string ID.
/// </summary>
/// <typeparam name="T">The type of the entity.</typeparam>
public abstract class Entity<T>
{
    /// <summary>
    /// Gets or sets the unique identifier for the entity.
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
}
