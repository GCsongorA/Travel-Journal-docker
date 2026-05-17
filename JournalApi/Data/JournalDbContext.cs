using JournalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JournalApi.Data;

public class JournalDbContext(DbContextOptions<JournalDbContext> options) : DbContext(options)
{
    public DbSet<JournalEntry> Entries => Set<JournalEntry>();
}