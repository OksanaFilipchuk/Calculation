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
            List<StringPart> parsed = [];
            try
            {
                parsed = Parser.Parse(inputString!);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Logger.LogToFile(e.Message, LogLevels.Error);
            }

            string parsedString = Parser.FromListToString(parsed);
            if (parsedString.Length > 0)
            {
                Console.WriteLine("Your expression:");
                Console.WriteLine(parsedString);
            }
            else
            {
                Log.Information($"Parsed string:  {parsedString}");
                Logger.LogToFile($"Parsed string:  {parsedString}", LogLevels.Info);
                Console.WriteLine("Your expression is empty");
            }


            Log.Information($"Parsed string:  {parsedString}");
            Logger.LogToFile($"Parsed string:  {parsedString}", LogLevels.Info);

            List<ValidationError> issues = Validator.Validate(parsed);
            if (issues.Count > 0)
            {
                Log.Warning("Validation issues found");
                Logger.LogToFile("Validation issues found", LogLevels.Warning);

                VisualisationService.DisplayIssues(new ColoredIssues(issues, validationErrorSetting as ValidationErrorSetting));
                Log.Information("The issues have been displayed");
                Logger.LogToFile("The issues have been displayed", LogLevels.Info);
            }
            else
            {
                Log.Information("No validation issues found");
                Logger.LogToFile("No validation issues found", LogLevels.Info);

                try
                {
                    double result = Counter.Count(parsed);
                    VisualisationService.DisplayResult(result);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Log.Error(e.Message);
                    Logger.LogToFile(e.Message, LogLevels.Error);
                }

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