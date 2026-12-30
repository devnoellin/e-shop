namespace EShop.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
