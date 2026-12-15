using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace TUI_Lib.ConsoleGraphics.Rendering;

public static class OptimizedConsole
{
    private static readonly StringBuilder _stringBuilder = new();

    private static int _nextX = -1;
    private static int _nextY = -1;
    
    private static int _windowWidth = Console.WindowWidth;

    private static Color _lastFg = Color.Empty;
    private static Color _lastBg = Color.Empty;
    
    public static Color ForegroundColor { get; set; } = Color.White;
    public static Color BackgroundColor { get; set; } = Color.Black;
    
    public static void SetCursorPosition(int x, int y)
    {
        if (x == _nextX && y == _nextY) return;
        
        _stringBuilder.Append($"\x1b[{y+1};{x+1}H");
        
        (_nextX, _nextY) = (x, y);
    }

    public static void SetColor(Color foreground, Color background)
    {
        ForegroundColor = foreground;
        BackgroundColor = background;
    }
    
    public static void WriteLine(string text)
    {
        AppendColor();
        
        _stringBuilder.Append(text);
        _stringBuilder.Append("\n");
        
        _nextX = -1;
        _nextY = -1;
    }

    public static void Write(string text)
    {
        AppendColor();
        
        _stringBuilder.Append(text);
        
        _nextX += text.Length;
        if (_nextX >= _windowWidth) { _nextX = -1; _nextY = -1; }
    }
    
    public static void Write(StringBuilder text)
    {
        AppendColor();

        _stringBuilder.Append(text);

        _nextX += text.Length;
        if (_nextX >= _windowWidth) { _nextX = -1; _nextY = -1; }
    }

    private static void AppendColor()
    {
        bool fgChanged = ForegroundColor != _lastFg;
        bool bgChanged = BackgroundColor != _lastBg;
        if (!fgChanged && !bgChanged) return;

        _stringBuilder.Append("\x1b[");
        if (fgChanged)
        {
            _stringBuilder.Append($"38;2;{ForegroundColor.R};{ForegroundColor.G};{ForegroundColor.B}");
            if (bgChanged) _stringBuilder.Append(';');
            _lastFg = ForegroundColor;
        }
        if (bgChanged)
        {
            _stringBuilder.Append($"48;2;{BackgroundColor.R};{BackgroundColor.G};{BackgroundColor.B}");
            _lastBg = BackgroundColor;
        }
        _stringBuilder.Append('m');
    }
    
    public static void Flush()
    {
        if (_stringBuilder.Length <= 8) return;
        
        _stringBuilder.Append("\x1b[?2026l");
        
        foreach (var chunk in _stringBuilder.GetChunks()) 
            Console.Out.Write(chunk.Span);
        
        _stringBuilder.Clear();
        _stringBuilder.Append("\x1b[?2026h");
    }
    
    public static void Reset()
    {
        _stringBuilder.Clear();
        _lastFg = Color.Empty;
        _lastBg = Color.Empty;
        _nextX = -1;
        _nextY = -1;
        _stringBuilder.Append("\x1b[?2026h");
        Console.Write("\x1b[0m\x1b[2J\x1b[H");
        _windowWidth = Console.WindowWidth;
    }
    
}