using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

/// <summary>
/// Ajustes só para o SQLite local (modo sem SQL Server).
/// Fica separado do arquivo gerado pelo Scaffold para não ser apagado com --force.
/// </summary>
public partial class CineSenaiContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        if (Database.IsSqlite())
        {
            // No SQL Server o total_assentos é calculado pelo banco; no SQLite criamos a mesma conta
            modelBuilder.Entity<Salas>()
                .Property(e => e.TotalAssentos)
                .HasComputedColumnSql("fileiras * assentos_por_fileira", stored: true);
        }
    }
}
