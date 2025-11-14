using ConsoleCalc.Enums;

namespace ConsoleCalc.Test
{
    public class ValidatorTest
    {
        [Theory]
        [InlineData("/")]
        [InlineData("*")]
        [InlineData("=")]
        public void Validate_ShouldCollectIssue_WhenIncorectFirstMathOperation(string value)
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.MathOperation, value);
            var partsList = new List<StringPart> { stringPart1 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal(String.Empty, issues[0].StringBefore);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenLastCharIsMathOperation()
        {
            //Arrange
            String stringBefore = "5";
            StringPart stringPart1 = new(StringPartType.PossibleNumber, stringBefore);
            StringPart stringPart2 = new(StringPartType.MathOperation, "/");
            var partsList = new List<StringPart> { stringPart1, stringPart2 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal(stringBefore, issues[0].StringBefore);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenCharTypeTokenProvided()
        {
            //Arrange
            String stringBefore = "5";
            StringPart stringPart1 = new(StringPartType.PossibleNumber, stringBefore);
            StringPart stringPart2 = new(StringPartType.Token, "a");
            StringPart stringPart3 = new(StringPartType.Token, "=");
            var partsList = new List<StringPart> {  stringPart1, stringPart2, stringPart3 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.Equal(ValidationErrorType.InvalidCharacter, issues[0].ValidationErrorType);
            Assert.Equal(stringBefore, issues[0].StringBefore);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenMultipleMathOperationOneByOne()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            StringPart stringPart2 = new(StringPartType.MathOperation, "/");
            StringPart stringPart3 = new(StringPartType.MathOperation, "+");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal("5/", issues[0].StringBefore);
        }

        //[Fact]
        //public void Validate_ShouldCollectIssue_WhenPossibleNumberWithMultipleSeparator()
        //{
        //    // Act
        //    StringPart stringPart1 = new(StringPartType.PossibleNumber, "5,0.1");
        //    var partsList = new List<StringPart> { stringPart1 };
        //    var issues = Validator.Validate(partsList);
        //    // Assert
        //    Assert.Equal(ValidationErrorType.InvalidNumber, issues[0].ValidationErrorType);
        //    Assert.Equal("", issues[0].StringBefore);
        //}

        [Fact]
        public void DisplayIssues_ShouldNotPrintWarning_WhenNoIssues()
        {
            // Arrange
            List<ValidationError> issues = new();
            ColorSchema colorSchema = new();
            var coloredIssues = new ColoredIssues(issues, colorSchema);
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            // Act
            Validator.DisplayIssues(coloredIssues);

            // Assert
            string output = stringWriter.ToString();
            Assert.Equal(string.Empty, output);
        }

        [Fact]
         public void DisplayIssues_ShouldPrintWarning_WhenIssuesFound()
        {
            //Assert
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            StringPart stringPart2 = new(StringPartType.MathOperation, "/");
            StringPart stringPart3 = new(StringPartType.MathOperation, "+");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };
            var issues = Validator.Validate(partsList);
            ColorSchema colorSchema = new();
            var coloredIssues = new ColoredIssues(issues, colorSchema);

            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            // Act
            Validator.DisplayIssues(coloredIssues);

            // Assert
            string result = stringWriter.ToString();
            Assert.Contains("5/+", result);
        }
    }
}
