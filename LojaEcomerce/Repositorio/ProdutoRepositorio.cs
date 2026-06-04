using LojaEcomerce.Interfaces;
using LojaEcomerce.Models;
using MySql.Data.MySqlClient;

namespace LojaEcomerce.Repositorio
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {

        private readonly string _connectionString;

        public ProdutoRepositorio(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Conexao");
        }

        //MÉTODO LISTA TODOS

        public IEnumerable<ProdutoViewModel> ListarTodos()
        {
            var lista = new List<ProdutoViewModel>();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            var cmd = new MySqlCommand("SELECT * FROM tb_produtos", conn);


            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new ProdutoViewModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nome = reader["Nome"].ToString()!,

                });
            }
            return lista;
        }

    }

}
