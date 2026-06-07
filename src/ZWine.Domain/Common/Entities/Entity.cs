
namespace ZWine.Domain.Common.Entities;

/// <summary>
/// Common entity base class
/// </summary>
/// <typeparam name="T"> Id type </typeparam>
public class Entity<T>
{
    public T Id { get; set; } = default!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}