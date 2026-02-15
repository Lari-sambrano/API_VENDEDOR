namespace API_VENDEDOR.VO
{
    public class VeiculoVO
    {
        public int IdVeiculo { get; set; }
        public int IdGaragem { get; set; }
        public int IdModelo { get; set; }
        public int IdCor{ get; set; }
        public int IdMarca { get; set; }
        //=====================================================
        public short DirecaoVeiculo { get; set; }
        public short SituacaoVeiculo { get; set; }
        public decimal ValorC { get; set; }
        public decimal ValorV { get; set; }
        public short CambioVeiculo { get; set; }
        public short CombustivelVeiculo { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Cor { get; set; } = string.Empty;
        public string Km { get; set; } = string.Empty;
        public string Ano { get; set; } = string.Empty;
        public string ValorPago { get; set; } = string.Empty;
        public string Combustivel { get; set; } = string.Empty;
        public string Cambio { get; set; } = string.Empty;
        public string Direcao { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Motor { get; set; } = string.Empty;
        public string Obs { get; set; } = string.Empty;
        public string Situacao { get; set; } = string.Empty;
        public string ValorCompra { get; set; } = string.Empty;

    }
}
