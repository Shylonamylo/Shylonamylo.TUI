namespace TUI_Lib;

public static class IdGenerator
{
    private static int _id;
    
    public static int GetNewId()
    {
        return Interlocked.Increment(ref _id);
    }
}