using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_Journal.Models;
namespace Travel_Journal.Services
{
    public sealed class JournalApiServices : IJournalApi
    {
        private readonly SQLiteAsyncConnection db;
        private bool isInitialized;
        public JournalApiServices()
        {
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dbPath = Path.Combine(folder, "journal.db3");
            db = new SQLiteAsyncConnection(dbPath);
        }
        private async Task InitializeAsync()
        {
            if (!isInitialized)
            {
                await db.CreateTableAsync<JournalEntry>();
                isInitialized = true;
            }
        }
        public async Task<JournalEntry?> CreateAsync(string title, string notes, string? photoPath, double? lat, double? lon, CancellationToken ct = default)
        {
            await InitializeAsync();
            var entry = new JournalEntry
            {
                Title = title,
                Note = notes,
                PhotoPath = photoPath,
                Latitude = lat,
                Longitude = lon,
                Created = DateTime.UtcNow
            };
            int rows = await db.InsertAsync(entry);
            if (rows > 0)
            {
                return entry;
            }
            return null;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            await InitializeAsync();
            var entry = await db.Table<JournalEntry>().Where(e => e.Id == id).FirstOrDefaultAsync();
            if (entry != null)
            {
                int rows = await db.DeleteAsync(entry);
                return rows > 0;
            }
            return false;
        }
        public async Task<List<JournalEntry>> GetEntriesAsync(string? search = null, CancellationToken ct = default)
        {
            await InitializeAsync();
            var query = db.Table<JournalEntry>().OrderByDescending(e => e.Created);
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Title.Contains(search) || e.Note.Contains(search));
            }
            return await query.ToListAsync();
        }
        public async Task<bool> UpdateAsync(JournalEntry entry, CancellationToken ct = default)
        {
            await InitializeAsync();
            int rows = await db.UpdateAsync(entry);
            return rows > 0;
        }
    }
}