namespace WinFormsCalc;

using DTOs.DTO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

public class CountService
{
    private readonly HttpClient _client;

    public CountService()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001/api/")
        };
    }

    public async Task<ComputationDTO> CountAsync(NewCalculationDTO newCalculationDTO)
    {
        var json = JsonSerializer.Serialize(newCalculationDTO);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("computation/calculate", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        ComputationDTO result = JsonSerializer.Deserialize<ComputationDTO>(responseJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return result;
    }
}

