using System.Text;
using TUI_Lib.ConsoleGraphics.Buffering;
using TUI_Lib.ConsoleGraphics.Colors;

namespace TUI_Lib.ConsoleGraphics.Rendering;

public class Renderer
{
    private readonly StringBuilder _stringBuilder = new();
    public void Draw(Canvas canvas)
    {
        int width = canvas.Width;
        int height = canvas.Height;

        for (int y = 0; y < height; y++)
        {
            int startX = -1;
            Style? lastStyle = null;
            
            for (int x = 0; x < width; x++)
            {
                if (canvas.HasChanged(x, y))
                {
                    Cell cell = canvas.GetCell(x, y);
                    
                    if (startX == -1)
                    {
                        startX = x;
                        lastStyle = cell.Style;
                        _stringBuilder.Append(cell.Char);
                    }
                    else
                    {
                        if (cell.Style != lastStyle)
                        {
                            Flush(startX, y, _stringBuilder, lastStyle ?? Style.Default);
                            startX = x;
                            lastStyle = cell.Style;
                            _stringBuilder.Clear();
                            _stringBuilder.Append(cell.Char);
                        }
                        else
                        {
                            _stringBuilder.Append(cell.Char);
                        }
                    }
                }
                else
                {
                    if (startX != -1)
                    {
                        Flush(startX, y, _stringBuilder, lastStyle ?? Style.Default);
                        startX = -1;
                        _stringBuilder.Clear();
                    }
                }
            }
            if (startX != -1)
            {
                Flush(startX, y, _stringBuilder, lastStyle ?? Style.Default);
                _stringBuilder.Clear();
            }
        }
        OptimizedConsole.Flush();
        canvas.Commit();
        _stringBuilder.Clear();
    }

    private void Flush(int x, int y, StringBuilder stringBuilder, Style style)
    {
        if(stringBuilder.Length == 0) return;

        try 
        {
            OptimizedConsole.ForegroundColor = style.ForegroundColor;
            OptimizedConsole.BackgroundColor = style.BackgroundColor;
        
            OptimizedConsole.SetCursorPosition(x, y);
            OptimizedConsole.Write(stringBuilder);
        }
        catch
        {
            // ignored
        }
    }

    public void Reset() => OptimizedConsole.Reset();
}