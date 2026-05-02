using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.IO;
using System.Data;
using System.Net.Http;
using Newtonsoft.Json;
using System.Windows.Forms.VisualStyles;
using System.Collections.Generic;



namespace ProjetoCadastroCliente
{
    public partial class FormCadCliente : Form
    {
        public FormCadCliente()
        {
            InitializeComponent();
        }

        string caminho = "Server=localhost;Port=3306;Database=baseCliente;User=root;Password=";
        
        string pasta = Funcoes.Configuracao.PastaFotos;

        private void FormCadCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
                e.SuppressKeyPress = true;
            }
        }

        private void SalvarClienteMySQL()
        {
            using (MySqlConnection conexao = new MySqlConnection(caminho))
            {
                conexao.Open();

                using (MySqlCommand comando = new MySqlCommand())
                {
                    comando.Connection = conexao;
                    if (TextId.Text == "")
                    {
                        comando.CommandText = "INSERT INTO clientes (nome, documento, genero, rg, nascimento, estado_civil, " +
                            "celular, estado, cidade, cep, endereco, bairro, numero, email, observacao, situacao) VALUES " +
                            "(@nome, @documento, @genero, @rg, @nascimento,  @estado_civil, @celular, @estado, @cidade, @cep, " +
                            "@endereco, @bairro, @numero, @email, @observacao, @situacao)";
                    }
                    else
                    {
                        comando.CommandText = "UPDATE clientes SET nome = @nome, documento = @documento," +
                            " genero = @genero, rg = @rg, nascimento = @nascimento, estado_civil = @estado_civil, celular = @celular, " +
                            "estado = @estado, cidade = @cidade, cep = @cep, endereco = @endereco, bairro = @bairro, numero = @numero, email = @email, " +
                            "observacao = @observacao, situacao = @situacao WHERE id = @id";
                        comando.Parameters.AddWithValue("@id", int.Parse(TextId.Text));
                    }


                    comando.Parameters.AddWithValue("@nome", TextNome.Text);
                    comando.Parameters.AddWithValue("@documento", TextDoc.Text);

                    if (OpMasc.Checked)
                    {
                        comando.Parameters.AddWithValue("@genero", "Masculino");
                    }
                    else if (OpFem.Checked)
                    {
                        comando.Parameters.AddWithValue("@genero", "Feminino");
                    }
                    else
                    {
                        comando.Parameters.AddWithValue("@genero", "Outro");
                    }

                    comando.Parameters.AddWithValue("@rg", TextRg.Text);

                    if (!TextNasc.MaskCompleted)
                    {
                        comando.Parameters.AddWithValue("@nascimento", DBNull.Value);
                    }
                    else
                    {
                        comando.Parameters.AddWithValue("@nascimento", Convert.ToDateTime(TextNasc.Text));
                    }

                    comando.Parameters.AddWithValue("@estado_civil", TextEstCivil.Text);
                    comando.Parameters.AddWithValue("@celular", TextCell.Text);
                    comando.Parameters.AddWithValue("@estado", TextEstado.Text);
                    comando.Parameters.AddWithValue("@cidade", TextCidade.Text);
                    comando.Parameters.AddWithValue("@cep", TextCep.Text);
                    comando.Parameters.AddWithValue("@endereco", TextEndereco.Text);
                    comando.Parameters.AddWithValue("@bairro", TextBairro.Text);
                    comando.Parameters.AddWithValue("@numero", TextNum.Text);
                    comando.Parameters.AddWithValue("@email", TextEmail.Text);
                    comando.Parameters.AddWithValue("@observacao", TextObs.Text);
                    if (CkSituacao.Checked)
                    {
                        comando.Parameters.AddWithValue("@situacao", "Ativo");
                    }
                    else
                    {
                        comando.Parameters.AddWithValue("@situacao", "Inativo");
                    }

                    comando.ExecuteNonQuery();

                    if (TextId.Text == "")
                    {
                        comando.CommandText = "SELECT @@IDENTITY";
                        TextId.Text = comando.ExecuteScalar().ToString();
                    }
                }

            }
            MessageBox.Show("DEU CERTO");
        }

        private void BtSalvar_Click(object sender, EventArgs e)
        {
            if (Validacoes() == true)
            {
                return;
            }

            SalvarClienteMySQL();
        }

        private bool Validacoes()
        {
            //verificar se o campo nome está vazio
            if (TextNome.Text == "")
            {
                MessageBox.Show("O campo NOME é obrigatório.");
                TextNome.Focus();
                return true;
            }

            //verificar se selecionou o documento
            if (OpCpf.Checked == false && OpCnpj.Checked == false)
            {
                MessageBox.Show("Selecione algum documento.\r CPF ou CNPJ");
                OpCpf.Focus();
                return true;
            }

            //verificar se o campo documento está vazio
            if (TextDoc.Text == "")
            {
                if (OpCpf.Checked == true)
                {
                    MessageBox.Show("Digite o CPF.");
                    OpCpf.Focus();
                }
                else
                {
                    MessageBox.Show("Digite o CNPJ.");
                    OpCnpj.Focus();
                }

                return true;
            }

            //verificar se selecionou o gênero
            if (OpMasc.Checked == false && OpFem.Checked == false && OpOutros.Checked == false)
            {
                MessageBox.Show("Selecione o gênero.");
                BoxGenero.Focus();
                return true;

            }

            if (TextNasc.Text != "  /  /")
            {
                try
                {
                    Convert.ToDateTime(TextNasc.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Data de nascimento inválida.");
                    TextNasc.Focus();
                    return true;


                }
            }


            return false;
        }

        private void BtNovo_Click(object sender, EventArgs e)
        {
            if (Funcoes.pergunta("Limpar os campos para um novo cadastro?") == false)
                return;

            TextId.Clear();
            TextNome.Clear();
            TextDoc.Clear();
            OpCpf.Checked = false;
            OpCnpj.Checked = false;
            OpMasc.Checked = false;
            OpFem.Checked = false;
            OpOutros.Checked = false;
            TextRg.Clear();
            TextNasc.Clear();
            TextEstCivil.Text = "";
            TextCell.Clear();
            TextEstado.Text = "";
            TextCidade.Text = "";
            TextCep.Clear();
            TextEndereco.Text = "";
            TextBairro.Text = "";
            TextNum.Clear();
            TextEmail.Clear();
            TextObs.Clear();
            CkSituacao.Checked = true;
            BtSalvar.Text = "Salvar";
            ImgCliente.Image = Properties.Resources._2avatar_2092113_1280;



        }

        private void BtFechar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que deseja fechar o formulário?",
                "Erick Transariano", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            Close();



        }

        private void OpCpf_CheckedChanged(object sender, EventArgs e)
        {
            if (OpCpf.Checked == true)
            {
                TextDoc.Mask = "000,000,000-00";
                TextDoc.Clear();
                TextDoc.Focus();
            }
        }

        private void OpCnpj_CheckedChanged(object sender, EventArgs e)
        {
            if (OpCnpj.Checked == true)
            {
                TextDoc.Mask = "00,000,000/0000-00";
                TextDoc.Clear();
                TextDoc.Focus();
            }
        }

        private void OpMasc_CheckedChanged(object sender, EventArgs e)
        {
            TextRg.Focus();
        }

        private void OpFem_CheckedChanged(object sender, EventArgs e)
        {
            TextRg.Focus();
        }

        private void OpOutros_CheckedChanged(object sender, EventArgs e)
        {
            TextRg.Focus();
        }

        private void TextNasc_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (TextNasc.Text == "  /  /")
                return;

            try
            {
                TextNasc.Text = Convert.ToDateTime(TextNasc.Text).ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Data de nascimento inválida.");
                e.Cancel = true;
            }


        }

        private void TextEstCivil_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (TextEstCivil.Text == "")
                return;

            if (TextEstCivil.SelectedIndex == -1)
            {
                MessageBox.Show("Estado civil inválido.");
                e.Cancel = true;
            }


        }

        private void TextEstado_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (TextEstado.Text == "")
                return;

            if (TextEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Estado inválido.");
                e.Cancel = true;
            }

        }

        private void TextNome_TextChanged(object sender, EventArgs e)
        {
            TextNome.SelectionStart = TextNome.Text.Length;
        }

        private void TextCep_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (TextCep.Text.Replace(" ", "").Length == 0)
                return;
            if (TextCep.Text.Replace(" ", "").Length < 8)
            {
                MessageBox.Show("CEP inválido.");
                e.Cancel = true;
            }

            LblAviso.Visible = true;
            Application.DoEvents();

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage resposta = client.GetAsync($"https://viacep.com.br/ws/{TextCep.Text}/json/").Result;

                    //MessageBox.Show(resposta.Content.ReadAsStringAsync().Result);

                    dynamic json = JsonConvert.DeserializeObject(resposta.Content.ReadAsStringAsync().Result);

                    if (json.erro == null)
                    {
                        TextCidade.Text = (json.localidade.ToString());
                        TextEndereco.Text = (json.logradouro.ToString());
                        TextBairro.Text = (json.bairro.ToString());
                        TextEstado.Text = (json.uf.ToString());
                        TextCep.Text = (json.cep.ToString());

                        foreach (var item in TextEstado.Items)
                        {
                            if (item.ToString().Contains($"({TextEstado.Text})"))
                            {
                                TextEstado.Text = item.ToString();
                                break;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("CEP não encontrado.");
                        e.Cancel = true;

                    }
                }
                catch (Exception)
                {

                    MessageBox.Show("Não foi possivel realizar a consula\rVerifique sua conexão.");
                }
                
            }

            LblAviso.Visible = false;

        }

        private void TextDoc_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            if (TextDoc.Text.Length == 0)
                return;

            if (OpCpf.Checked == true && TextDoc.Text.Replace(" ", "").Length < 11)
            {
                MessageBox.Show("CPF inválido.");
                e.Cancel = true;
            }
            else if (OpCnpj.Checked == true && TextDoc.Text.Replace(" ", "").Length < 14)
            {
                MessageBox.Show("CNPJ inválido.");
                e.Cancel = true;
            }
        }


        private void BtAddFoto_Click(object sender, EventArgs e)
        {
            if (TextId.Text == "")
            {
                MessageBox.Show("Salve os dados antes de adicionar uma foto.");
                return;
            }

            OpenFileDialog caixa = new OpenFileDialog();

            caixa.Filter = "Arquivo de imagem|*.jpg;*jpeg;*.png;*.bmp";

            if (caixa.ShowDialog() == DialogResult.OK)
            {
                Directory.CreateDirectory(pasta);

                string caminhoFotos = Path.Combine(Funcoes.CaminhoFotos(pasta, TextId.Text));

                File.Copy(caixa.FileName, caminhoFotos, true);

                ImgCliente.Image = Image.FromFile(caminhoFotos);

                
            }
        }

        private void BtRemoveFoto_Click(object sender, EventArgs e)
        {
           // string caminhoFotos = Funcoes.CaminhoFotos(pasta, TextId.Text);

            if (TextId.Text == "")
            {
                MessageBox.Show("não tem foto pra remover.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!File.Exists(Funcoes.CaminhoFotos(pasta,TextId.Text)))
            {
                MessageBox.Show("não tem foto pra remover.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Deseja remover a foto do cliente?", "Cadastro", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;


            ImgCliente.Image = Properties.Resources._2avatar_2092113_1280;

            File.Delete(Funcoes.CaminhoFotos(pasta, TextId.Text));
        }

        private void FormCadCliente_Load(object sender, EventArgs e)
        {

            Funcoes.CarregarComboBox(TextEndereco, "endereco", "clientes");
            Funcoes.CarregarComboBox(TextBairro, "bairro", "clientes");
            Funcoes.CarregarComboBox(TextCidade, "cidade", "clientes");


            if (TextId.Text == "")
                return;

            BtSalvar.Text = "Atualizar";
            string sql = "SELECT * FROM clientes WHERE ID = @id";

            var parametros = new Dictionary<string, object>();
            parametros.Add("@id", TextId.Text);

            DataTable dt = Funcoes.BuscaSQL(sql, parametros);

            TextNome.Text = dt.Rows[0]["nome"].ToString();
            TextRg.Text = dt.Rows[0]["rg"].ToString();
            TextEstCivil.Text = dt.Rows[0]["estado_civil"].ToString();
            TextNasc.Text = dt.Rows[0]["nascimento"].ToString();
            TextCep.Text = dt.Rows[0]["cep"].ToString();
            TextEndereco.Text = dt.Rows[0]["endereco"].ToString();
            TextNum.Text = dt.Rows[0]["numero"].ToString();
            TextBairro.Text = dt.Rows[0]["bairro"].ToString();
            TextCidade.Text = dt.Rows[0]["cidade"].ToString();
            TextEstado.Text = dt.Rows[0]["estado"].ToString();
            TextCell.Text = dt.Rows[0]["celular"].ToString();
            TextEmail.Text = dt.Rows[0]["email"].ToString();
            TextObs.Text = dt.Rows[0]["observacao"].ToString();

            if (dt.Rows[0]["documento"].ToString().Length == 11)
            {
                OpCpf.Checked = true;
            }
            else
            {
                OpCnpj.Checked = true;
            }
            TextDoc.Text = dt.Rows[0]["documento"].ToString();

            if (dt.Rows[0]["genero"].ToString() == "Masculino")
            {
                OpMasc.Checked = true;
            }
            else if (dt.Rows[0]["genero"].ToString() == "Feminino")
            {
                OpFem.Checked = true;
            }
            else
            {
                OpOutros.Checked = true;
            }

            if (dt.Rows[0]["situacao"].ToString() == "Ativo")
            {
                CkSituacao.Checked = true;
            }
            else
            {
                CkSituacao.Checked = false;
            }

            if (File.Exists(Funcoes.CaminhoFotos(pasta, TextId.Text)))
            {
                ImgCliente.LoadAsync(Funcoes.CaminhoFotos(pasta, TextId.Text));
            }
            else
            {
                ImgCliente.Image = Properties.Resources._2avatar_2092113_1280;
            }


        }

        private void TextCep_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void ImgCliente_Click(object sender, EventArgs e)
        {

        }
    }
}
