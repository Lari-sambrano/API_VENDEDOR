using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_VENDEDOR.Comum
{
    public class TokenService
    {

        //usuário se loga, passo esse método, monta tudo e retorna o Token para ser enviado para parte web
        //STATIC SIGNIFICA QUE → não precisa criar objeto para usar
        public static string GerarToken(TbVendedor usuario, IConfiguration config)
            {
            //CRIA UMA LISTA DE CLAIMS → o que quer guardar de informação do usuário
            var claims = new[]
                {
                // informação do usuário
                new Claim("nome", usuario.NomeVendedor),
                new Claim("id", usuario.IdVendedor.ToString()),
                new Claim("id_garagem", usuario.IdGaragem.ToString())
        };

            //chave secreta para gerar o Token → tem que ser a mesma da parte web
            var key = new
                SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
                //Define como o token será assinado.
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //Agora monta o JWT.
            var token = new JwtSecurityToken(
                    //Quem criou o token.
                    issuer: config["Jwt:Issuer"],
                    //Quem pode usar o token.
                    audience: config["Jwt:Audience"],
                    //Informações do usuário dentro do token.
                    claims: claims,
                    //duração do Token (1 hora)
                    expires: DateTime.UtcNow.AddHours(1),
                    //Assina o token com a chave secreta.
                    signingCredentials: creds
                );
            //retorna a escrita do Token para parte web
            //Transforma o objeto token em texto.
            return new JwtSecurityTokenHandler().WriteToken(token);
            }
        }    
}
