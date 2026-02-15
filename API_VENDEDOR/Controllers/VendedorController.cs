using API_VENDEDOR.Comum;
using API_VENDEDOR.DAO;
using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_VENDEDOR.Controllers
{
    [Authorize]
    [AllowAnonymous]
    //representa os recursos de API para poder ter atributo de API
    [ApiController]
    //caminho da rota padrão, meio de chegar ao endpoint
    [Route("api/v1/[controller]")]
    public class VendedorController : ControllerBase

    {
        private readonly IConfiguration _config;

        public VendedorController(IConfiguration config)
        {
            _config = config;
        }

        #region GERENCIAR CLIENTES
        //atributo pode ser qualquer nome
        //nome do endpoint
        [HttpPost("CadastrarCliente")]
        //frombody -> converte json em obj tipo CLeinteVO e popula a vo
        public async Task<IActionResult> CadastrarCliente([FromBody] ClienteVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(vo.NomeCliente)
                || string.IsNullOrWhiteSpace(vo.TelefoneCliente)
                || string.IsNullOrWhiteSpace(vo.CpfCliente)
                || string.IsNullOrWhiteSpace(vo.EnderecoCliente)
                || string.IsNullOrWhiteSpace(vo.EmailCliente))

            {
                //badrequest é que algo deu erro na operação - 401            
                return BadRequest(Util.SendApi(0));
            }

            //Criar o obj que gravará no BD
            TbCliente objCliente = new TbCliente();

            objCliente.CpfCliente = vo.CpfCliente;
            objCliente.EmailCliente = vo.EmailCliente;
            objCliente.EnderecoCliente = vo.EnderecoCliente;
            objCliente.IdVendedor = vo.IdVendedor;
            objCliente.NomeCliente = vo.NomeCliente;
            objCliente.ObsCliente = vo.ObsCliente;
            objCliente.TelefoneCliente = Util.TirarMascara(vo.TelefoneCliente);

            //chama a DAO
            VendedorDAO objdao = new VendedorDAO();
            //criou uma variável para receber o retorno da função cadastrar cliente, que é um inteiro, que se for 1 é pq deu certo, se for -1 é pq deu errado
            int ret = await objdao.CadastrarCliente(objCliente);

            if (ret == 1)
            {
                return Ok(Util.SendApi(1));
            }
            else
            {
                return BadRequest(Util.SendApi(-1));
            }
        }

        [HttpPatch("AlterarCliente")]
        public async Task<IActionResult> AlterarCliente([FromBody] ClienteVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(vo.NomeCliente)
                || string.IsNullOrWhiteSpace(vo.TelefoneCliente)
                || string.IsNullOrWhiteSpace(vo.CpfCliente)
                || string.IsNullOrWhiteSpace(vo.EnderecoCliente)
                || string.IsNullOrWhiteSpace(vo.EmailCliente) || vo.IdCliente == 0)
            //id CLiente for igual a zero pq ele não pode ser zero, que se for zero é pq está errado.

            {
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));
            }

            //chama a DAO
            VendedorDAO objdao = new VendedorDAO();
            vo.TelefoneCliente = Util.TirarMascara(vo.TelefoneCliente);

            int ret = await objdao.AlterarCliente(vo);

            if (ret == 1)
            {
                return Ok(Util.SendApi(1));
            }
            else
            {
                return BadRequest(Util.SendApi(-1));
            }
        }

        [HttpPost("ConsultarClientes")]
        public async Task<IActionResult> ConsultarClientes([FromBody] VendedorVO vo)
        {
            //verifica se existe o idVendedor
            if (vo.IdVendedor == 0)
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));

            //espera a execução do consultar cleinte que resulta em uma lista de retorno, que está na DAO
            return Ok(await new VendedorDAO().ConsultarCliente(vo));
        }

        [HttpPost("VerificarCPFExistenteClienteVendedor")]
        public async Task<IActionResult> VerificarCPFExistenteClienteVendedor([FromBody] ClienteVO vo)
        {
            if (vo.IdVendedor == 0)
                return BadRequest(Util.SendApi(0));

            return Ok(await new VendedorDAO().VerificarCPFExistenteClienteVendedor(vo));


        }
        #endregion

        #region GERENCIAR VENDEDOR ALTERAR SEUS DADOS
        //alterar os dados do próprio vendedor
        [HttpPatch("GravarMeusDados")]
        public async Task<IActionResult> GravarMeusDados([FromBody] VendedorVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(vo.NomeVendedor)
                || string.IsNullOrWhiteSpace(vo.TelVendedor)
                || string.IsNullOrWhiteSpace(vo.EmailVendedor)
                || string.IsNullOrWhiteSpace(vo.EnderecoVendedor))

                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));

            vo.TelVendedor = Util.TirarMascara(vo.TelVendedor);

            int ret = await new VendedorDAO().GravarMeusDados(vo);

            //se ret for igual a 1 então retorno 1, caso contário retorna -1
            return ret == 1 ? Ok(Util.SendApi(1)) : BadRequest(Util.SendApi(-1));
        }

        // AllowAnonymous - não precisa de authenticação 
        [AllowAnonymous]
        [HttpPost("Logar")]
        public async Task<IActionResult> Logar([FromBody] VendedorVO voVindoTelaLogin)
        {

            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(voVindoTelaLogin.EmailVendedor)
                || string.IsNullOrWhiteSpace(voVindoTelaLogin.SenhaVendedor))
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));

            //verifica se encontra o vendedor pelo login (email)
            var vendedorLogado = await new VendedorDAO().Logar(voVindoTelaLogin.EmailVendedor);

            if (vendedorLogado == null)
                return Unauthorized(Util.SendApi(2));
            //(vo.senha_vendedor) vem da web //(vendedorLogado.senhaVendedor) vem da hash que está cripitografada
            //Se não for verdadeiro apresenta mensagem
            if (!Util.VerificarSenha(voVindoTelaLogin.SenhaVendedor, vendedorLogado.SenhaVendedor))
                return Unauthorized(Util.SendApi(2));

            //Entra o JWT
            var token = TokenService.GerarToken(vendedorLogado, _config);
            //se ret for igual a Ok,manda o vendedorLogado.

            //o token vem através da msg para ser transverido para parte web(localstorage)
            return Ok(new ResponseVO { Codigo = 1, Mensagem = token });
        }

        //alterar os dados do próprio vendedor
        [HttpPost("DetalharDadosVendedor")]
        public async Task<IActionResult> DetalharDadosVendedor([FromBody] VendedorVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (vo.IdVendedor == 0)
                return BadRequest(Util.SendApi(0));
            //eseprar o retorno do detalharDadosVendedor
            return Ok(await new VendedorDAO().DetalharDadosVendedor(vo));
        }

        [HttpPost("VerificarEmailExistenteVendedor")]
        public async Task<IActionResult> VerificarEmailExistenteVendedor([FromBody] VendedorVO vo)
        {
            if (vo.IdVendedor == 0)
                return BadRequest(Util.SendApi(0));

            return Ok(await new VendedorDAO().VerificarEmailExistenteVendedor(vo));


        }

        [AllowAnonymous]
        [HttpPost("RedefinirSenha")]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaVO vo)
        {
            if (vo == null || string.IsNullOrWhiteSpace(vo.Email) || string.IsNullOrWhiteSpace(vo.NovaSenha) || string.IsNullOrWhiteSpace(vo.RepetirNovaSenha))
                return BadRequest("Preencha corretamente todos os campos para prosseguir");

            if (vo.NovaSenha != vo.RepetirNovaSenha)
                return BadRequest("As senhas não são iguais, verifique.");

            var senhaCriptografada = Util.CriptografarSenha(vo.RepetirNovaSenha);

            var ok = await new VendedorDAO().RedefinirSenha(vo.Email, senhaCriptografada);

            if (ok == 0)
                return NotFound("Usuário não encontrado");

            return Ok("Senha redefinida com sucesso!");
        }
        #endregion

        #region GERENCIAR CADASTRO VENDEDOR
        [AllowAnonymous]
        [HttpPost("CadastrarVendedor")]
        public async Task<IActionResult> CadastrarVendedor([FromBody] VendedorVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(vo.NomeVendedor) || string.IsNullOrWhiteSpace(vo.EmailVendedor)
                || string.IsNullOrWhiteSpace(vo.EnderecoVendedor) || string.IsNullOrWhiteSpace(vo.TelVendedor))
            {
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));
            }

            //Criar o obj que gravará no BD
            TbVendedor objVendedor = new TbVendedor();

            objVendedor.IdGaragem = Convert.ToInt32(vo.IdGaragem);
            objVendedor.NomeVendedor = vo.NomeVendedor;
            objVendedor.EmailVendedor = vo.EmailVendedor;
            objVendedor.EnderecoVendedor = vo.EnderecoVendedor;
            objVendedor.TelefoneVendedor = vo.TelVendedor;
            objVendedor.StatusVendedor = vo.StatusVendedor;
            objVendedor.SenhaVendedor = Util.CriarSenha(vo.EmailVendedor);
            //chama a DAO
            VendedorDAO objDao = new VendedorDAO();

            int ret = await objDao.CadastrarVendedor(objVendedor);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }
        [AllowAnonymous]
        [HttpPatch("AlterarVendedor")]
        public async Task<IActionResult> AlterarVendedor([FromBody] VendedorVO vo)
        {
            //chama a DAO
            //faz a checagem dos campos se estão vazios ou não
            if (string.IsNullOrWhiteSpace(vo.NomeVendedor)
                || string.IsNullOrWhiteSpace(vo.EmailVendedor)
                || string.IsNullOrWhiteSpace(vo.EnderecoVendedor)
                || string.IsNullOrWhiteSpace(vo.TelVendedor)
                || vo.IdGaragem == 0 || vo.IdVendedor == 0)
            //id CLiente for igual a zero pq ele não pode ser zera, que se for zero é pq está errado.
            {
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));
            }

            //chama a DAO
            VendedorDAO objdao = new VendedorDAO();
            vo.TelVendedor = Util.TirarMascara(vo.TelVendedor);

            int ret = await objdao.AlterarVendedor(vo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }
        [AllowAnonymous]
        [HttpPost("ExcluirVendedor")]
        public async Task<IActionResult> ExcluirVendedor([FromBody] VendedorVO vo)
        {

            if (vo.IdGaragem == 0 || vo.IdVendedor == 0)
                return BadRequest(Util.SendApi(0));

            VendedorDAO objExcluir = new VendedorDAO();
            //chama a função de excluir
            int ret = await objExcluir.ExcluirVendedor(vo.IdVendedor);
            //Retorno o resultado da função ExcluirVeiculo
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [AllowAnonymous]
        [HttpPost("ConsultarVendedor")]
        public async Task<IActionResult> ConsultarVendedor([FromBody] VendedorVO vo)
        {
            if (vo.IdGaragem == 0)
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));

            //espera a execução do consultar cleinte que resulta em uma lista de retorno, que está na DAO
            return Ok(await new VendedorDAO().ConsultarVendedor(vo));
        }


        #endregion
    }
}

