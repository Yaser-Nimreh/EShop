using Domain.Primitives;

namespace Domain.Events.Products;

public sealed record ProductPriceChangedEvent(Guid Id, Guid ProductId) : DomainEvent(Id);