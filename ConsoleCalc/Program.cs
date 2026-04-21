using Calculator.Logic;
using Calculator.Logic.Comparers;
using Calculator.Logic.Models;
using ConsoleCalc;
using Logging;
using Logging.Enums;
using Setting;


internal class Program
{
    private static List<CalculationResult> CalculationHistory = new List<CalculationResult>();
    private static int CalculationHistoryLimit = 20;
    private static void Main(string[] args)
    {
        var commonSetting = (CommonSetting)new CommonSetting().Load();
        commonSetting.Save();
        ApplySettings(commonSetting);

        var separatorSettings = (SeparatorSettings)new SeparatorSettings().Load();
        separatorSettings.Save();

        var validationErrorSetting = (ValidationErrorSetting)new ValidationErrorSetting().Load();
        validationErrorSetting.Save();

        bool isRunning = true;
        Logger.LogToFile("The app started", LogLevels.Info);
        Console.WriteLine("========Calculator=======");

        while (isRunning)
        {
            Console.WriteLine("What would like to count? Provide expression. Press Enter to see result");
            string inputString = Console.ReadLine();
            Logger.LogToFile($"Received input {inputString}", LogLevels.Info);
            var result = InputProcessor.Process(inputString);
            if (CalculationHistory.Count > CalculationHistoryLimit)
            {
                CalculationHistory.RemoveAt(0);
            }
            CalculationHistory.Add(result);
            if (result.IsSuccess)
            {
                VisualisationService.DisplayResult(result.Value.Value);
            }

            if (result.Issues.Count > 0)
            {
                VisualisationService.DisplayIssues(new ColoredIssues(result.Issues, validationErrorSetting as ValidationErrorSetting));
            }


            if (commonSetting.AutomaticalyRunNextCalculation)
            {
                isRunning = true;
            }
            else
            {
                Console.WriteLine("Press 'y' to continue. Press any another key to exit");
                var key = Console.ReadKey(true).KeyChar;
                isRunning = key == 'y' || key == 'Y';
            }
            Console.WriteLine("Press 'h' to see last calculations.");
            Console.WriteLine("Press 's' to see sorted last calculations by result value.");
            Console.WriteLine("Press 'i' to see sorted last calculations by number of issues.");
            var keyChar = Console.ReadKey(true).KeyChar;
            if (keyChar == 'h' || keyChar == 'H')
            {
                VisualisationService.DisplayCalculationHistory(CalculationHistory);
            }
            if (keyChar == 's' || keyChar == 'S')
            {
                var sortedHistory = new List<CalculationResult>(CalculationHistory);
                sortedHistory.Sort();
                VisualisationService.DisplayCalculationHistory(sortedHistory);
            }
            if (keyChar == 'i' || keyChar == 'I')
            {
                var sortedHistory = new List<CalculationResult>(CalculationHistory);
                sortedHistory.Sort(new IssuesCountComparer());
                VisualisationService.DisplayCalculationHistory(sortedHistory);
            }


            if (isRunning)
            {
                Logger.LogToFile("The new calculation selected", LogLevels.Info);
            }
            else
            {
                Logger.LogToFile("The app is closing", LogLevels.Info);

            }

        }
    }

    private static void ApplySettings(CommonSetting commonSetting)
    {
        Console.Title = commonSetting.WindowTitle;
        Console.BackgroundColor = GetConsoleColor(commonSetting.BackgroundColor);
        Console.CursorVisible = commonSetting.CursorVisible;
        Console.Clear();
    }

    private static ConsoleColor GetConsoleColor(string hex)
    {
        ConsoleColor color;

        switch (hex.ToUpper())
        {
            case "#FF0000":
                color = ConsoleColor.Red;
                break;
            case "#00FF00":
                color = ConsoleColor.Green;
                break;
            case "#0000FF":
                color = ConsoleColor.Blue;
                break;
            case "#FFFF00":
                color = ConsoleColor.Yellow;
                break;
            case "#000000":
                color = ConsoleColor.Black;
                break;
            case "#FFFFFF":
                color = ConsoleColor.White;
                break;
            default:
                color = ConsoleColor.DarkBlue;
                break;

        }
        return color;
        //return hex.ToUpper() switch
        //{
        //    "#FF0000" => ConsoleColor.Red,
        //    "#00FF00" => ConsoleColor.Green,
        //    "#0000FF" => ConsoleColor.Blue,
        //    "#FFFF00" => ConsoleColor.Yellow,
        //    "#000000" => ConsoleColor.Black,
        //    "#FFFFFF" => ConsoleColor.White,
        //    _ => ConsoleColor.DarkBlue
        //};
    }

}