using System.Collections.Generic;

namespace IDZ.Core.Observer;

public sealed class TextSubject
{
    private readonly List<ITextObserver> _observers = new();

    public void Subscribe(ITextObserver observer) => _observers.Add(observer);

    public void Notify(TextChangeContext ctx)
    {
        foreach (var obs in _observers)
            obs.OnTextChanged(ctx);
    }
}
