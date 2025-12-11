using ConsoleCalc.Enums;

namespace ConsoleCalc.Test
{
    public class ParserTests
    {

        [Theory]
        [InlineData("0", "0")]
        [InlineData("5", "5")]
        [InlineData("20", "20")]
        [InlineData("0596", "0596")]
        public void Parser_ShouldParse_WhenNumberProvided(string expression, string expected)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(input);

            // Assert
            Assert.Equal(expected, parts[0].Value);
            Assert.Equal(StringPartType.PossibleNumber, parts[0].CharType);
            Assert.Equal(MathOperations.Undefined, parts[0].MathOperation);
        }

        [Theory]
        [InlineData("1+2.5", "2.5")]
        [InlineData("1+1,5", "1,5")]
        [InlineData("1+1,5.5", "1,5.5")]
        public void Parser_ShouldParse_WhenNumberWithSeparatorProvided(string expression, string expectedPart)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedPart, parts[2].Value);
            Assert.Equal(StringPartType.PossibleNumber, parts[2].CharType);
        }

        [Theory]
        [InlineData("+359", "+359")]
        [InlineData("-268", "-268")]
        [InlineData("-0,7", "-0,7")]
        [InlineData("+1.5", "+1.5")]
        public void Parser_ShouldParse_WhenFirstNumberWithSignProvided(string expression, string expectedPartValue)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedPartValue, parts[0].Value);
            Assert.Equal(StringPartType.PossibleNumber, parts[0].CharType);
            Assert.Equal(MathOperations.Undefined, parts[0].MathOperation);
        }

        [Theory]
        [InlineData("1+5", "+", MathOperations.Add)]
        [InlineData("1-5", "-", MathOperations.Substract)]
        [InlineData("1/5", "/", MathOperations.Divide)]
        [InlineData("1*5", "*", MathOperations.Multiple)]
        [InlineData("1*-5", "*", MathOperations.Multiple)]
        public void Parser_ShouldParse_WhenMathOperatorProvided(string expression, string expectedPartValue, MathOperations expectedMathOperation)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedPartValue, parts[1].Value);
            Assert.Equal(StringPartType.MathOperation, parts[1].CharType);
            Assert.Equal(expectedMathOperation, parts[1].MathOperation);
        }

        [Theory]
        [InlineData("d", "d")]
        [InlineData("a2.5", "a")]
        [InlineData("&a5", "&")]
        public void Parser_ShouldParse_WhenRestCharsProvided(string expression, string expected)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expected, parts[0].Value);
            Assert.Equal(StringPartType.Token, parts[0].CharType);
            Assert.Equal(MathOperations.Undefined, parts[0].MathOperation);
        }

        [Theory]
        [InlineData("2+4", 3)]
        [InlineData("-1+1", 3)]
        [InlineData("0", 1)]
        [InlineData("-1.5-5=", 4)]
        [InlineData("-1.5-5/0=", 6)]
        public void Parser_ShouldReturnCorrectPartsAmount_WhenCorrectInputProvided(string expression, int expectedCount)
        {
            // Arrange
            var input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedCount, parts.Count);
        }

        [Theory]
        [InlineData("2a+9", 4)]
        [InlineData("a%", 2)]
        [InlineData("3.5er!", 4)]
        public void Parser_ShouldReturnCorrectPartsAmount_WhenInputContainsInvalidChars(string expression, int expectedCount)
        {
            // Arrange
            var input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedCount, parts.Count);
        }

        [Fact]
        public void FromParsedToString_ShouldCreateStringFromFullList_WhenPartsNumberIsNotProvided()
        {
            // Arrange
            String expectedString = "5.6+80";
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5.6");
            StringPart stringPart2 = new(StringPartType.MathOperation, "+", MathOperations.Add);
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "80");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };

            // Act
            var result = Parser.FromListToString(partsList);

            // Assert
            Assert.Equal(expectedString, result);
        }

        [Fact]
        public void FromParsedToString_ShouldCreateStringFromFullList_WhenPartsNumberProvided()
        {
            // Arrange
            String expectedString = "5.6+";
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5.6");
            StringPart stringPart2 = new(StringPartType.MathOperation, "+", MathOperations.Add);
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "80");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };

            // Act
            var result = Parser.FromListToString(partsList, 2);

            // Assert
            Assert.Equal(expectedString, result);
        }
    }
}
