namespace ConsoleCalc.Test
{
    public class ParserTests
    {
        [Fact]
        public void Parser_ShouldThrowExeptionIfNotValidChar()
        {
            // Arrange
            string expression = "2+3a";

            // Act & Assert
            var ex = Assert.Throws<FormatException>(() => Parser.Parse(expression));
        }


        [Theory]
        [InlineData("2.5+3", "2.5")]
        [InlineData("1,5", "1,5")]
        [InlineData("-0,7=", "-0,7")]
        [InlineData("+1.5-5=", "+1.5")]
        public void Parser_ShouldVerifyNumberWithSeparator(string expression, string expectedPart)
        {
            // Arrange
            string input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedPart, parts[0].Value);
        }

        [Theory]
        [InlineData("2+4", 3)]
        [InlineData("-1+1", 3)]
        [InlineData("0", 1)]
        [InlineData("-1.5-5=", 4)]
        public void Parser_ShouldReturnCorrectPartsAmount(string expression, int expectedCount)
        {
            // Arrange
            var input = expression;

            // Act
            var parts = Parser.Parse(expression);

            // Assert
            Assert.Equal(expectedCount, parts.Count);
        }

        [Theory]
        [InlineData("")]
        [InlineData("2+3")]
        [InlineData("-1+1*")]
        [InlineData("0")]
        [InlineData("-1.5-5=")]
        [InlineData("-1.5-5+2/8-1,7")]
        public void FromParsedToString_ShouldCreateStringFromFullList(string expression)
        {
            // Arrange
            var parts = Parser.Parse(expression);


            // Act
            var result = Parser.FromParsedToString(parts);

            // Assert
            Assert.Equal(expression, result);
        }

        [Theory]
        [InlineData("", 1, "")]
        [InlineData("2+3", 2, "2+")]
        [InlineData("-1+1*", 3, "-1+1")]
        [InlineData("0", 1, "0")]
        [InlineData("-1.5-5=", 10, "-1.5-5=")]
        [InlineData("-1.5-5+2/8-1,7", 1, "-1.5")]
        public void FromParsedToString_ShouldCreateStringFromDefinedPartsNumber(string expression, int numberOfParts, string expected)
        {
            // Arrange
            var parts = Parser.Parse(expression);


            // Act
            var result = Parser.FromParsedToString(parts, numberOfParts);

            // Assert
            Assert.Equal(result, expected);
        }


    }
}
