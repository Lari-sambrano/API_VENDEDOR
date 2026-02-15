using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbCliente
{
    public int IdCliente { get; set; }

    public string NomeCliente { get; set; } = null!;

    public string EmailCliente { get; set; } = null!;

    public string TelefoneCliente { get; set; } = null!;

    public string CpfCliente { get; set; } = null!;

    public string? ObsCliente { get; set; }

    public int IdVendedor { get; set; }

    public string EnderecoCliente { get; set; } = null!;

    public virtual TbVendedor IdVendedorNavigation { get; set; } = null!;

    public virtual ICollection<TbVenda> TbVenda { get; set; } = new List<TbVenda>();
}
