using TUI_Lib.ConsoleGraphics.Buffering;
using TUI_Lib.ConsoleGraphics.Types;
using TUI_Lib.Elements;
using TUI_Lib.Interfaces;

namespace TUI_Lib.Renderers;

public class StackPanelRenderer : IElementRenderer
{
    public void Render(Element element, IDrawableCanvas canvas)
    {
        StackPanel stackPanel = (StackPanel)element;
        if (stackPanel.Horizontal)
        {
            int offsetX = stackPanel.Position.X;
            int offsetY = stackPanel.Position.Y;
            foreach (var childElement in stackPanel.Elements)
            {
                if(offsetX>canvas.Width){break;}
                Vec2I position = new(offsetX, offsetY);
                
                childElement.Position = position;
                
                offsetX += childElement.Size.X + 2;
                Painter.Paint(childElement, canvas);
            }
        }
        else
        {
            int offsetX = stackPanel.Position.X;
            int offsetY = stackPanel.Position.Y;
            foreach (var childElement in stackPanel.Elements)
            {
                if(offsetY>canvas.Height){break;}
                
                Vec2I position = new(offsetX, offsetY);
                
                childElement.Position = position;
                
                offsetY += childElement.Size.Y;
                Painter.Paint(childElement, canvas);
            }
        }
    }
}