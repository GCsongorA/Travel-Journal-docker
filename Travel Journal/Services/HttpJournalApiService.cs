using System.Net.Http.Json;
using Travel_Journal.Models;

namespace Travel_Journal.Services;

public sealed class HttpJournalApiService : IJournalApi
{
    private readonly HttpClient http;

    // Use 10.0.2.2 for Android emulator (maps to host localhost).
    // Use localhost for Windows/iOS simulator.
    private const string BaseUrl = "http://10.0.2.2:5050/api/journal";

    public HttpJournalApiService(HttpClient httpClient)
    {
        http = httpClient;
    }

    public async Task<List<JournalEntry>> GetEntriesAsync(
        string? search = null, CancellationToken ct = default)
    {
        var url = string.IsNullOrWhiteSpace(search)
            ? BaseUrl
            : $"{BaseUrl}?search={Uri.EscapeDataString(search)}";

        return await http.GetFromJsonAsync<List<JournalEntry>>(url, ct)
               ?? new List<JournalEntry>();
    }

    public async Task<JournalEntry?> CreateAsync(
        string title, string notes, string? photoPath,
        double? lat, double? lon, CancellationToken ct = default)
    {
        var payload = new JournalEntry
        {
            Title = title,
            Note = notes,
            PhotoPath = photoPath,
            Latitude = lat,
            Longitude = lon,
            Created = DateTime.UtcNow
        };

        var response = await http.PostAsJsonAsync(BaseUrl, payload, ct);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<JournalEntry>(cancellationToken: ct)
            : null;
    }

    public async Task<bool> UpdateAsync(JournalEntry entry, CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync($"{BaseUrl}/{entry.Id}", entry, ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"{BaseUrl}/{id}", ct);
        return response.IsSuccessStatusCode;
    }
}