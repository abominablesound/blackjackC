using blackjackC.Lib;

namespace ConsoleApp;

public class Utils
{
    public static void Pause(int milliseconds)
    {
        try
        {
            Thread.Sleep(milliseconds / UserSettings.GameSpeed);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Configuration time value invalid, passing over time skip...");
        }

    }
}