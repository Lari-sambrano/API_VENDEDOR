using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.EntityFrameworkCore;

namespace API_VENDEDOR.DAO
{
    public class VeiculoDAO
    {

        private readonly DbGaragemCarsContext db;

        public VeiculoDAO()
        {
            db = new DbGaragemCarsContext();
        }

        #region Gerenciar Veiculos Desktop
        public async Task<int> CadastrarVeiculo(TbVeiculo veiculo)
        {
            try
            {
                await db.AddAsync(veiculo);
                await db.SaveChangesAsync();
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> AlterarVeiculo(VeiculoVO veiculo)
        {
            TbVeiculo objResgate = await db.TbVeiculos.FirstOrDefaultAsync(v => v.IdVeiculo == veiculo.IdVeiculo
                                                             && v.IdGaragem == veiculo.IdGaragem);
            if (objResgate != null)
            {

                //TbVeiculo objResgate = await db.TbVeiculos.Where(v => v.IdVeiculo == veiculo.IdVeiculo
                // && v.IdGaragem == veiculo.IdGaragem).FirstOrDefaultAsync();

                objResgate.IdGaragem = veiculo.IdGaragem;
                objResgate.IdModelo = veiculo.IdModelo;
                objResgate.IdCor = veiculo.IdCor;
                objResgate.KmVeiculo = veiculo.Km;
                objResgate.AnomodeloVeiculo = veiculo.Ano;
                objResgate.ValorcompraVeiculo = veiculo.ValorC;
                objResgate.ValorvendaVeiculo = veiculo.ValorV;
                objResgate.PlacaVeiculo = veiculo.Placa;
                objResgate.MotorVeiculo = veiculo.Motor;
                objResgate.DirecaoVeiculo = veiculo.DirecaoVeiculo;
                objResgate.CombustivelVeiculo = veiculo.CombustivelVeiculo;
                objResgate.CambioVeiculo = veiculo.CambioVeiculo;
                objResgate.SituacaoVeiculo = veiculo.SituacaoVeiculo;
                objResgate.ObsVeiculo = veiculo.Obs;

                await db.SaveChangesAsync();

                return 1;
            }
            else
            {
                return -1;
            }
        }

        public async Task<List<VeiculoVO>> ConsultarVeiculo(VeiculoVO veiculo)
        {
            //pesquisa no BD
            //retorna list de Tbcliente
            List<TbVeiculo> lstConsulta = await db.TbVeiculos
                                            //só faça uma consulta com o mínimo de recurso possível, so onecessário para consultar
                                            .AsNoTracking()
                                            .Where(p => p.IdGaragem == veiculo.IdGaragem).ToListAsync();

            List<VeiculoVO> lstRetorno = new List<VeiculoVO>();

            foreach (var item in lstConsulta)
            {
                lstRetorno.Add(new VeiculoVO
                {
                    IdVeiculo = item.IdVeiculo,
                    Cor = item.IdCorNavigation.NomeCor,
                    Km = item.KmVeiculo,
                    Ano = item.AnomodeloVeiculo,
                    ValorCompra = item.ValorcompraVeiculo.ToString("C2"),
                    ValorPago = item.ValorvendaVeiculo.ToString("C2"),
                    Placa = item.PlacaVeiculo,
                    Motor = item.MotorVeiculo,
                    Direcao = Convert.ToString(item.DirecaoVeiculo),
                    Combustivel = Convert.ToString(item.CombustivelVeiculo),
                    Cambio = Convert.ToString(item.CambioVeiculo),
                    Situacao = Convert.ToString(item.SituacaoVeiculo),
                    Obs = item.ObsVeiculo

                });
            }
            return lstRetorno;
        }

        public async Task<int> ExcluirVeiculo(int id)
        {
            try
            {
                //Não é possível excluir quando está refenciado em outra tabela e ter espaço no postman depois dos :
                TbVeiculo objExcluir = db.TbVeiculos.FirstOrDefault(c => c.IdVeiculo == id);

                if (objExcluir == null)
                    return 0;

                db.TbVeiculos.Remove(objExcluir);
                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1;
            }

        }

        #endregion

        #region Gerenciar Cor Desktop
        public async Task<int> CadastrarCor(TbCor cor)
        {
            try
            {
                await db.AddAsync(cor);
                await db.SaveChangesAsync();
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> AlterarCor(VeiculoVO cor)
        {

            TbCor objResgate = await db.TbCors
                              .FirstOrDefaultAsync(c => c.IdCor == cor.IdCor);
            if (objResgate != null)
            {
                objResgate.NomeCor = cor.Cor.ToUpper();
                await db.SaveChangesAsync();
                return 1;
            }

            return -1;
        }

        public async Task<int> ExcluirCor(int cor)  
        {
            try
            {
                TbCor objRestage = await db.TbCors.FirstOrDefaultAsync(c => c.IdCor == cor);

                if (objRestage == null)
                    return 0; // Não encontrado

                db.TbCors.Remove(objRestage); // Remover do contexto
                await db.SaveChangesAsync();  // Salvar as alterações

                return 1; // Sucesso
            }
            catch
            {
                return -1; // Erro
            }
        }

        public async Task<List<TbCor>> ConsultarCor(VeiculoVO cor)
        {
            List<TbCor> lstConsulta = await db.TbCors
                                           //só faça uma consulta com o mínimo de recurso possível, so onecessário para consultar
                                           .AsNoTracking()
                                           .Where(p => p.IdGaragem == cor.IdGaragem).OrderBy(cor => cor.NomeCor)
                                           .ToListAsync();

            List<VeiculoVO> lstRetorno = new List<VeiculoVO>();


            foreach (var item in lstConsulta)
            {
                lstRetorno.Add(new VeiculoVO
                {
                    IdCor = item.IdCor,
                    IdGaragem = item.IdGaragem,
                    Cor = item.NomeCor
                });
            }

            return lstConsulta;
        }

        #endregion         

        #region Gerenciar Modelos Desktop
        public async Task<int> CadastrarModelo(TbModelo modelo)
        {
            try
            {
                await db.AddAsync(modelo);

                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> AlterarModelo(VeiculoVO modelo)
        {
            try
            {
                TbModelo objModelo = await db.TbModelos.Where(m => m.IdModelo == modelo.IdModelo).FirstOrDefaultAsync(); //&& m.IdGaragem == modelo.IdGaragem).FirstOrDefaultAsync();

                objModelo.NomeModelo = modelo.Modelo;
                objModelo.IdMarca = modelo.IdMarca;

                db.SaveChanges();
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> ExcluirModelo(int id)
        {
            try
            {
                TbModelo objResgate = await db.TbModelos.Where(m => m.IdModelo == id).FirstOrDefaultAsync(); //&& m.IdGaragem == modelo.IdGaragem).FirstOrDefaultAsync();

                if (objResgate == null)
                    return 0;

                db.TbModelos.Remove(objResgate);

                await db.SaveChangesAsync();
                return 1;
            }
            catch
            {
                return -1;
            }
        }
        public async Task<List<TbModelo>> ConsultarModeloDesktop(int codGaragemLogada)
        {

            List<TbModelo> lstModelos = await db.TbModelos
                                       .AsNoTracking()
                                       .Where(m => m.IdGaragem == codGaragemLogada) //&& m.IdMarca == idMarca)
                                       .OrderBy(m => m.NomeModelo)
                                       .ToListAsync();



            List<VeiculoVO> lstRetorno = new List<VeiculoVO>();

            foreach (var item in lstModelos)
            {
                lstRetorno.Add(new VeiculoVO
                {
                    IdModelo = item.IdModelo,
                    IdGaragem = item.IdGaragem,
                    Modelo = item.NomeModelo
                });


            }
            return lstModelos;
        }
        #endregion

        #region Gerenciar Marca Desktop

        public async Task<int> CadastrarMarca(TbMarca marca)
        {
            try
            {
                await db.AddAsync(marca);

                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> AlterarMarca(VeiculoVO marca)
        {

            TbMarca objMarca = await db.TbMarcas.Where(m => m.IdMarca == marca.IdMarca).FirstOrDefaultAsync(); //&& m.IdGaragem == modelo.IdGaragem).FirstOrDefaultAsync();
            if (objMarca != null)
            {
                objMarca.NomeMarca = marca.Marca;

                await db.SaveChangesAsync();
                return 1;

            }
            return -1;

        }

        public async Task<int> ExcluirMarca(int id)
        {
            try
            {
                TbMarca objResgate = await db.TbMarcas.Where(m => m.IdMarca == id).FirstOrDefaultAsync(); //&& m.IdGaragem == modelo.IdGaragem).FirstOrDefaultAsync();

                if (objResgate == null)
                    return 0;

                db.TbMarcas.Remove(objResgate);

                await db.SaveChangesAsync();
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<List<TbMarca>> ConsultarMarcasDesktop(int codGaragemLogada)
        {

            List<TbMarca> lstMarcas = await db.TbMarcas
                                       .AsNoTracking()
                                       .Where(m => m.IdGaragem == codGaragemLogada).ToListAsync();

            List<MarcaVO> lstRetorno = new List<MarcaVO>();

            foreach (var item in lstMarcas)
            {
                lstRetorno.Add(new MarcaVO
                {
                    IdMarca = item.IdMarca,
                    IdGaragem = item.IdGaragem,
                    NomeMarca = item.NomeMarca
                });


            }
            return lstMarcas;
        }
        #endregion
    }
}
