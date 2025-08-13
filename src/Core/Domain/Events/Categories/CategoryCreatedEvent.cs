using Domain.Primitives;

namespace Domain.Events.Categories;

public sealed record CategoryCreatedEvent(Guid Id, Guid CategoryId) : DomainEvent(Id);