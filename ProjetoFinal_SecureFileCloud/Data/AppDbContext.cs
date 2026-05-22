using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Arquivo> Arquivos { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=caixa_arquivos.db");
    }
}