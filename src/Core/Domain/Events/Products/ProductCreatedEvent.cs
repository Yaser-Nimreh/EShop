using Domain.Primitives;

namespace Domain.Events.Products;

public sealed record ProductCreatedEvent(Guid Id, Guid ProductId) : DomainEvent(Id);