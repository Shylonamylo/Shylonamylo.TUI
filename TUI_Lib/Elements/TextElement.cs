using System;

namespace TUI_Lib.Elements;

public class TextElement : Element
{
    private string _text = "";
    private int _maxLength = -1;

    public virtual string Text
    {
        get => _text;
        set
        {
            _text = value; 
            Invalidate();
        }
    }

    public int MaxLength
    {
        get => _maxLength;
        set
        {
            if (value == 0)
            {
                _maxLength = 1;
                return;
            }
            _maxLength = Math.Clamp(value, -1, int.MaxValue);
        }
    }

    public virtual int GetLinesCount()
    {
        if(MaxLength == -1) return 1;
        
        var result = (Text.Length + MaxLength-1) / MaxLength;
        
        return result == 0 ? 1 : result;
    }
}