using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoCadastroCliente
{
    public partial class FrmMenuClientes : Form
    {
        public FrmMenuClientes()
        {
            InitializeComponent();
        }

         string pasta = Funcoes.Configuracao.PastaFotos;

        private void FrmMenuClientes_Load(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        private void BtAdd_Click(object sender, EventArgs e)
        {
            FormCadCliente frm = new FormCadCliente();

            frm.ShowDialog();
        }

        private void dgLista_Sorted(object sender, EventArgs e)
        {
            ReorganizarDataGridView();
        }

        private void ReorganizarDataGridView()
        {
            foreach (DataGridViewRow linhas in dgLista.Rows)
            {
                if (linhas.Cells["situacao"].Value.ToString() == "Cancelado")
                {
                    linhas.DefaultCellStyle.ForeColor = Color.Red;
                }

            }
            dgLista.ClearSelection();
            btEdit.Enabled = false;
        }

        private void dgLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btEdit.Enabled = true;
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            FormCadCliente frm = new FormCadCliente();

            frm.TextId.Text = dgLista.CurrentRow.Cells["id"].Value.ToString();

            frm.ShowDialog();

            BuscarCliente();
        }

        private void BuscarCliente()
        {
            var resultado = GerarFiltro();
            string sql = "SELECT * FROM clientes WHERE 1 " + resultado.filtro;
            dgLista.DataSource = Funcoes.BuscaSQL(sql,resultado.parametros);

            if((dgLista.RowCount * 30) + 50 > 500){
                dgLista.Height = 500;
            }
            else
                dgLista.Height = (dgLista.RowCount * 30) + 50;

            ReorganizarDataGridView();

            rodape();
            if(dgLista.RowCount == 0)
            {
                LblAviso.Visible = true;
            }
            else
            {
                LblAviso.Visible = false;
            }
        }

        private void PesqCod_TextChanged(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        private (string filtro, Dictionary<string, object> parametros) GerarFiltro()
        {
            string filtro = "";
            var parametros = new Dictionary<string, object>();

            if (PesqCod.Text != "")
            {
                filtro += " AND id = @id";
                parametros.Add("@id", PesqCod.Text);
            }

            if(PesqNome.Text != "")
            {
                filtro += " AND (nome LIKE @nome OR documento LIKE @nome)";
                parametros.Add("@nome", "%" + PesqNome.Text + "%");
            }

            if (PesqGenero.Text != "")
            {
                filtro += " AND genero = @genero";
                parametros.Add("@genero", PesqGenero.Text);
            }

            if (PesqEstCivil.Text != "")
            {
                filtro += " AND estado_civil = @estado_civil";
                parametros.Add("@estado_civil", PesqEstCivil.Text);
            }
            
            if(PesqEndereco.Text != "")
            {
                filtro += @" AND (cep LIKE @endereco OR endereco LIKE @endereco OR bairro LIKE @endereco OR 
                                  numero LIKE @endereco OR estado LIKE @endereco OR cidade LIKE @endereco)";
                parametros.Add("@endereco", "%" + PesqEndereco.Text + "%");
            }

            try
            {
                DateTime data = Convert.ToDateTime(PesqNasc.Text);
                filtro += " AND nascimento = @data";
                parametros.Add("@data", data);
            }
            catch (Exception)
            {

                
            }

            if(PesqAtivo.Checked == true)
            {
                filtro += " AND situacao = @situacao";
                parametros.Add("@situacao", "Ativo");
            } else if (PesqCancelado.Checked == true)
            {
                filtro += " AND situacao = @situacao";
                parametros.Add("@situacao", "Cancelado");
            }

            return (filtro, parametros);

        }

        private void PesqNome_TextChanged(object sender, EventArgs e)
        {
            BuscarCliente();
        }

        private void PesqTodos_CheckedChanged(object sender, EventArgs e)
        {
            if (PesqTodos.Checked == true)
            {
                BuscarCliente();
            }
        }

        private void PesqAtivo_CheckedChanged(object sender, EventArgs e)
        {
            if (PesqAtivo.Checked == true)
            {
                BuscarCliente();
            }
        }

        private void PesqCancelado_CheckedChanged(object sender, EventArgs e)
        {
            if (PesqCancelado.Checked == true)
            {
                BuscarCliente();
            }
        }

        private void rodape()
        {
            LblTotalLocalizado.Text = "Total localizado: " + dgLista.Rows.Count.ToString();

            int cont = 0;

            foreach(DataGridViewRow linhas in dgLista.Rows)
            {
                if (linhas.Cells["situacao"].Value.ToString() == "Cancelado")
                {
                    cont++;
                }
            }

            LblCancelado.Text = "Total cancelado: " + cont.ToString();
            LblAtivos.Text = "Total ativo: " + (dgLista.Rows.Count - cont).ToString();
        }

        private void dgLista_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            DataGridViewRow linhas = dgLista.Rows[e.RowIndex];

            linhas.DefaultCellStyle.BackColor = Color.LightBlue;

            

            if (File.Exists(Funcoes.CaminhoFotos(pasta,linhas.Cells["id"].Value.ToString())))
            {
                using (FileStream temp = new FileStream(Funcoes.CaminhoFotos(pasta, linhas.Cells["id"].Value.ToString()), FileMode.Open, FileAccess.Read))
                {
                    Image img = Image.FromStream(temp);
                    linhas.Cells["Foto"].Value = img;
                }
            }

            else
            {
                linhas.Cells["Foto"].Value = Properties.Resources._2avatar_2092113_1280;
            }

        }

        private void dgLista_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            dgLista.Rows[e.RowIndex].DefaultCellStyle.BackColor = (e.RowIndex %2 == 0 ? Color.White : Color.AliceBlue);

            dgLista.Rows[e.RowIndex].Cells["foto"].Value = null;
        }
    }
}
