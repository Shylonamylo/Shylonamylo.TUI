using System;
using TUI_Lib.ConsoleGraphics.Types;

namespace TUI_Lib.Elements;

public class TextBox : TextBlock
{
    public event Action<string>? OnTextChanged;
    public event Action<ConsoleKey>? OnKeyDown;
    
    private string _text = "";
    
    public override string Text
    {
        get => _text;
        set
        {
            _text = value; 
            OnTextChanged?.Invoke(value);
            if (_cursorPos > _text.Length) 
                _cursorPos = _text.Length;
            Invalidate();
        }
    }

    public override Vec2I Size
    {
        get
        {
            int cursorHeightOffset = (Selected 
                                      && MaxLength > 0 
                                      && _cursorPos > 0 
                                      && Text.Length % MaxLength == 0 
                                      && _cursorPos % MaxLength == 0 
                                      && Text.Length > 0)
                ? 1
                : 0;

            int width = MaxLength;
            int height = GetLinesCount() + cursorHeightOffset;

            if (Border != null)
            {
                width += 2;
                if (Border.FullSize)
                    height += 2;
            }
            
            if(MaxLength==-1) return new Vec2I(width+1+Text.Length + (Selected?1:0), height);
            
            return new Vec2I(width, height);
        }
    }

    public override bool Selectable => true;

    private int _cursorPos;
    
    public override bool HandleKey(ConsoleKeyInfo key)
    {
        int prevCursorPos = _cursorPos;
        bool handled = false;
        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
            case ConsoleKey.DownArrow:
                break;        
            
            case ConsoleKey.LeftArrow:
                
                _cursorPos = _cursorPos>0?_cursorPos-1:0;
                
                if (prevCursorPos != _cursorPos)
                {
                    handled = true;
                }
                
                break;
            
            case ConsoleKey.RightArrow:
                
                _cursorPos = _cursorPos<Text.Length?_cursorPos+1:Text.Length;

                if (prevCursorPos != _cursorPos)
                {
                    handled = true;
                }
                
                break;
            
            case ConsoleKey.Enter:
                handled = true;
                break;
            case ConsoleKey.Home:
                _cursorPos = 0;
                handled = true;
                break;
            case ConsoleKey.End:
                _cursorPos = Text.Length;
                handled = true;
                break;
            
            case ConsoleKey.Backspace:
                RemoveChar(_cursorPos);
                handled = true;
                break;
            
            case ConsoleKey.Delete:
                
                if (_cursorPos < Text.Length)
                {
                    RemoveChar(_cursorPos+1);
                }
                
                handled = true;
                break;

            default:
                if (!char.IsControl(key.KeyChar)) { InsertChar(key.KeyChar); handled = true; }
                break;
        }

        if (handled)
        {
            OnKeyDown?.Invoke(key.Key);
        }
        
        return handled;
    }

    public char GetChar(int pos)
    {
        if (pos < 0 || pos >= Text.Length) return ' ';
        
        char character = Text[pos];
        return character;
    }

    private void InsertChar(char character)
    {
        if (_cursorPos >= 0)
        {
            Text = Text.Insert(_cursorPos, character.ToString());
            _cursorPos++;
        }
        else
        {
            _cursorPos = 0;
        }
    }
    private void RemoveChar(int position)
    {
        if (Text.Length > 0 && position > 0 && position < Text.Length+1)
        {
            if (_cursorPos >= Text.Length)
            {
                _cursorPos = Text.Length;
            }
            else if(position == _cursorPos)
            {
                _cursorPos--;
            }
            
            Text = Text.Remove(position-1, 1);
        }
    }

    public int GetCursorPos()
    {
        return _cursorPos;
    }
}