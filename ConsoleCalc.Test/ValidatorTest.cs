using ConsoleCalc.Enums;

namespace ConsoleCalc.Test
{
    public class ValidatorTest
    {
        [Theory]
        [InlineData("*", MathOperations.Multiple),]
        [InlineData("/", MathOperations.Divide)]
        [InlineData("=", MathOperations.Equal)]
        public void Validate_ShouldCollectIssue_WhenFirstCharIsNotPlusOrMinus(string stringValue, MathOperations value)
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.MathOperation, stringValue, value);
            var partsList = new List<StringPart> { stringPart1 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.True(issues.Count > 0);
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal(String.Empty, issues[0].StringBefore);
        }

        [Theory]
        [InlineData("+", MathOperations.Add)]
        [InlineData("-", MathOperations.Substract)]
        public void Validate_ShouldNotCollectIssue_WhenFirstCharIsPlusOrMinus(string stringValue, MathOperations value)
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.MathOperation, stringValue, value);
            var partsList = new List<StringPart> { stringPart1 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.True(issues.Count == 0);
        }

        [Theory]
        [InlineData("*", MathOperations.Multiple),]
        [InlineData("/", MathOperations.Divide)]
        [InlineData("+", MathOperations.Add)]
        [InlineData("-", MathOperations.Substract)]
        public void Validate_ShouldCollectIssue_WhenLastCharIsMathOperation(string stringValue, MathOperations mathOperations)
        {
            //Arrange
            string value = "5";
            StringPart stringPart1 = new(StringPartType.PossibleNumber, value);
            StringPart stringPart2 = new(StringPartType.MathOperation, stringValue, mathOperations);
            var partsList = new List<StringPart> { stringPart1, stringPart2 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.True(issues.Count > 0);
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal(value, issues[0].StringBefore);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenLastCharIsEqual()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            StringPart stringPart2 = new(StringPartType.MathOperation, "=", MathOperations.Equal);
            var partsList = new List<StringPart> { stringPart1, stringPart2 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.True(issues.Count == 0);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenCharTypeTokenProvided()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.Token, "a");
            StringPart stringPart2 = new(StringPartType.Token, "@");
            StringPart stringPart3 = new(StringPartType.PossibleNumber, "56");
            StringPart stringPart4 = new(StringPartType.Token, "&");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3, stringPart4 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.Equal(3, issues.Count);
            Assert.Equal(ValidationErrorType.InvalidCharacter, issues[0].ValidationErrorType);
            Assert.Equal(ValidationErrorType.InvalidCharacter, issues[1].ValidationErrorType);
            Assert.Equal(ValidationErrorType.InvalidCharacter, issues[2].ValidationErrorType);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenMultipleMathOperationOneByOne()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
            StringPart stringPart2 = new(StringPartType.MathOperation, "/");
            StringPart stringPart3 = new(StringPartType.MathOperation, "+");
            StringPart stringPart4 = new(StringPartType.PossibleNumber, "5");
            var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart2, stringPart3, stringPart4 };

            // Act
            var issues = Validator.Validate(partsList);

            // Assert
            Assert.True(issues.Count == 2);
            Assert.Equal(ValidationErrorType.InvalidOrder, issues[0].ValidationErrorType);
            Assert.Equal("5/", issues[0].StringBefore);
        }

        [Fact]
        public void Validate_ShouldCollectIssue_WhenPossibleNumberWithMultipleSeparator()
        {
            //Arrange
            StringPart stringPart1 = new(StringPartType.PossibleNumber, "56,189,5");
            var partsList = new List<StringPart> { stringPart1 };

            // Act
            var issues = Validator.Validate(partsList);
            // Assert
            Assert.Equal(ValidationErrorType.InvalidNumber, issues[0].ValidationErrorType);
            Assert.Equal("", issues[0].StringBefore);
        }

        //[Fact]
        //public void DisplayIssues_ShouldNotPrintWarning_WhenNoIssues()
        //{
        //    // Arrange
        //    List<ValidationError> issues = new();
        //    ValidationErrorSetting colorSchema = new();
        //    var coloredIssues = new ColoredIssues(issues, colorSchema);
        //    var stringWriter = new StringWriter();
        //    Console.SetOut(stringWriter);

        //    // Act
        //    Validator.DisplayIssues(coloredIssues);

        //    // Assert
        //    string output = stringWriter.ToString();
        //    Assert.Equal(string.Empty, output);
        //}

        //[Fact]
        // public void DisplayIssues_ShouldPrintWarning_WhenIssuesFound()
        //{
        //    //Assert
        //    StringPart stringPart1 = new(StringPartType.PossibleNumber, "5");
        //    StringPart stringPart2 = new(StringPartType.MathOperation, "/");
        //    StringPart stringPart3 = new(StringPartType.MathOperation, "+");
        //    var partsList = new List<StringPart> { stringPart1, stringPart2, stringPart3 };
        //    var issues = Validator.Validate(partsList);
        //    ColorSchema colorSchema = new();
        //    var coloredIssues = new ColoredIssues(issues, colorSchema);

        //    var stringWriter = new StringWriter();
        //    Console.SetOut(stringWriter);

        //    // Act
        //    Validator.DisplayIssues(coloredIssues);

        //    // Assert
        //    string result = stringWriter.ToString();
        //    Assert.Contains("5/+", result);
        //}
    }
}
