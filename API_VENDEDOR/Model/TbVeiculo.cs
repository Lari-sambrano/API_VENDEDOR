using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbVeiculo
{
    public int IdVeiculo { get; set; }

    public string? PlacaVeiculo { get; set; }

    /// <summary>
    /// 0-1.0 1-2 2-1.4
    /// </summary>
    public string MotorVeiculo { get; set; } = null!;

    /// <summary>
    /// 0 - Manual
    /// 1 - Hidráulica
    /// 2 - Elétrica
    /// </summary>
    public short DirecaoVeiculo { get; set; }

    /// <summary>
    /// 0-manual 1-automático
    /// </summary>
    public short CambioVeiculo { get; set; }

    /// <summary>
    /// 0- gasolina 1-flex 2 diesel
    /// </summary>
    public short CombustivelVeiculo { get; set; }

    public string KmVeiculo { get; set; } = null!;

    public string AnomodeloVeiculo { get; set; } = null!;

    public decimal ValorcompraVeiculo { get; set; }

    public decimal ValorvendaVeiculo { get; set; }

    public short SituacaoVeiculo { get; set; }

    public string? ObsVeiculo { get; set; }

    public int IdModelo { get; set; }

    public int IdCor { get; set; }

    public int IdGaragem { get; set; }

    public virtual TbCor IdCorNavigation { get; set; } = null!;

    public virtual TbGaragem IdGaragemNavigation { get; set; } = null!;

    public virtual TbModelo IdModeloNavigation { get; set; } = null!;

    public virtual ICollection<TbVenda> TbVenda { get; set; } = new List<TbVenda>();
}
