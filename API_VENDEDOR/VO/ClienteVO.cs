namespace API_VENDEDOR.VO
{
    // transferencia da API com a WEB
    public class ClienteVO
    {
        public int IdCliente { get; set; }

        public string NomeCliente { get; set; } = string.Empty;

        public string EmailCliente { get; set; } = string.Empty;

        public string TelefoneCliente { get; set; } = string.Empty;

        public string CpfCliente { get; set; } = string.Empty;

        public string? ObsCliente { get; set; }

        public int IdVendedor { get; set; }

        public string EnderecoCliente { get; set; } = string.Empty;
    }
}
