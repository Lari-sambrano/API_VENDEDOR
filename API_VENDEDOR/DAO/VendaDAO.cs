using API_VENDEDOR.Comum;
using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.EntityFrameworkCore;

namespace API_VENDEDOR.DAO
{
    public class VendaDAO

    {

        private readonly DbGaragemCarsContext db;

        public VendaDAO()
        {

            db = new DbGaragemCarsContext();
        }

        #region DADOS VEÍCULO
        public async Task<List<MarcaVO>> ConsultarMarcas(VendedorVO vo)
        {
            List<TbMarca> lstConsulta = await db.TbMarcas
                                                .AsNoTracking()
                                                .Where(m => m.IdGaragem == vo.IdGaragem).ToListAsync();

            List<MarcaVO> lstRetorno = new List<MarcaVO>();

            foreach (var item in lstConsulta)
            {
                lstRetorno.Add(new MarcaVO
                {
                    IdGaragem = item.IdGaragem,
                    IdMarca = item.IdMarca,
                    NomeMarca = item.NomeMarca

                });
            }

            return lstRetorno;
        }

        public async Task<List<ModeloVO>> FiltrarModelo(MarcaVO vo)
        {
            //busca os modelos da garamge e a marca
            List<TbModelo> lstModelos = await db.TbModelos
                                                .AsNoTracking()
                                                //filtra pela ID da garagem e da marca, porque o modelo está com a chave estrangeira em modelo e não pela garagem
                                                .Where(m => m.IdGaragem == vo.IdGaragem && m.IdMarca == vo.IdMarca).ToListAsync();

            List<ModeloVO> lstRetorno = new List<ModeloVO>();

            foreach (var item in lstModelos)
            {
                lstRetorno.Add(new ModeloVO
                {
                    IdModelo = item.IdModelo,
                    NomeModelo = item.NomeModelo,
                    IdGaragem = item.IdGaragem

                });
            }

            return lstRetorno;
        }

        public async Task<List<VeiculoVO>> FiltrarVeiculos(ModeloVO vo)
        {

            List<TbVeiculo> lstConsulta = await db.TbVeiculos
                                          .AsNoTracking()
                                          .Include(c => c.IdCorNavigation)
                                          .Include(m => m.IdModeloNavigation)
                                          // ThenInclude faz o innerjoin com o de cima
                                          .ThenInclude(ma => ma.IdMarcaNavigation)
                                          .Where(v => v.IdModelo == vo.IdModelo && v.IdGaragem == vo.IdGaragem && v.SituacaoVeiculo == 1).ToListAsync();

            List<VeiculoVO> lstRetorno = new List<VeiculoVO>();

            foreach (var item in lstConsulta)
            {

                lstRetorno.Add(new VeiculoVO
                {
                    Ano = item.AnomodeloVeiculo,
                    Cor = item.IdCorNavigation.NomeCor,
                    IdVeiculo = item.IdVeiculo,
                    Km = item.KmVeiculo,
                    Marca = item.IdModeloNavigation.IdMarcaNavigation.NomeMarca,
                    Modelo = item.IdModeloNavigation.NomeModelo,
                    //Já transforma em real
                    ValorPago = item.ValorvendaVeiculo.ToString("C2"),
                    IdGaragem = item.IdGaragem



                    //Já transforma em real


                });

            }
            return lstRetorno;
        }

