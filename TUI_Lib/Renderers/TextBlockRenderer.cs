using TUI_Lib.ConsoleGraphics.Buffering;
using TUI_Lib.Elements;
using TUI_Lib.Interfaces;

namespace TUI_Lib.Renderers;

public class TextBlockRenderer : IElementRenderer
{
    public void Render(Element element, IDrawableCanvas canvas)
    {
        TextBlock textBlock = (TextBlock)element;
        
        canvas.DrawFilledBox(textBlock.Position.X, textBlock.Position.Y, textBlock.Size.X, textBlock.Size.Y, '█', textBlock.Style with{ForegroundColor = textBlock.Style.BackgroundColor});
        
        canvas.DrawBorder(textBlock.Position.X, textBlock.Position.Y, textBlock.Size.X, textBlock.Size.Y, textBlock.Border, textBlock.Style);

        int linesCount = textBlock.GetLinesCount();
        
        int textOffset = (textBlock.Size.Y - linesCount < 0 ? 1 : textBlock.Size.Y - linesCount)
                         +(textBlock.Border is { FullSize: true }?0:1);
        if (textBlock.MaxLength == -1)
        {
            canvas.WriteString(textBlock.Position.X+1, textBlock.Position.Y+textOffset-1, textBlock.Text, textBlock.Style);
        }
        else
        {
            canvas.WriteStringWrapped(textBlock.Position.X+1, textBlock.Position.Y+textOffset-1, textBlock.Text, textBlock.MaxLength, textBlock.Style);
        }
    }
}