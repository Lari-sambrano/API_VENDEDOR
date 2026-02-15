using Microsoft.AspNetCore.Mvc;
using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.AspNetCore.Authorization;
using API_VENDEDOR.Comum;
using API_VENDEDOR.DAO;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
namespace API_VENDEDOR.Controllers
{

    [AllowAnonymous]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class VeiculoController : ControllerBase
    {

        #region API Veículo Desktop
        [HttpPost("CadastrarVeiculo")]
        public async Task<IActionResult> CadastrarVeiculo([FromBody] VeiculoVO vo)
        {
            if (string.IsNullOrWhiteSpace(vo.Modelo) || string.IsNullOrWhiteSpace(vo.Cor)
               || string.IsNullOrWhiteSpace(vo.Km) || string.IsNullOrWhiteSpace(vo.Ano)
               || string.IsNullOrWhiteSpace(vo.ValorCompra) || string.IsNullOrWhiteSpace(vo.ValorPago)
                || string.IsNullOrWhiteSpace(vo.Placa) || string.IsNullOrWhiteSpace(vo.Direcao)
                || string.IsNullOrWhiteSpace(vo.Combustivel) || string.IsNullOrWhiteSpace(vo.Motor)
                || string.IsNullOrWhiteSpace(vo.Cambio) || vo.IdGaragem == 0)
            {
                return BadRequest(Util.SendApi(0));
            }

            TbVeiculo objVeiculo = new TbVeiculo();

            objVeiculo.IdGaragem = Convert.ToInt32(vo.IdGaragem);

            objVeiculo.IdModelo = Convert.ToInt32(vo.Modelo);
            objVeiculo.IdCor = Convert.ToInt32(vo.Cor);
            objVeiculo.KmVeiculo = vo.Km;
            objVeiculo.AnomodeloVeiculo = vo.Ano;
            objVeiculo.ValorcompraVeiculo = Convert.ToDecimal(vo.ValorCompra);
            objVeiculo.ValorvendaVeiculo = Convert.ToDecimal(vo.ValorPago);
            objVeiculo.PlacaVeiculo = vo.Placa;
            objVeiculo.MotorVeiculo = vo.Modelo;
            objVeiculo.DirecaoVeiculo = Convert.ToInt16(vo.Direcao);
            objVeiculo.CombustivelVeiculo = Convert.ToInt16(vo.Combustivel);
            objVeiculo.CambioVeiculo = Convert.ToInt16(vo.Cambio);
            objVeiculo.SituacaoVeiculo = Convert.ToInt16(vo.Situacao);
            objVeiculo.ObsVeiculo = vo.Obs;

            VeiculoDAO objDAO = new VeiculoDAO();

            int ret = await objDAO.CadastrarVeiculo(objVeiculo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));

        }

