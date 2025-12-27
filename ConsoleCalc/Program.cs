using Calculator.Logic;
using ConsoleCalc;
using ConsoleCalc.Enums;
using ConsoleCalc.Setting;
using Serilog;

internal class Program
{
    private static void Main(string[] args)
    {

        var commonSetting = (CommonSetting)new CommonSetting().Load();
        commonSetting.Save();
        commonSetting.Apply();

        var separatorSettings = (SeparatorSettings)new SeparatorSettings().Load();
        separatorSettings.Save();

        var validationErrorSetting = (ValidationErrorSetting)new ValidationErrorSetting().Load();
        validationErrorSetting.Save();

        Logger.ConfigSerilog();
        bool isRunning = true;
        Log.Information("The app started");
        Logger.LogToFile("The app started", LogLevels.Info);
        Console.WriteLine("========Calculator=======");

        while (isRunning)
        {
            Console.WriteLine("What would like to count? Provide expression. Press Enter to see result");
            string inputString = Console.ReadLine();
            Log.Information($"Received input {inputString}");
            Logger.LogToFile($"Received input {inputString}", LogLevels.Info);
            var result = InputProcessor.Process(inputString);
            if (result.Value != null)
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
                Log.Information("The new calculation selected");
                Logger.LogToFile("The new calculation selected", LogLevels.Info);
            }
            else
            {
                Log.Information("The app is closing");
                Logger.LogToFile("The app is closing", LogLevels.Info);

            }

        }
    }


}