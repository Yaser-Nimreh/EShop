using Domain.Primitives;

namespace Domain.Events.Categories;

public sealed record CategoryDeletedEvent(Guid Id, Guid CategoryId) : DomainEvent(Id);