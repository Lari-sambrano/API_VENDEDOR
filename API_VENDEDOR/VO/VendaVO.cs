namespace API_VENDEDOR.VO
{
    public class VendaVO
    {
        public int IdVenda { get; set; }
        public int idGaragem { get; set; }
        public int IdVeiculo { get; set; }
        public int IdCliente { get; set; }

        public int IdVendedor { get; set; }

        public string Cliente { get; set; } = string.Empty;
        public string DadosVeiculoVenda { get; set; } = string.Empty;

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
    }
}
