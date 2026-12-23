using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calendario.Classes
{
    public class Conexao
    {
        #region "Variáveis"

        private static string _servidor = @"SEU_SERVIDOR\SQLEXPRESS";
        private static string _baseDeDados = "agenda";
        private static string _usuario = "seu_usuario";
        private static string _senha = "sua_senha";

        // Linha de conexão para o SQL Server
        private static string _strConexao = "Data Source = " + _servidor + "; Initial Catalog = " + _baseDeDados + "; User ID = " + _usuario + "; Password = " + _senha;

        // Variáveis para o sistema
        public string query;
        public SqlConnection conexao = new SqlConnection(_strConexao);
        public SqlCommand comando;
        public SqlDataReader dr;
        public SqlDataAdapter da;
        public DataSet ds;

        #endregion

        #region "Métodos"

        public void abreConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
            conexao.Open();
        }


        public void fechaConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
        }

        #endregion
    }
}
