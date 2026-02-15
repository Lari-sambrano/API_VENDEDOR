using API_VENDEDOR.VO;
using System.Security.Cryptography;
using System.Text;

namespace API_VENDEDOR.Comum
{
    public static class Util
    {

        public static string TirarMascara(string texto)
        {
            return texto.Replace("(", string.Empty)
                        .Replace(")", string.Empty)
                        .Replace("-", string.Empty)
                        .Replace(" ", string.Empty)
                        .Replace("/", string.Empty);
        }
        public static string NumeroemString(int numero)
        {
            return numero.ToString();
        }
        public static ResponseVO SendApi(int cod)
        {
            ResponseVO vo = new ResponseVO();
            //recebe o código que vai vir por parâmetro
            vo.Codigo = cod;

            switch (cod)
            {
                case 0:
                    vo.Mensagem = "Preencher o(s) campos(s) obrigatório(s)";
                    break;
                case 1:
                    vo.Mensagem = "Ação realizada com sucesso";
                    break;
                case 2:
                    vo.Mensagem = "Usuário não encontrado!";
                    break;
                case -1:
                    vo.Mensagem = "Ocorreu um erro na operação. Tente mais tarde";
                    break;
            }
            return vo;
        }

        //refenciado no detalhar veículo para mostrar o tipo de câmbio
        public static string TipoCambio(short tipo)
        {
            string cambio = string.Empty;

            //tipo foi definido no bd como 0 para manual e 1 para automático, então o switch case é baseado nisso
            switch (tipo)
            {
                case 0:
                    cambio = "Manual";
                    break;
                case 1:
                    cambio = "Automático";
                    break;
            }
            return cambio;

        }
        //refenciado no detalhar veículo para mostrar o tipo de combustível
        public static string TipoCombustivel(short tipo)
        {
            string combustivel = string.Empty;

            //tipo foi definido no bd como 0 para gasolina, 1 para flex e 2 para diesel, então o switch case é baseado nisso
            switch (tipo)
            {
                case 0:
                    combustivel = "Gasolina";
                    break;
                case 1:
                    combustivel = "Flex";
                    break;
                case 2:
                    combustivel = "Diesel";
                    break;

            }
            return combustivel;

        }
        //refenciado no detalhar veículo para mostrar o tipo de direção
        public static string TipoDirecao(short tipo)
        {
            string direcao = string.Empty;

            switch (tipo)

            {
                case 0:
                    direcao = "Manual";
                    break;
                case 1:
                    direcao = "Hidráulica";
                    break;
                case 2:
                    direcao = "Elétrica";
                    break;

            }
            return direcao;

        }
        //refenciado no detalhar veículo para mostrar o tipo de situação do veículo
        public static string TipoSituacaoVeiculo(short tipo)
        {
            string situacao = string.Empty;
            switch (tipo)
            {
                case 0:
                    situacao = "Ativo";
                    break;
                case 1:
                    situacao = "Inativo";
                    break; 
            }
            return situacao;
        }

        #region SENHAS
        public static string CriptografarSenha(string password)
        {
            //sha256 é a hash de segurança
            using (var sha256 = SHA256.Create())
            {
                // Converte a senha para um array de bytes
                var passwordBytes = Encoding.UTF8.GetBytes(password);

                // Gera o hash da senha
                var hash = sha256.ComputeHash(passwordBytes);

                // Retorna o hash como string Base64
                return Convert.ToBase64String(hash);
            }
        }
        public static bool VerificarSenha(string senhaDigitada, string senhaHash)
        {
            // Gera o hash da senha fornecida
            string hashedPassword = CriptografarSenha(senhaDigitada);

            // Compara o hash gerado com o hash armazenado
            return hashedPassword == senhaHash;
        }
        //refenciado no cadastro do vendedor para criar a senha a partir do email
        //a senha é a palavra antes do @ do email, então o método recebe a palavra e faz a quebra usando o split para pegar somente o que está antes do @
        public static string CriarSenha(string palavra)
        {           
            string senha = palavra.Split('@')[0];
            //cripitografa no mesmo método
            return CriptografarSenha(senha);
        }
        #endregion
    }
}