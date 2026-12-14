using System.Numerics;
using TUI_Lib.ConsoleGraphics.Types;

namespace TUI_Lib.Elements;

public class TextBlock : TextElement
{
    public Border? Border { get; set; } = Border.Default;
    public override bool Selectable => false;
    public override Vec2I Size
    {
        get
        {
            Vec2I sizeOffset = new Vec2I(0,0);
            
            if (Border.FullSize)
                sizeOffset = new Vec2I(2, 2);
            
            else 
                sizeOffset = new Vec2I(2, 0);
            
            if(MaxLength==-1) return new Vec2I(Text.Length + sizeOffset.X, GetLinesCount() + sizeOffset.Y);
            
            return new Vec2I(MaxLength + sizeOffset.X, GetLinesCount() + sizeOffset.Y);
        }
    }
}