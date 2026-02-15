using API_VENDEDOR.Model;
using API_VENDEDOR.VO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace API_VENDEDOR.DAO
{
    public class VendedorDAO
    {

        private readonly DbGaragemCarsContext db;

        public VendedorDAO()
        {
            db = new DbGaragemCarsContext();
        }

        #region GERENCIAR CLIENTES
        //todo método no C# async tem que ter a TASK que significa tarefa
        //<tipo do retorno>
        public async Task<int> CadastrarCliente(TbCliente cliente)
        {
            try
            {
                //pega o db e adiciona o cliente
                await db.AddAsync(cliente);
                //salva a alteração
                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1; ;
            }
        }

        /// <summary>
        /// Cadastra um novo cliente
        /// </summary>
        /// <param name="cliente">obj de parametro que cadastra um novo cliente</param>
        /// <returns>um novo cleinte cadastrado</returns>
        public async Task<int> AlterarCliente(ClienteVO cliente)
        {
            try
            {
                //resgata o registro para alterar
                TbCliente objResgate = await db.TbClientes
                                       .FirstOrDefaultAsync(c => c.IdCliente == cliente.IdCliente && c.IdVendedor == cliente.IdVendedor);

                //pega as informações e atualiza
                objResgate.NomeCliente = cliente.NomeCliente;
                objResgate.TelefoneCliente = cliente.TelefoneCliente;
                objResgate.EmailCliente = cliente.EmailCliente;
                objResgate.EnderecoCliente = cliente.EnderecoCliente;
                objResgate.CpfCliente = cliente.CpfCliente;
                objResgate.ObsCliente = cliente.ObsCliente;

                //salva as informações atualizadas
                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Consulta todos do cleintes do vendedor
        /// </summary>
        /// <param name="vendedor">obj de parametro que filtra os cleintes pelo id do vendedor</param>
        /// <returns>lista de todos os clientes</returns>
        public async Task<List<ClienteVO>> ConsultarCliente(VendedorVO vendedor)
        {
            //pesquisa no BD
            //retorna list de Tbcliente no lstconsulta
            List<TbCliente> lstConsulta = await db.TbClientes
                                            //só faça uma consulta com o mínimo de recurso possível, so o necessário para consultar
                                            //não precisa gerar obj de memória desnecessários
                                            .AsNoTracking()
                                            .Where(p => p.IdVendedor == vendedor.IdVendedor).ToListAsync();

            //guard ao obj da list no lstretorno
            List<ClienteVO> lstRetorno = new List<ClienteVO>();

            foreach (var item in lstConsulta)
            {
                lstRetorno.Add(new ClienteVO
                {
                    CpfCliente = item.CpfCliente,
                    EmailCliente = item.EmailCliente,
                    EnderecoCliente = item.EnderecoCliente,
                    IdCliente = item.IdCliente,
                    IdVendedor = item.IdVendedor,
                    NomeCliente = item.NomeCliente,
                    ObsCliente = item.ObsCliente,
                    TelefoneCliente = item.TelefoneCliente
                });
            }
            return lstRetorno;
        }
        #endregion

        #region GERENCIAR VENDEDORES
        public async Task<int> GravarMeusDados(VendedorVO vo)
        {
            try
            {
                TbVendedor objResgate = await db.TbVendedors
                                        .FirstOrDefaultAsync(p => p.IdVendedor == vo.IdVendedor);

                //restaga e informação e altera
                objResgate.NomeVendedor = vo.NomeVendedor;
                objResgate.TelefoneVendedor = vo.TelVendedor;
                objResgate.EmailVendedor = vo.EmailVendedor;
                objResgate.EnderecoVendedor = vo.EnderecoVendedor;

                //salva as info alteradas
                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<VendedorVO> DetalharDadosVendedor(VendedorVO vo)
        {
            //vem do BD uma TBVendedor
            TbVendedor objResgate = await db.TbVendedors
                                       .AsNoTracking()
                                       .FirstOrDefaultAsync(v => v.IdVendedor == vo.IdVendedor);

            return new VendedorVO
            {
                EmailVendedor = objResgate.EmailVendedor,
                EnderecoVendedor = objResgate.EnderecoVendedor,
                IdGaragem = objResgate.IdGaragem,
                IdVendedor = objResgate.IdVendedor,
                NomeVendedor = objResgate.NomeVendedor,
                TelVendedor = objResgate.TelefoneVendedor
            };
        }

        // o ponto de ?, significa que o vendedor pode ser nullo
        public async Task<TbVendedor?> Logar(string login)
        {
            //retorna a espera da consulta na tb_vendedores, verifica se o e-mail cadastrado no banco do vendedor logado 
            //é igual ao que ele logou no sistema
            return await db.TbVendedors
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.EmailVendedor == login);
        }

        public async Task<bool> VerificarCPFExistenteClienteVendedor(ClienteVO clienteVO)
        {
            int count = 0;

            if (clienteVO.IdCliente == 0)
                count = db.TbClientes.AsNoTracking().Where(c => (c.CpfCliente == clienteVO.CpfCliente || c.EmailCliente == clienteVO.EmailCliente)
                                                                        && c.IdVendedor == clienteVO.IdVendedor).Count();

            else
                count = db.TbClientes.AsNoTracking().Where(c => (c.CpfCliente == clienteVO.CpfCliente || c.EmailCliente == clienteVO.EmailCliente)
                                                                 && c.IdVendedor == clienteVO.IdVendedor
                                                                 && c.IdCliente != clienteVO.IdCliente).Count();

            return count == 0 ? true : false;
        }

        public async Task<bool> VerificarEmailExistenteVendedor(VendedorVO vendedorVO)
        {
            int count = 0;


            count = db.TbVendedors.AsNoTracking().Where(v => (v.EmailVendedor.ToUpper() == vendedorVO.EmailVendedor.ToUpper())
                                                                      && v.IdVendedor != vendedorVO.IdVendedor).Count();

            return count == 0 ? true : false;
        }

        public async Task<int> CadastrarVendedor(TbVendedor vo)
        {
            try
            {
                //pega o db e adiciona o cliente
                await db.AddAsync(vo);
                //salva a alteração
                await db.SaveChangesAsync();

                return 1;
            }
            catch
            {
                return -1; ;
            }
        }

        public async Task<int> AlterarVendedor(VendedorVO vo)
        {
            try
            {
                TbVendedor objResgate = await db.TbVendedors
                                        .FirstOrDefaultAsync(v => v.IdVendedor == vo.IdVendedor);

                objResgate.NomeVendedor = vo.NomeVendedor;
                objResgate.EmailVendedor = vo.EmailVendedor;
                objResgate.EnderecoVendedor = vo.EnderecoVendedor;
                objResgate.TelefoneVendedor = vo.TelVendedor;
                objResgate.StatusVendedor = vo.StatusVendedor;

                await db.SaveChangesAsync();
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<int> ExcluirVendedor(int id)
        {

            try
            {
                TbVendedor objExcluir = db.TbVendedors.FirstOrDefault(v => v.IdVendedor == id);
                if (objExcluir != null)
                {
                    db.TbVendedors.Remove(objExcluir);
                    await db.SaveChangesAsync();
                }

                return 1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<List<VendedorVO>> ConsultarVendedor(VendedorVO vendedor)
        {
            //pesquisa no BD
            //retorna list de Tbcliente
            List<TbVendedor> lstConsulta = await db.TbVendedors
                                            //só faça uma consulta com o mínimo de recurso possível, so onecessário para consultar
                                            .AsNoTracking()
                                            .Where(p => p.IdGaragem == vendedor.IdGaragem).OrderBy(v => v.NomeVendedor).ToListAsync();

            List<VendedorVO> lstRetorno = new List<VendedorVO>();

            foreach (var item in lstConsulta)
            {
                lstRetorno.Add(new VendedorVO
                {
                    NomeVendedor = item.NomeVendedor,
                    EmailVendedor = item.EmailVendedor,
                    EnderecoVendedor = item.EnderecoVendedor,
                    TelVendedor = item.TelefoneVendedor,
                    StatusVendedor = item.StatusVendedor,
                    
                });
            }
            return lstRetorno;
        }

        public async Task<bool> VerificarEmailExistente(string email, int id)
        {
            int contar = 0;

            if (id == 0)
                contar = db.TbVendedors.Where(v => v.EmailVendedor == email).Count();
            else
                contar = db.TbVendedors.Where(v => v.EmailVendedor == email && v.IdVendedor != id).Count();
            return contar == 0 ? true : false; 
        }
        public async Task<int> RedefinirSenha(string email, string senhaCriptografada)
        {
            var vendedor = await db.TbVendedors
                .FirstOrDefaultAsync(v => v.EmailVendedor == email);

            if (vendedor == null)
                return 0; // não encontrou

            vendedor.SenhaVendedor = senhaCriptografada;

            await db.SaveChangesAsync();
            return 1;
        }
        #endregion
    }
}


