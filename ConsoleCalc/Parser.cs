using ConsoleCalc.Enums;
using Serilog;
using System.Runtime.CompilerServices;
using System.Text;

[assembly: InternalsVisibleTo("ConsoleCalc.Test")]

namespace ConsoleCalc
{
    internal class Parser
    {
        static public List<StringPart> Parse(string inputString)
        {
            Log.Information($"The parse method started");
            Program.LogToFile($"The parse method started", LogLevels.Info);
            List<StringPart> CharList = new List<StringPart>();
            StringBuilder acc = new StringBuilder();

            for (int i = 0; i < inputString.Length; i++)
            {
                char currentChar = inputString[i];
                if (currentChar >= '0' && currentChar <= '9' || currentChar == '.' || currentChar == ',')
                {
                    acc.Append(currentChar);
                    if (i == inputString.Length - 1)
                    {
                        CharList.Add(new StringPart(StringPartType.PossibleNumber, acc.ToString()));
                        acc.Clear();
                    }

                }
                else if (Enum.IsDefined(typeof(MathOperations), (int)currentChar))
                {
                    if (i == 0 && (currentChar == (char)MathOperations.Add || currentChar == (char)MathOperations.Substract))
                    {
                        acc.Append(currentChar);
                        continue;
                    }

                    if (acc.Length > 0)
                    {
                        CharList.Add(new StringPart(StringPartType.PossibleNumber, acc.ToString()));
                        acc.Clear();
                    }

                    CharList.Add(new StringPart(StringPartType.MathOperation, currentChar.ToString(), GetMathOperationType(currentChar)));

                }
                else 
                {
                    if (acc.Length > 0)
                    {
                        CharList.Add(new StringPart(StringPartType.PossibleNumber, acc.ToString()));
                        acc.Clear();
                    }
                    CharList.Add(new StringPart(StringPartType.Token, currentChar.ToString(), GetMathOperationType(currentChar)));
                }

            }
            return CharList;
        }

        private static MathOperations GetMathOperationType(char input)
        {
            foreach (MathOperations op in Enum.GetValues(typeof(MathOperations)))
            {
                if ((char)op == input)
                {
                    return op;
                }
            }
            return MathOperations.Undefined;
        }

        public static string FromListToString(List<StringPart> list, int? numberOfParts = null)
        {
            //list.ToString();
            

            int count = Math.Min(numberOfParts ?? list.Count, list.Count);
            string result = String.Join("", list.Take(count).Select(p=>p.Value));
            return result;

            //StringBuilder sb = new StringBuilder();
            //for (int i = 0; i < count; i++)
            //{
            //    sb.Append(list[i].Value.ToString());
            //}
            //return sb.ToString();
        }

    }
}
