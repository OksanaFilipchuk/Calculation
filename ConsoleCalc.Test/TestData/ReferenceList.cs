namespace ConsoleCalc.Test.TestData;

internal class ReferenceList
{

    public static string CommonSettings = """
                {
                    "WindowTitle": "Calculator",
                    "BackgroundColor": "Black",
                    "CursorVisible": true,
                    "AutomaticalyRunNextCalculation": false
                }
                """;
    public static string ValidationErrorSetting = """
                {
                    "MessageColor": "White",
                    "StringBeforeColor": "Green",
                    "TargetCharColor": "Black"
                }
                """;
    public static string SeparatorSettings = """
                {
                    "NewCountIndent": "Green",
                    "NewCountSeparator": 40
                }
                """;

}
