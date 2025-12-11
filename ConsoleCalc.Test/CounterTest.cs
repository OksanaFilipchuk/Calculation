using ConsoleCalc.Enums;


namespace ConsoleCalc.Test
{
    public class CounterTest
    {

        [Fact]
        public void Counter_ShouldCount_WhenInputStartsWithMathOperation()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "+5");
            stringPart1.NumberValue = 5;

            StringPart stringPart2 = new(StringPartType.MathOperation, "+", MathOperations.Add);
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "4");
            stringPart3.NumberValue = 4;
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };

            // Act
            var result = Counter.Count(partsList);

            // Assert
            Assert.Equal(9, result);
        }

        [Fact]
        public void Counter_ShouldCount_WhenInputEndsWithEqualSign()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            stringPart1.NumberValue = 5;

            StringPart stringPart2 = new(StringPartType.MathOperation, "+", MathOperations.Add);
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "4");
            stringPart3.NumberValue = 4;
            StringPart stringPart4 = new(StringPartType.MathOperation, "=", MathOperations.Equal);
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3, stringPart4 };

            // Act
            var result = Counter.Count(partsList);

            // Assert
            Assert.Equal(9, result);
        }

        [Fact]
        public void Counter_ShouldThrowExeption_WhenDividingByZero()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            stringPart1.NumberValue = 5;
            StringPart stringPart2 = new(StringPartType.MathOperation, "/", MathOperations.Divide);
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "0");
            stringPart3.NumberValue = 0;
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };

            // Act and Assert
            Assert.Throws<InvalidOperationException>(() => Counter.Count(partsList));
        }
    }
}
