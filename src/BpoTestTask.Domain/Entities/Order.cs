using BpoTestTask.Domain.Common;
using BpoTestTask.Domain.Enums;

namespace BpoTestTask.Domain.Entities;

public class Order : AuditableEntity
{
    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;
    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];

    public void Cancel()
    {
        if (Status != OrderStatus.PendingPayment)
            throw new InvalidOperationException("Only unpaid orders can be cancelled.");

        Status = OrderStatus.Cancelled;
    }
}
