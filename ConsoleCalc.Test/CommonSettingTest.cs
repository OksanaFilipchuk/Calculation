using ConsoleCalc.Setting;
using NSubstitute;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleCalc.Test

{
    public class CommonSettingTest

    {
        private readonly CommonSetting _sut;
        private readonly IFileSystem _fileSystem;
        private readonly JsonSerializerOptions _options;


        public CommonSettingTest()
        {
            _fileSystem = Substitute.For<IFileSystem>();
            _sut = new CommonSetting(fileSystem: _fileSystem);
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = {
                new JsonStringEnumConverter() }
            };
        }


        [Fact]
        public void Load_ShouldReturnSettingsFromFile_WhenFileContaineAllCorrectFields()
        {
            // Arrange
            var fileSystem = Substitute.For<IFileSystem>();
            var defaultSetting = new CommonSetting(fileSystem: fileSystem);
            var sut = new CommonSetting(fileSystem: fileSystem)
            {
                WindowTitle = "UserCalculator",
                BackgroundColor = ConsoleColor.Red,
                AutomaticalyRunNextCalculation = false,
                CursorVisible = true
            };

            fileSystem.Exists(Arg.Any<string>()).Returns(true);
            var json = JsonSerializer.Serialize(sut);
            fileSystem.ReadAllText(Arg.Any<string>()).Returns(json);

            // Act
            var result = sut.Load() as CommonSetting;

            // Assert
            fileSystem.Received(1).Exists(Arg.Any<string>());
            fileSystem.Received(1).ReadAllText(Arg.Any<string>());

            Assert.NotSame(result, sut);
            Assert.Equal(result.WindowTitle, sut.WindowTitle);
            Assert.Equal(result.BackgroundColor, sut.BackgroundColor);
            Assert.Equal(result.AutomaticalyRunNextCalculation, sut.AutomaticalyRunNextCalculation);
            Assert.Equal(result.CursorVisible, sut.CursorVisible);
            Assert.NotEqual(result, defaultSetting);

        }


        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Load_ReturnsDefaultSetting_WhenFileIsEmptyOrWhitespace(string fileContent)
        {

            // ARRANGE
            var fileSystem = Substitute.For<IFileSystem>();
            var sut = new CommonSetting(fileSystem);

            fileSystem.Exists(Arg.Any<string>()).Returns(true);
            fileSystem.ReadAllText(Arg.Any<string>()).Returns(fileContent);

            // ACT
            var result = sut.Load();

            // ASSERT
            Assert.Same(sut, result);

        }


        [Fact]
        public void Load_ReturnsDefaultSetting_WhenFileIsMalformed()
        {
            // ARRANGE
            var fileSystem = Substitute.For<IFileSystem>();
            var sut = new CommonSetting(fileSystem);

            fileSystem.Exists(Arg.Any<string>()).Returns(true);
            fileSystem.ReadAllText(Arg.Any<string>()).Returns("{\"WindowTitleMalformed\":\"Malformed\", \"BackgroundColorMalformed\": \"Malformed\", \"AutomaticalyRunNextCalculation\": \"Malformed\"}");

            // ACT
            var result = sut.Load() as CommonSetting;


            // Assert
            fileSystem.Received(1).Exists(Arg.Any<string>());
            fileSystem.Received(1).ReadAllText(Arg.Any<string>());
            Assert.Same(sut, result);
        }

        [Fact]
        public void Load_ReturnsDefaultSetting_WhenFileContainsUnnesesaryFields()
        {
            // ARRANGE
            var fileSystem = Substitute.For<IFileSystem>();
            var sut = new CommonSetting(fileSystem);

            fileSystem.Exists(Arg.Any<string>()).Returns(true);
            fileSystem.ReadAllText(Arg.Any<string>()).Returns("{\"WindowTitle\":\"UserCalculator\",\"CursorVisible\":true,\"AutomaticalyRunNextCalculation\":false,\"BackgroundColor\":\"Red\", \"Additional\": \"AdditionalValue\"}");

            // ACT
            var result = sut.Load() as CommonSetting;


            // ASSERT
            fileSystem.Received(1).Exists(Arg.Any<string>());
            fileSystem.Received(1).ReadAllText(Arg.Any<string>());
            Assert.NotSame(result, sut);
            Assert.Equal(result.WindowTitle, "UserCalculator");
            Assert.Equal(result.BackgroundColor, ConsoleColor.Red);
            Assert.Equal(result.AutomaticalyRunNextCalculation, false);
            Assert.Equal(result.CursorVisible, true);
        }

        [Fact]
        public void Save_ShouldSaveJsonFile_()
        {
            // ARRANGE
            var fileSystem = Substitute.For<IFileSystem>();
            var sut = new CommonSetting(fileSystem);

            // ACT
            sut.Save();

            // ASSERT
            fileSystem.Received(1).WriteAllText(sut.getFullPath(), "{\"WindowTitle\":\"Calculator\",\"CursorVisible\":true,\"AutomaticalyRunNextCalculation\":false,\"BackgroundColor\":\"Black\"}");
        }



        [Fact]
        public void Save_ShouldSaveFileWithAllFieldsFromReferenceList()
        {
            // Arrange
            var expected = JsonSerializer.Deserialize<Dictionary<string, object>>(TestData.ReferenceList.CommonSettings, _options);

            // Act
            _sut.Save();
            var call = _fileSystem.ReceivedCalls().Single();
            var args = call.GetArguments();
            string capturedJson = (string)args[1];

            var result = JsonSerializer.Deserialize<Dictionary<string, object>>(capturedJson, _options);

            // Assert
            foreach (var key in expected.Keys)
            {
                Assert.True(result.ContainsKey(key), $"Key '{key}' is missing in the settings.");
            }
        }
    }
}
