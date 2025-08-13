using Domain.Primitives;

namespace Domain.Events.Products;

public sealed record ProductDeletedEvent(Guid Id, Guid ProductId) : DomainEvent(Id);