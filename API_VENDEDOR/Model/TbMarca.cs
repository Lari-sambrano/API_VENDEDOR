using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbMarca
{
    public int IdMarca { get; set; }

    public string NomeMarca { get; set; } = null!;

    public int IdGaragem { get; set; }

    public virtual TbGaragem IdGaragemNavigation { get; set; } = null!;

    public virtual ICollection<TbModelo> TbModelos { get; set; } = new List<TbModelo>();
}
