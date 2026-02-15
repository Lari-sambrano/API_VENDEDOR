using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbModelo
{
    public int IdModelo { get; set; }

    public string NomeModelo { get; set; } = null!;

    public int IdGaragem { get; set; }

    public int IdMarca { get; set; }

    public virtual TbGaragem IdGaragemNavigation { get; set; } = null!;

    public virtual TbMarca IdMarcaNavigation { get; set; } = null!;

    public virtual ICollection<TbVeiculo> TbVeiculos { get; set; } = new List<TbVeiculo>();
}