        [HttpPatch("AlterarVeiculo")]
        public async Task<IActionResult> AlterarVeiculo([FromBody] VeiculoVO vo)
        {
            //tudo que vier de uma combo/situação (0,1,2) para verificar se está preenchido, verificar se é igual -1
            if (vo.IdVeiculo == 0 || vo.IdCor == 0 || vo.IdModelo == 0 || vo.IdGaragem == 0
               || string.IsNullOrWhiteSpace(vo.Km) || string.IsNullOrWhiteSpace(vo.Ano) || vo.ValorC == 0
               || vo.ValorV == 0 || string.IsNullOrWhiteSpace(vo.Placa) || vo.DirecaoVeiculo == -1 || string.IsNullOrWhiteSpace(vo.Motor)
               || vo.CambioVeiculo == -1 || vo.SituacaoVeiculo == -1 || vo.CombustivelVeiculo == -1)
            {
                return BadRequest(Util.SendApi(0));
            }

            VeiculoDAO objDAO = new VeiculoDAO();

            int ret = await objDAO.AlterarVeiculo(vo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));

        }

        [HttpPost("ExcluirVeiculo")]
        public async Task<IActionResult> ExcluirVeiculo([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdVeiculo == 0)
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objExcluir = new VeiculoDAO();
            //chama a função de excluir
            int ret = await objExcluir.ExcluirVeiculo(vo.IdVeiculo);
            //Retorno o resultado da função ExcluirVeiculo
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));

        }

        [HttpPost("ConsultarVeiculo")]
        public async Task<IActionResult> ConsultarVeiculo([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0)
                //badrequest é que algo deu erro na operação                
                return BadRequest(Util.SendApi(0));

            //espera a execução do consultar cleinte que resulta em uma lista de retorno, que está na DAO
            return Ok(await new VeiculoDAO().ConsultarVeiculo(vo));
        }
        #endregion

        #region API Marca Desktop
        [HttpPost("CadastrarMarca")]
        public async Task<IActionResult> CadastrarMarca([FromBody] VeiculoVO vo)
        {
            if (string.IsNullOrWhiteSpace(vo.Marca) || vo.IdGaragem == 0)
            {
                return BadRequest(Util.SendApi(0));
            }
            //instancia para chamar o método
            VeiculoDAO objDAO = new VeiculoDAO();
            //instancia para realizar a ação na tabela
            TbMarca objMarca = new TbMarca();

            objMarca.IdGaragem = vo.IdGaragem;
            objMarca.NomeMarca = vo.Marca;

            int ret = await objDAO.CadastrarMarca(objMarca);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPatch("AlterarMarca")]
        public async Task<IActionResult> AlterarMarca([FromBody] VeiculoVO vo)
        {
            //tudo que vier de uma combo/situação (0,1,2) para verificar se está preenchido, verificar se é igual -1
            if (vo.IdGaragem == 0 || vo.IdMarca == 0 || string.IsNullOrWhiteSpace(vo.Marca))
            {
                return BadRequest(Util.SendApi(0));
            }
            VeiculoDAO objDAO = new VeiculoDAO();
            int ret = await objDAO.AlterarMarca(vo);
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPost("ExcluirMarca")]
        public async Task<IActionResult> ExcluirMarca([FromBody] MarcaVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdMarca == 0)
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objExcluir = new VeiculoDAO();
            //chama a função de excluir
            int ret = await objExcluir.ExcluirMarca(vo.IdMarca);
            //Retorno o resultado da função ExcluirVeiculo
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }
        [AllowAnonymous]
        [HttpPost("ConsultarMarcasDesktop")]
        public async Task<IActionResult> ConsultarMarcasDesktop([FromBody] MarcaVO vo)
        {
            if (vo.IdGaragem == 0)
                return BadRequest(Util.SendApi(0));

            return Ok(await new VeiculoDAO().ConsultarMarcasDesktop(vo.IdGaragem));
        }
        #endregion

        #region API Cor Desktop
        [HttpPost("CadastrarCor")]
        public async Task<IActionResult> CadastrarCor([FromBody] VeiculoVO vo)
        {
            if (string.IsNullOrWhiteSpace(vo.Cor) || vo.IdGaragem == 0)
            {
                return BadRequest(Util.SendApi(0));
            }
            //instancia para chamar o método
            VeiculoDAO objDAO = new VeiculoDAO();
            //instancia para realizar a ação na tabela
            TbCor objCor = new TbCor();

            objCor.IdGaragem = vo.IdGaragem;
            objCor.NomeCor = vo.Cor;

            int ret = await objDAO.CadastrarCor(objCor);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPatch("AlterarCor")]
        public async Task<IActionResult> AlterarCor([FromBody] VeiculoVO vo)
        {
            //tudo que vier de uma combo/situação (0,1,2) para verificar se está preenchido, verificar se é igual -1
            if (vo.IdGaragem == 0 || vo.IdCor == 0 || string.IsNullOrWhiteSpace(vo.Cor))
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objDAO = new VeiculoDAO();

            int ret = await objDAO.AlterarCor(vo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPost("ExcluirCor")]
        public async Task<IActionResult> ExcluirCor([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdCor == 0)
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objExcluir = new VeiculoDAO();
            //chama a função de excluir
            int ret = await objExcluir.ExcluirCor(vo.IdCor);
            //Retorno o resultado da função ExcluirVeiculo
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPost("ConsultarCor")]
        public async Task<IActionResult> ConsultarCor([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0)
            {
                return BadRequest(Util.SendApi(0));
            }
            return Ok(await new VeiculoDAO().ConsultarCor(vo));
            #endregion
        }

        #region API Modelo Desktop
        [HttpPost("CadastrarModelo")]
        public async Task<IActionResult> CadastrarModelo([FromBody] ModeloVO vo)
        {
            if (string.IsNullOrWhiteSpace(vo.NomeModelo) || vo.IdGaragem == 0  || vo.IdMarca == 0)
            {
                return BadRequest(Util.SendApi(0));
            }
            //instancia para chamar o método
            VeiculoDAO objDAO = new VeiculoDAO();
            //instancia para realizar a ação na tabela
            TbModelo objModelo = new TbModelo();

            objModelo.IdGaragem = vo.IdGaragem;
            objModelo.IdMarca = vo.IdMarca;
            objModelo.NomeModelo = vo.NomeModelo.ToUpper();
            int ret = await objDAO.CadastrarModelo(objModelo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPatch("AlterarModelo")]
        public async Task<IActionResult> AlterarModelo([FromBody] VeiculoVO vo)
        {
            //tudo que vier de uma combo/situação (0,1,2) para verificar se está preenchido, verificar se é igual -1
            if (vo.IdGaragem == 0 || vo.IdModelo == 0 || string.IsNullOrWhiteSpace(vo.Modelo))
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objDAO = new VeiculoDAO();

            int ret = await objDAO.AlterarModelo(vo);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPost("ExcluirModelo")]
        public async Task<IActionResult> ExcluirModelo([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdModelo == 0)
                return BadRequest(Util.SendApi(0));

            VeiculoDAO objExcluir = new VeiculoDAO();
            //chama a função de excluir
            int ret = await objExcluir.ExcluirModelo(vo.IdModelo);
            //Retorno o resultado da função ExcluirVeiculo
            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [AllowAnonymous]
        [HttpPost("ConsultarModeloDesktop")]
        public async Task<IActionResult> ConsultarModeloDesktop([FromBody] ModeloVO vo)
        {
            if (vo.IdGaragem == 0)
                return BadRequest(Util.SendApi(0));

            return Ok(await new VeiculoDAO().ConsultarModeloDesktop(vo.IdGaragem));
        }
        #endregion
    }
}