using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbVenda
{
    public int IdVenda { get; set; }

    public DateOnly DataVenda { get; set; }

    public decimal ValorVenda { get; set; }

    /// <summary>
    /// 1- PIX
    /// 2-  Cartão  Crédito
    /// 3- Cartão Débito
    /// 4- Boleto
    /// 5- Cheque
    /// 6- Financiamento
    /// </summary>
    public short PgtoVenda { get; set; }

    public string? ObsVenda { get; set; }

    public int IdCliente { get; set; }

    public int IdVendedor { get; set; }

    public int IdVeiculo { get; set; }

    public virtual TbCliente IdClienteNavigation { get; set; } = null!;

    public virtual TbVeiculo IdVeiculoNavigation { get; set; } = null!;

    public virtual TbVendedor IdVendedorNavigation { get; set; } = null!;
}
