using Calculator.Logic;
using ConsoleCalc;
using Setting;
using Logging;
using Logging.Enums;


internal class Program
{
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
            if (result.IsSuccess)
            {
                VisualisationService.DisplayResult(result.Value);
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
                string runNext = Console.ReadLine().ToLower();
                isRunning = runNext == "y";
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

        switch (hex.ToUpper()) {
            case "#FF0000": color = ConsoleColor.Red;
                break;
            case "#00FF00": color = ConsoleColor.Green;
                break;
            case "#0000FF": color = ConsoleColor.Blue;
                break;
            case "#FFFF00": color = ConsoleColor.Yellow;
                break;
            case "#000000": color = ConsoleColor.Black;
                break;
            case "#FFFFFF": color = ConsoleColor.White;
                break;
            default: color = ConsoleColor.DarkBlue;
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