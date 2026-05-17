using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_Journal.Models;
namespace Travel_Journal.Services
{
    public interface IJournalApi
    {
        Task<List<JournalEntry>> GetEntriesAsync(string? search = null, CancellationToken ct = default);
        Task<JournalEntry?> CreateAsync(string title, string notes, string? photoPath, double? lat, double? lon, CancellationToken ct = default);
        Task<bool> UpdateAsync(JournalEntry entry, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}