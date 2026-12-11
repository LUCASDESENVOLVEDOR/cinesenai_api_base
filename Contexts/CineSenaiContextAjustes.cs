using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

/// <summary>
/// Ajustes no mapeamento que o Scaffold não gerou.
/// Fica em arquivo separado para não ser apagado quando rodar o scaffold de novo (--force).
/// </summary>
public partial class CineSenaiContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // total_assentos é calculado pelo banco (fileiras * assentos_por_fileira):
        // o EF não envia no INSERT/UPDATE e lê o valor de volta depois de salvar.
        modelBuilder.Entity<Salas>()
            .Property(e => e.TotalAssentos)
            .HasComputedColumnSql();
    }
}
