using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using System.IO;

namespace ProjetoCadastroCliente
{
    internal class Funcoes
    {
        public static bool pergunta(string pergunta)
        {
            MessageBox.Show(pergunta, "Projeto C#", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            bool resposta = MessageBox.Show(pergunta, "Projeto C#", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            if (resposta == true)
                return true;
            else
                return false;



        }
       //Testando tratamento de exceção
        public static DataTable BuscaSQL(string comandoSql,Dictionary<string, object> parametros)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conexao = new MySqlConnection("Server=localhost;Port=3306;Database=baseCliente;User=root;Password="))
            {
                conexao.Open();

                using (MySqlCommand cmd = conexao.CreateCommand())
                {
                    if(parametros != null)
                    {
                        foreach(var parametro in parametros)
                        {
                            cmd.Parameters.AddWithValue(parametro.Key, parametro.Value);
                        }
                    }
                    cmd.CommandText = comandoSql;

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }


            }
            return dt;
        }

        public static void CarregarComboBox(ComboBox cb, string campo, string tabela)
        {
            string sql = $"SELECT DISTINCT {campo} FROM {tabela} WHERE {campo} <> @vazio";

            var parametros = new Dictionary<string, object>();
            parametros.Add("@vazio", string.Empty);

            cb.DataSource = Funcoes.BuscaSQL(sql, parametros);
            cb.DisplayMember = campo;
            cb.SelectedIndex = -1;
        }

        public static string CaminhoFotos(string pasta, string id)
        {
            if (string.IsNullOrWhiteSpace(id)) 
                throw new Exception("ID invalido");
               return Path.Combine(pasta, id + ".png");
        }

        public static class Configuracao
        {
            public static string PastaFotos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CadastroCliente", "Fotos");
        }
            
            

        
           
        
    }
}
