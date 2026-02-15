namespace API_VENDEDOR.VO
{
    public class VendedorVO
    {
        public DateOnly DataInicial { get; set; }
        public DateOnly DataFinal{ get; set; }

        public int IdVendedor { get; set; }       

        public string NomeVendedor { get; set; } = string.Empty;

        public string EmailVendedor { get; set; } = string.Empty;

        public string EnderecoVendedor { get; set; } = string.Empty;

        public string TelVendedor { get; set; } = string.Empty;

        /// <summary>
        /// 0 - Inativo
        /// 1 - Ativo
        /// </summary>
        public bool StatusVendedor { get; set; }

        /// <summary>
        /// 0 - Inativo
        /// 1 - Ativo                                                                                                                                                                           
        /// </summary>
        public string SenhaVendedor { get; set; } = string.Empty;

        public int IdGaragem { get; set; }
    }
}



                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            

    