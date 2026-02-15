using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbCor
{
    public int IdCor { get; set; }

    public string NomeCor { get; set; } = null!;

    public int IdGaragem { get; set; }

    public virtual TbGaragem IdGaragemNavigation { get; set; } = null!;

    public virtual ICollection<TbVeiculo> TbVeiculos { get; set; } = new List<TbVeiculo>();
}
