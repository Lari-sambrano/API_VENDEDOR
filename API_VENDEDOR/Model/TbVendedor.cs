using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbVendedor
{
    public int IdVendedor { get; set; }

    public string NomeVendedor { get; set; } = null!;

    public string EmailVendedor { get; set; } = null!;

    public string EnderecoVendedor { get; set; } = null!;

    public string TelefoneVendedor { get; set; } = null!;

    public bool StatusVendedor { get; set; }

    public int IdGaragem { get; set; }

    public string SenhaVendedor { get; set; } = null!;

    public virtual TbGaragem IdGaragemNavigation { get; set; } = null!;

    public virtual ICollection<TbCliente> TbClientes { get; set; } = new List<TbCliente>();

    public virtual ICollection<TbVenda> TbVenda { get; set; } = new List<TbVenda>();
}
