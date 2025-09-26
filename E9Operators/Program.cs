using System;

public class TimeConverter
{
    public static void Main(string[] args)
    {
            Console.WriteLine("Input any amount of seconds:\n");
            int userinput = int.Parse(Console.ReadLine());
            
            int days = userinput / 86400;
            int remainingSecondsAfterDays = userinput % 86400;
            
            int hours = remainingSecondsAfterDays / 3600;
            int remainingSecondsAfterHours = remainingSecondsAfterDays % 3600;
            
            int minutes = remainingSecondsAfterHours / 60;
            int seconds = remainingSecondsAfterHours % 60;
            
            double fractionalDays = userinput / 86400.0;
            
            Console.WriteLine($"{userinput} seconds is equal to:\n");
            Console.WriteLine($"Days: {days}");
            Console.WriteLine($"Hours: {hours}");
            Console.WriteLine($"Minutes: {minutes}");
            Console.WriteLine($"Seconds: {seconds}");
            Console.WriteLine($"{days} : {hours} : {minutes} : {seconds}");
            Console.WriteLine($"As fractional days: {fractionalDays:F6}");
    }
}