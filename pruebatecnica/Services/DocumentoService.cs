using System.Net.Http.Headers;
using System.Text.Json;

public class DocumentoService
{
    private readonly HttpClient _http;

    public DocumentoService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<DocumentoDto>> GetDocumentosAsync()
    {
        string url = "https://mainserver.ziursoftware.com/Ziur.API/basedatos_01/ZiurServiceRest.svc/api/DocumentosFillsCombos";

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "ae8bad44-7348-11ee-b962-0242ac120002");

        var response = await _http.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<List<DocumentoDto>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}
