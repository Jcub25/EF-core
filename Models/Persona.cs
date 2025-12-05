using System;
using System.Collections.Generic;

namespace EF_core.Models;

public partial class Persona
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Edad { get; set; }
}
