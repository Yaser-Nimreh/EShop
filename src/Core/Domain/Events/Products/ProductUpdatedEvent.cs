using Domain.Primitives;

namespace Domain.Events.Products;

public sealed record ProductUpdatedEvent(Guid Id, Guid ProductId) : DomainEvent(Id);