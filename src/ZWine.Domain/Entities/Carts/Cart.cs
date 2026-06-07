
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Users;

namespace ZWine.Domain.Entities.Carts;
public sealed class Cart : Entity<int>
{
    public List<CartItem> CartItems { get; private set; } = new();

    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    public Cart() {}

    public static Result<Cart> Create(int userId)
    {
        return Result<Cart>.Success(new Cart()
        {
            UserId = userId
        });
    }
}