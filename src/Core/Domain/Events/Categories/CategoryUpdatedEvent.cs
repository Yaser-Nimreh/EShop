using Domain.Primitives;

namespace Domain.Events.Categories;

public sealed record CategoryUpdatedEvent(Guid Id, Guid CategoryId) : DomainEvent(Id);