namespace Game.Domain.Abstractions;

public abstract class AggregateRoot<TId> where TId : struct
{
    public TId Id { get; protected set; }

    public long Version { get; private set; } = -1;

    private readonly List<Event> _events = [];

    public IReadOnlyCollection<Event> GetEvents() => _events.AsReadOnly();

    public void ClearEvents() => _events.Clear();

    protected abstract void Apply(Event @event);

    protected void RaiseEvent(Event @event)
    {
        _events.Add(@event);
        Apply(@event);
        Version++;
    }

    public void Load(IEnumerable<Event> events)
    {
        foreach (var @event in events)
        {
            Apply(@event);
            Version++;
        }
    }
}
