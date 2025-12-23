using IDZ.Core.Observer;

namespace IDZ.Core.Observer;

public interface ITextObserver
{
    void OnTextChanged(TextChangeContext ctx);
}
