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

        //string pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CadastroCliente", "Fotos");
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

                //if (File.Exists(caminhoFotos + linhas.Cells["id"].Value.ToString() + ".png"))
                //{
                //    linhas.Cells["Foto"].Value = Image.FromFile(caminhoFotos + linhas.Cells["id"].Value.ToString() + ".png");
                //}

                //else
                //{
                //    linhas.Cells["Foto"].Value = Properties.Resources._2avatar_2092113_1280;
                //}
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
            dgLista.DataSource = Funcoes.BuscaSQL("SELECT * FROM clientes WHERE 1 " + GerarFiltro());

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

        private string GerarFiltro()
        {
            string filtro = "";

            if(PesqCod.Text != "")
            {
                filtro += " AND id = " + PesqCod.Text;
            }

            if(PesqNome.Text != "")
            {
                filtro += " AND (nome LIKE '%" + PesqNome.Text + "%' OR documento LIKE '%" + PesqNome.Text + "%')";
            }

            if (PesqGenero.Text != "")
            {
                filtro += $" AND genero = '{PesqGenero.Text}'";
            }

            if (PesqEstCivil.Text != "")
            {
                filtro += $" AND estado_civil = '{PesqEstCivil.Text}'";
            }
            
            if(PesqEndereco.Text != "")
            {
                string e = PesqEndereco.Text;
                filtro += $" AND (cep LIKE '%{e}%' OR endereco LIKE '%{e}%' OR bairro LIKE '%{e}%' OR numero LIKE '%{e}%' OR estado LIKE '%{e}%' OR cidade LIKE '%{e}%')";
            }

            try
            {
                DateTime data = Convert.ToDateTime(PesqNasc.Text);
                filtro += $" AND nascimento = '{data.ToString("yyyy-MM-dd")}'";
            }
            catch (Exception)
            {

                
            }

            if(PesqAtivo.Checked == true)
            {
                filtro += " AND situacao = 'Ativo'";
            } else if (PesqCancelado.Checked == true)
            {
                filtro += " AND situacao = 'Cancelado'";
            }

            return filtro;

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
                //linhas.Cells["Foto"].Value = Image.FromFile(caminhoFotos + linhas.Cells["id"].Value.ToString() + ".png");

              //Ta certo //using (FileStream temp = new FileStream(Funcoes.CaminhoFotos(pasta, linhas.Cells["id"].Value.ToString()), FileMode.Open, FileAccess.Read))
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
