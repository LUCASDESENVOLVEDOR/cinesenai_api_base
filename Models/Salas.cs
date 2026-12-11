using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_CINESENAI.Models;

public partial class Salas
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = null!;

    public byte Fileiras { get; set; }

    public byte AssentosPorFileira { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public short TotalAssentos { get; set; }

    public virtual ICollection<Assentos> Assentos { get; set; } = new List<Assentos>();

    public virtual ICollection<Sessoes> Sessoes { get; set; } = new List<Sessoes>();
}
