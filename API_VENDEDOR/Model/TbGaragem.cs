using System;
using System.Collections.Generic;

namespace API_VENDEDOR.Model;

public partial class TbGaragem
{
    public int IdGaragem { get; set; }

    public string NomeGaragem { get; set; } = null!;

    public string TelGaragem { get; set; } = null!;

    public string EmailGaragem { get; set; } = null!;

    public string SenhaGaragem { get; set; } = null!;

    public bool StatusGaragem { get; set; }

    public virtual ICollection<TbCor> TbCors { get; set; } = new List<TbCor>();

    public virtual ICollection<TbMarca> TbMarcas { get; set; } = new List<TbMarca>();

    public virtual ICollection<TbModelo> TbModelos { get; set; } = new List<TbModelo>();

    public virtual ICollection<TbVeiculo> TbVeiculos { get; set; } = new List<TbVeiculo>();

    public virtual ICollection<TbVendedor> TbVendedors { get; set; } = new List<TbVendedor>();
}