        public async Task<VeiculoVO> DetalharVeiculo(VeiculoVO vo)
        {

            TbVeiculo objConsulta = await db.TbVeiculos
                                           .AsNoTracking()
                                           .Include(c => c.IdCorNavigation)
                                           .Include(m => m.IdModeloNavigation)
                                           // ThenInclude faz o innerjoin com o de cima
                                           .ThenInclude(ma => ma.IdMarcaNavigation)
                                           .Where(v => v.IdVeiculo == vo.IdVeiculo && v.IdGaragem == vo.IdGaragem && v.SituacaoVeiculo == 1).FirstOrDefaultAsync();
            //   && v.SituacaoVeiculo == 1) -- serve para mostrar so o que está disponível

            VeiculoVO voRetorno = new VeiculoVO
            {
                Ano = objConsulta.AnomodeloVeiculo,
                Placa = objConsulta.PlacaVeiculo,
                Motor = objConsulta.MotorVeiculo,
                Cor = objConsulta.IdCorNavigation.NomeCor,
                IdVeiculo = objConsulta.IdVeiculo,
                Km = objConsulta.KmVeiculo,
                Marca = objConsulta.IdModeloNavigation.IdMarcaNavigation.NomeMarca,
                Modelo = objConsulta.IdModeloNavigation.NomeModelo,
                //Já transforma em real
                ValorPago = objConsulta.ValorvendaVeiculo.ToString("C2"),
                IdGaragem = objConsulta.IdGaragem,
                Cambio = Util.TipoCambio(objConsulta.CambioVeiculo),
                Combustivel = Util.TipoCombustivel(objConsulta.CombustivelVeiculo),
                Direcao = Util.TipoDirecao(objConsulta.DirecaoVeiculo),
                Obs = objConsulta.ObsVeiculo,
                Situacao = Util.TipoSituacaoVeiculo(objConsulta.SituacaoVeiculo)
            };


            return voRetorno;
        }

        //FAZER UM IINSERT NA TB_VENDA E UM UPDATA NA TB_VEICULO PARA ALTERAR  A SITUAÇÃO VEÍCULO
        public async Task<int> FinalizarVenda(TbVenda venda)
        {
            int ret = 0;
            //using -> usando o recurso que vc estiver colocando no parenteses
            using (var transacao = db.Database.BeginTransaction())
            {
                try
                {
                    //insere a venda
                    await db.AddAsync(venda);
                    await db.SaveChangesAsync();

                    //Atualziar a situação do veículo
                    TbVeiculo objVeiculo = await db.TbVeiculos
                                           .FirstOrDefaultAsync(v => v.IdVeiculo == venda.IdVeiculo);

                    objVeiculo.SituacaoVeiculo = 2;

                    await db.SaveChangesAsync();

                    //confirma a transação
                    await transacao.CommitAsync();
                    //flag de sucesso
                    ret = 1;

                }
                catch
                {
                    await transacao.RollbackAsync();
                    //flag de erro
                    ret = -1;
                }

            }

            return ret;
        }

        public async Task<List<VendaVO>> FiltrarMinhasVendas(FiltroVendedorVO vo)
        {
            List<VendaVO> lstVendasRetorno = new List<VendaVO>();

            List<TbVenda> lstConsulta = await db.TbVendas
                                        .AsNoTracking()
                                        .Include(vo => vo.IdVeiculoNavigation)
                                        //insert da cor com o veiculo
                                        .ThenInclude(c => c.IdCorNavigation)
                                        .Include(c => c.IdClienteNavigation)
                                        .Include(vo => vo.IdVeiculoNavigation)
                                        //inner join do modelo com o veiculo
                                        .ThenInclude(m => m.IdModeloNavigation)
                                        //inner join da marca com o modelo
                                        .ThenInclude(m => m.IdMarcaNavigation)
                                        .Where(v => v.IdVendedor == vo.IdVendedor
                                                && v.DataVenda >= vo.DataInicial
                                                && v.DataVenda <= vo.DataFinal).ToListAsync();

            foreach (var item in lstConsulta)
            {
                lstVendasRetorno.Add(new VendaVO

                {
                    Cliente = item.IdClienteNavigation.NomeCliente,
                    DadosVeiculoVenda = item.IdVeiculoNavigation.IdModeloNavigation.IdMarcaNavigation.NomeMarca
                                        + " / " + item.IdVeiculoNavigation.IdModeloNavigation.NomeModelo
                                        + " / " + item.IdVeiculoNavigation.IdCorNavigation.NomeCor,
                    DataVenda = item.DataVenda,
                    ValorVenda = item.ValorVenda

                });
            }
            return lstVendasRetorno;
        }
        #endregion
    }
}
