using TUI_Lib.ConsoleGraphics.Buffering;
using TUI_Lib.Elements;
using TUI_Lib.Interfaces;

namespace TUI_Lib.Renderers;

public class TextBoxRenderer : IElementRenderer
{
    public void Render(Element element, IDrawableCanvas canvas)
    {
        TextBox textBox = (TextBox)element;
        
        canvas.DrawFilledBox(textBox.Position.X, textBox.Position.Y, textBox.Size.X, textBox.Size.Y, '█', textBox.Style with{ForegroundColor = textBox.Style.BackgroundColor});

        int yOffset = textBox.Border is { FullSize: true }?1:0; 

        canvas.DrawBorder(textBox.Position.X, textBox.Position.Y, textBox.Size.X,  textBox.Size.Y, textBox.Border, textBox.Style);

        if (textBox.MaxLength == -1)
        {
            canvas.WriteString(textBox.Position.X+1, textBox.Position.Y+yOffset, textBox.Text, textBox.Style);
        }
        else
        {
            canvas.WriteStringWrapped(textBox.Position.X+1, textBox.Position.Y+yOffset, textBox.Text, textBox.MaxLength, textBox.Style);
        }

        if (!textBox.Selected) return;
        
        int cursorPos = textBox.GetCursorPos();

        canvas.SetCell(textBox.Position.X + 1 + (textBox.MaxLength==-1 ? cursorPos : cursorPos % textBox.MaxLength),
            textBox.Position.Y + (textBox.MaxLength==-1?yOffset:yOffset + cursorPos / textBox.MaxLength),
            textBox.GetChar(cursorPos), textBox.Style.GetInverted());

    }
}