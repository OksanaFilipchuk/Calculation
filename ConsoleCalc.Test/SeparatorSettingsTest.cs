using ConsoleCalc.Setting;
using NSubstitute;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleCalc.Test;

public class SeparatorSettingsTest
{
    private readonly SeparatorSettings _sut;
    private readonly IFileSystem _fileSystem;
    private readonly JsonSerializerOptions _options;

    public SeparatorSettingsTest()
    {
        _fileSystem = Substitute.For<IFileSystem>();
        _sut = new SeparatorSettings(fileSystem: _fileSystem);
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    [Fact]
    public void Save_ShouldSaveFileWithAllFieldsFromReferenceList()
    {
        // Arrange
        var expected = JsonSerializer.Deserialize<Dictionary<string, object>>(TestData.ReferenceList.SeparatorSettings, _options);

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
