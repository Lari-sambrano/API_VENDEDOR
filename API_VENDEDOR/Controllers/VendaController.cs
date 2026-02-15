using API_VENDEDOR.Comum;
using API_VENDEDOR.DAO;
using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_VENDEDOR.Controllers
{
    //rota do caminho 
    [AllowAnonymous]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VendaController : ControllerBase
    {
        //protege os endpoints caso algum não esteja válido
        [Authorize]
        [HttpPost("ConsultarMarcas")]
        public async Task<IActionResult> ConsultarMarcas([FromBody] VendedorVO vo)
        {
            //se não estiver sendo enviada...
            if (vo.IdGaragem == 0)
                return BadRequest(Util.SendApi(0));

            //list<MarcaVO>-- significa verboso, ou seja, explicita o tipo que vai ser retornado
            //var ele fica livre para receber o que vier do métodos chamado.
            var lst = await new VendaDAO().ConsultarMarcas(vo);

            return Ok(lst);
        }

        [HttpPost("FiltrarModelos")]
        public async Task<IActionResult> FiltrarModelos([FromBody] MarcaVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdMarca == 0)
                return BadRequest(Util.SendApi(0));

            List<ModeloVO> lst = await new VendaDAO().FiltrarModelo(vo);

            return Ok(lst);

            //para quando não tem retorno
            //return lst.Count == 0 ? NoContent() : Ok(lst);

        }

        [HttpPost("FiltrarVeiculos")]
        public async Task<IActionResult> FiltrarVeiculos([FromBody] ModeloVO vo)
        {

            if (vo.IdGaragem == 0 || vo.IdModelo == 0)
                return BadRequest(Util.SendApi(0));

            var lst = await new VendaDAO().FiltrarVeiculos(vo);

            return Ok(lst);

        }

        [HttpPost("DetalharVeiculo")]
        public async Task<IActionResult> DetalharVeiculo([FromBody] VeiculoVO vo)
        {
            if (vo.IdGaragem == 0 || vo.IdVeiculo == 0)
                return BadRequest(Util.SendApi(0));

            VeiculoVO voRetorno = await new VendaDAO().DetalharVeiculo(vo);

            return Ok(voRetorno);

        }

        [HttpPost("FinalizarVenda")]
        //NÃO PRECISA CRIAR UM ENDOINT PARA CONSUTAR CLIENTE POIS JÁ TEM EM VENDEORCONTROLLER
        public async Task<IActionResult> FinalizarVenda([FromBody] VendaVO vendaVO)
        {

            if (vendaVO.idGaragem == 0 || vendaVO.IdVeiculo == 0
                || vendaVO.IdCliente == 0 || vendaVO.PgtoVenda == 0 || vendaVO.ValorVenda <= 0)
                return BadRequest(Util.SendApi(0));

            TbVenda objVenda = new TbVenda
            {
                //preencha com as informações que vem da vendaVO
                DataVenda = vendaVO.DataVenda,
                IdVeiculo = vendaVO.IdVeiculo,
                IdVendedor = vendaVO.IdVendedor,
                IdCliente = vendaVO.IdCliente,
                ObsVenda = vendaVO.ObsVenda,
                PgtoVenda = vendaVO.PgtoVenda,
                ValorVenda = vendaVO.ValorVenda

            };
            VendaDAO objdao = new VendaDAO();

            int ret = await objdao.FinalizarVenda(objVenda);

            return ret == 1 ? Ok(Util.SendApi(ret)) : BadRequest(Util.SendApi(ret));
        }

        [HttpPost("FiltrarMinhasVendas")]
        public async Task<IActionResult> FiltrarMinhasVendas([FromBody] FiltroVendedorVO vo)
        {

            if (vo.IdVendedor == 0)
                return BadRequest(Util.SendApi(0));

            return Ok(await new VendaDAO().FiltrarMinhasVendas(vo));
        }
    }
}