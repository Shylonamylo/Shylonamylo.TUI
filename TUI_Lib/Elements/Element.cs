using System;
using TUI_Lib.ConsoleGraphics.Colors;
using TUI_Lib.ConsoleGraphics.Types;

namespace TUI_Lib.Elements;

public abstract class Element
{
    public virtual int Id { get; init; } = IdGenerator.GetNewId();
    public virtual Vec2I Position { get; set; }
    public virtual Vec2I Size { get; set; }
    public virtual bool Selectable { get; set; } = false;
    public virtual bool Selected { get; set; }
    public virtual Style Style { get; set; } = Style.Default;
    public virtual bool IsDirty { get; set; } = true;
    public virtual Container? Parent { get; set; }

    public virtual void Invalidate()
    {
        IsDirty = true;
        Parent?.Invalidate();
    }
    public virtual bool HandleKey(ConsoleKeyInfo key) => false;
    public virtual void ProcessPendingChanges() {}
}