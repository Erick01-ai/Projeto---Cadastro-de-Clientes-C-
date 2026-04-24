namespace ProjetoCadastroCliente
{
    partial class FrmMenuClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuClientes));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btFicha = new System.Windows.Forms.Button();
            this.btPdf = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.BtAdd = new System.Windows.Forms.Button();
            this.dgLista = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.PesqCancelado = new System.Windows.Forms.RadioButton();
            this.PesqAtivo = new System.Windows.Forms.RadioButton();
            this.PesqTodos = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.PesqEstCivil = new System.Windows.Forms.ComboBox();
            this.PesqGenero = new System.Windows.Forms.ComboBox();
            this.PesqNasc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.PesqEndereco = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.PesqNome = new System.Windows.Forms.TextBox();
            this.PesqCod = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LblTotalLocalizado = new System.Windows.Forms.Label();
            this.LblAtivos = new System.Windows.Forms.Label();
            this.LblCancelado = new System.Windows.Forms.Label();
            this.LblAviso = new System.Windows.Forms.Label();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Foto = new System.Windows.Forms.DataGridViewImageColumn();
            this.nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.documento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.estado_civil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endereco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bairro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.celular = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.observacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.situacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgLista)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btFicha);
            this.groupBox1.Controls.Add(this.btPdf);
            this.groupBox1.Controls.Add(this.btEdit);
            this.groupBox1.Controls.Add(this.BtAdd);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(224, 86);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ações";
            // 
            // btFicha
            // 
            this.btFicha.BackColor = System.Drawing.Color.Transparent;
            this.btFicha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btFicha.Enabled = false;
            this.btFicha.FlatAppearance.BorderSize = 0;
            this.btFicha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btFicha.Image = ((System.Drawing.Image)(resources.GetObject("btFicha.Image")));
            this.btFicha.Location = new System.Drawing.Point(168, 28);
            this.btFicha.Name = "btFicha";
            this.btFicha.Size = new System.Drawing.Size(48, 48);
            this.btFicha.TabIndex = 1;
            this.btFicha.UseVisualStyleBackColor = false;
            // 
            // btPdf
            // 
            this.btPdf.BackColor = System.Drawing.Color.Transparent;
            this.btPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btPdf.FlatAppearance.BorderSize = 0;
            this.btPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btPdf.Image = ((System.Drawing.Image)(resources.GetObject("btPdf.Image")));
            this.btPdf.Location = new System.Drawing.Point(114, 28);
            this.btPdf.Name = "btPdf";
            this.btPdf.Size = new System.Drawing.Size(48, 48);
            this.btPdf.TabIndex = 1;
            this.btPdf.UseVisualStyleBackColor = false;
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.Transparent;
            this.btEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btEdit.Enabled = false;
            this.btEdit.FlatAppearance.BorderSize = 0;
            this.btEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btEdit.Image = ((System.Drawing.Image)(resources.GetObject("btEdit.Image")));
            this.btEdit.Location = new System.Drawing.Point(60, 28);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(48, 48);
            this.btEdit.TabIndex = 1;
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // BtAdd
            // 
            this.BtAdd.BackColor = System.Drawing.Color.Transparent;
            this.BtAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtAdd.FlatAppearance.BorderSize = 0;
            this.BtAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtAdd.Image = ((System.Drawing.Image)(resources.GetObject("BtAdd.Image")));
            this.BtAdd.Location = new System.Drawing.Point(6, 28);
            this.BtAdd.Name = "BtAdd";
            this.BtAdd.Size = new System.Drawing.Size(48, 48);
            this.BtAdd.TabIndex = 1;
            this.BtAdd.UseVisualStyleBackColor = false;
            this.BtAdd.Click += new System.EventHandler(this.BtAdd_Click);
            // 
            // dgLista
            // 
            this.dgLista.AllowUserToAddRows = false;
            this.dgLista.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.AliceBlue;
            this.dgLista.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgLista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgLista.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dgLista.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgLista.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgLista.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Consolas", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgLista.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgLista.ColumnHeadersHeight = 29;
            this.dgLista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgLista.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.Foto,
            this.nome,
            this.documento,
            this.genero,
            this.rg,
            this.estado_civil,
            this.nascimento,
            this.cep,
            this.endereco,
            this.bairro,
            this.numero,
            this.estado,
            this.cidade,
            this.celular,
            this.email,
            this.observacao,
            this.situacao});
            this.dgLista.EnableHeadersVisualStyles = false;
            this.dgLista.GridColor = System.Drawing.Color.SkyBlue;
            this.dgLista.Location = new System.Drawing.Point(2, 103);
            this.dgLista.Name = "dgLista";
            this.dgLista.ReadOnly = true;
            this.dgLista.RowHeadersWidth = 4;
            this.dgLista.RowTemplate.Height = 30;
            this.dgLista.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgLista.Size = new System.Drawing.Size(1298, 500);
            this.dgLista.TabIndex = 1;
            this.dgLista.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgLista_CellClick);
            this.dgLista.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgLista_CellMouseEnter);
            this.dgLista.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgLista_CellMouseLeave);
            this.dgLista.Sorted += new System.EventHandler(this.dgLista_Sorted);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.PesqCancelado);
            this.groupBox2.Controls.Add(this.PesqAtivo);
            this.groupBox2.Controls.Add(this.PesqTodos);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.PesqEstCivil);
            this.groupBox2.Controls.Add(this.PesqGenero);
            this.groupBox2.Controls.Add(this.PesqNasc);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.PesqEndereco);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.PesqNome);
            this.groupBox2.Controls.Add(this.PesqCod);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.groupBox2.Location = new System.Drawing.Point(242, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1008, 86);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opções de Consulta";
            // 
            // PesqCancelado
            // 
            this.PesqCancelado.AutoSize = true;
            this.PesqCancelado.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold);
            this.PesqCancelado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.PesqCancelado.Location = new System.Drawing.Point(852, 55);
            this.PesqCancelado.Name = "PesqCancelado";
            this.PesqCancelado.Size = new System.Drawing.Size(111, 24);
            this.PesqCancelado.TabIndex = 12;
            this.PesqCancelado.Text = "Cancelado";
            this.PesqCancelado.UseVisualStyleBackColor = true;
            this.PesqCancelado.CheckedChanged += new System.EventHandler(this.PesqCancelado_CheckedChanged);
            // 
            // PesqAtivo
            // 
            this.PesqAtivo.AutoSize = true;
            this.PesqAtivo.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold);
            this.PesqAtivo.ForeColor = System.Drawing.Color.Green;
            this.PesqAtivo.Location = new System.Drawing.Point(852, 31);
            this.PesqAtivo.Name = "PesqAtivo";
            this.PesqAtivo.Size = new System.Drawing.Size(75, 24);
            this.PesqAtivo.TabIndex = 11;
            this.PesqAtivo.Text = "Ativo";
            this.PesqAtivo.UseVisualStyleBackColor = true;
            this.PesqAtivo.CheckedChanged += new System.EventHandler(this.PesqAtivo_CheckedChanged);
            // 
            // PesqTodos
            // 
            this.PesqTodos.AutoSize = true;
            this.PesqTodos.Checked = true;
            this.PesqTodos.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold);
            this.PesqTodos.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.PesqTodos.Location = new System.Drawing.Point(852, 9);
            this.PesqTodos.Name = "PesqTodos";
            this.PesqTodos.Size = new System.Drawing.Size(75, 24);
            this.PesqTodos.TabIndex = 10;
            this.PesqTodos.TabStop = true;
            this.PesqTodos.Text = "Todos";
            this.PesqTodos.UseVisualStyleBackColor = true;
            this.PesqTodos.CheckedChanged += new System.EventHandler(this.PesqTodos_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(280, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Gênero";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(414, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(117, 20);
            this.label6.TabIndex = 8;
            this.label6.Text = "Estado Civil";
            // 
            // PesqEstCivil
            // 
            this.PesqEstCivil.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.PesqEstCivil.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.PesqEstCivil.DropDownHeight = 200;
            this.PesqEstCivil.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqEstCivil.FormattingEnabled = true;
            this.PesqEstCivil.IntegralHeight = false;
            this.PesqEstCivil.Items.AddRange(new object[] {
            "Solteiro(a)",
            "Casado(a)",
            "Divorciado(a)",
            "Viúvo(a)",
            "União Estável"});
            this.PesqEstCivil.Location = new System.Drawing.Point(394, 51);
            this.PesqEstCivil.Name = "PesqEstCivil";
            this.PesqEstCivil.Size = new System.Drawing.Size(160, 30);
            this.PesqEstCivil.TabIndex = 7;
            this.PesqEstCivil.TextChanged += new System.EventHandler(this.PesqCod_TextChanged);
            // 
            // PesqGenero
            // 
            this.PesqGenero.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.PesqGenero.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.PesqGenero.DropDownHeight = 200;
            this.PesqGenero.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqGenero.FormattingEnabled = true;
            this.PesqGenero.IntegralHeight = false;
            this.PesqGenero.Items.AddRange(new object[] {
            "Masculino",
            "Feminino",
            "Outros"});
            this.PesqGenero.Location = new System.Drawing.Point(248, 51);
            this.PesqGenero.Name = "PesqGenero";
            this.PesqGenero.Size = new System.Drawing.Size(140, 30);
            this.PesqGenero.TabIndex = 6;
            this.PesqGenero.TextChanged += new System.EventHandler(this.PesqCod_TextChanged);
            // 
            // PesqNasc
            // 
            this.PesqNasc.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqNasc.Location = new System.Drawing.Point(737, 51);
            this.PesqNasc.Name = "PesqNasc";
            this.PesqNasc.Size = new System.Drawing.Size(104, 29);
            this.PesqNasc.TabIndex = 5;
            this.PesqNasc.TabStop = false;
            this.PesqNasc.TextChanged += new System.EventHandler(this.PesqNome_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Location = new System.Drawing.Point(733, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Nascimento";
            // 
            // PesqEndereco
            // 
            this.PesqEndereco.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqEndereco.Location = new System.Drawing.Point(560, 51);
            this.PesqEndereco.Name = "PesqEndereco";
            this.PesqEndereco.Size = new System.Drawing.Size(171, 29);
            this.PesqEndereco.TabIndex = 5;
            this.PesqEndereco.TabStop = false;
            this.PesqEndereco.TextChanged += new System.EventHandler(this.PesqNome_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(556, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Endereços Gerais";
            // 
            // PesqNome
            // 
            this.PesqNome.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqNome.Location = new System.Drawing.Point(71, 51);
            this.PesqNome.Name = "PesqNome";
            this.PesqNome.Size = new System.Drawing.Size(171, 29);
            this.PesqNome.TabIndex = 5;
            this.PesqNome.TabStop = false;
            this.PesqNome.TextChanged += new System.EventHandler(this.PesqNome_TextChanged);
            // 
            // PesqCod
            // 
            this.PesqCod.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.PesqCod.Location = new System.Drawing.Point(6, 51);
            this.PesqCod.Name = "PesqCod";
            this.PesqCod.Size = new System.Drawing.Size(59, 29);
            this.PesqCod.TabIndex = 3;
            this.PesqCod.TabStop = false;
            this.PesqCod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.PesqCod.TextChanged += new System.EventHandler(this.PesqCod_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(2, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Código";
            // 
            // LblTotalLocalizado
            // 
            this.LblTotalLocalizado.AutoSize = true;
            this.LblTotalLocalizado.BackColor = System.Drawing.Color.Transparent;
            this.LblTotalLocalizado.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTotalLocalizado.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.LblTotalLocalizado.Location = new System.Drawing.Point(14, 608);
            this.LblTotalLocalizado.Name = "LblTotalLocalizado";
            this.LblTotalLocalizado.Size = new System.Drawing.Size(162, 20);
            this.LblTotalLocalizado.TabIndex = 4;
            this.LblTotalLocalizado.Text = "Total Localizado:";
            // 
            // LblAtivos
            // 
            this.LblAtivos.AutoSize = true;
            this.LblAtivos.BackColor = System.Drawing.Color.Transparent;
            this.LblAtivos.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblAtivos.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.LblAtivos.Location = new System.Drawing.Point(270, 608);
            this.LblAtivos.Name = "LblAtivos";
            this.LblAtivos.Size = new System.Drawing.Size(72, 20);
            this.LblAtivos.TabIndex = 5;
            this.LblAtivos.Text = "Ativos:";
            // 
            // LblCancelado
            // 
            this.LblCancelado.AutoSize = true;
            this.LblCancelado.BackColor = System.Drawing.Color.Transparent;
            this.LblCancelado.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCancelado.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.LblCancelado.Location = new System.Drawing.Point(522, 608);
            this.LblCancelado.Name = "LblCancelado";
            this.LblCancelado.Size = new System.Drawing.Size(108, 20);
            this.LblCancelado.TabIndex = 5;
            this.LblCancelado.Text = "Cancelados:";
            // 
            // LblAviso
            // 
            this.LblAviso.BackColor = System.Drawing.Color.White;
            this.LblAviso.Font = new System.Drawing.Font("Consolas", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LblAviso.Image = ((System.Drawing.Image)(resources.GetObject("LblAviso.Image")));
            this.LblAviso.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LblAviso.Location = new System.Drawing.Point(2, 131);
            this.LblAviso.Name = "LblAviso";
            this.LblAviso.Padding = new System.Windows.Forms.Padding(30, 0, 60, 0);
            this.LblAviso.Size = new System.Drawing.Size(1298, 458);
            this.LblAviso.TabIndex = 6;
            this.LblAviso.Text = "Nada Encontrado...";
            this.LblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LblAviso.Visible = false;
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.id.DefaultCellStyle = dataGridViewCellStyle3;
            this.id.HeaderText = "N°";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Width = 58;
            // 
            // Foto
            // 
            this.Foto.HeaderText = "Foto";
            this.Foto.Image = ((System.Drawing.Image)(resources.GetObject("Foto.Image")));
            this.Foto.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.Foto.MinimumWidth = 6;
            this.Foto.Name = "Foto";
            this.Foto.ReadOnly = true;
            this.Foto.Width = 55;
            // 
            // nome
            // 
            this.nome.DataPropertyName = "nome";
            this.nome.HeaderText = "Nome Cliente";
            this.nome.MinimumWidth = 6;
            this.nome.Name = "nome";
            this.nome.ReadOnly = true;
            this.nome.Width = 158;
            // 
            // documento
            // 
            this.documento.DataPropertyName = "documento";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.documento.DefaultCellStyle = dataGridViewCellStyle4;
            this.documento.HeaderText = "CPF / CNPJ";
            this.documento.MinimumWidth = 6;
            this.documento.Name = "documento";
            this.documento.ReadOnly = true;
            this.documento.Width = 138;
            // 
            // genero
            // 
            this.genero.DataPropertyName = "genero";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.genero.DefaultCellStyle = dataGridViewCellStyle5;
            this.genero.HeaderText = "Gênero";
            this.genero.MinimumWidth = 6;
            this.genero.Name = "genero";
            this.genero.ReadOnly = true;
            this.genero.Width = 98;
            // 
            // rg
            // 
            this.rg.DataPropertyName = "rg";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.rg.DefaultCellStyle = dataGridViewCellStyle6;
            this.rg.HeaderText = "Rg";
            this.rg.MinimumWidth = 6;
            this.rg.Name = "rg";
            this.rg.ReadOnly = true;
            this.rg.Width = 58;
            // 
            // estado_civil
            // 
            this.estado_civil.DataPropertyName = "estado_civil";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.estado_civil.DefaultCellStyle = dataGridViewCellStyle7;
            this.estado_civil.HeaderText = "Estado Civil";
            this.estado_civil.MinimumWidth = 6;
            this.estado_civil.Name = "estado_civil";
            this.estado_civil.ReadOnly = true;
            this.estado_civil.Width = 158;
            // 
            // nascimento
            // 
            this.nascimento.DataPropertyName = "nascimento";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.nascimento.DefaultCellStyle = dataGridViewCellStyle8;
            this.nascimento.HeaderText = "Nascimento";
            this.nascimento.MinimumWidth = 6;
            this.nascimento.Name = "nascimento";
            this.nascimento.ReadOnly = true;
            this.nascimento.Width = 138;
            // 
            // cep
            // 
            this.cep.DataPropertyName = "cep";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.cep.DefaultCellStyle = dataGridViewCellStyle9;
            this.cep.HeaderText = "CEP";
            this.cep.MinimumWidth = 6;
            this.cep.Name = "cep";
            this.cep.ReadOnly = true;
            this.cep.Width = 68;
            // 
            // endereco
            // 
            this.endereco.DataPropertyName = "endereco";
            this.endereco.HeaderText = "Endereço";
            this.endereco.MinimumWidth = 6;
            this.endereco.Name = "endereco";
            this.endereco.ReadOnly = true;
            this.endereco.Width = 118;
            // 
            // bairro
            // 
            this.bairro.DataPropertyName = "bairro";
            this.bairro.HeaderText = "Bairro";
            this.bairro.MinimumWidth = 6;
            this.bairro.Name = "bairro";
            this.bairro.ReadOnly = true;
            this.bairro.Width = 98;
            // 
            // numero
            // 
            this.numero.DataPropertyName = "numero";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.numero.DefaultCellStyle = dataGridViewCellStyle10;
            this.numero.HeaderText = "Número";
            this.numero.MinimumWidth = 6;
            this.numero.Name = "numero";
            this.numero.ReadOnly = true;
            this.numero.Width = 98;
            // 
            // estado
            // 
            this.estado.DataPropertyName = "estado";
            this.estado.HeaderText = "Estado";
            this.estado.MinimumWidth = 6;
            this.estado.Name = "estado";
            this.estado.ReadOnly = true;
            this.estado.Width = 98;
            // 
            // cidade
            // 
            this.cidade.DataPropertyName = "cidade";
            this.cidade.HeaderText = "Cidade";
            this.cidade.MinimumWidth = 6;
            this.cidade.Name = "cidade";
            this.cidade.ReadOnly = true;
            this.cidade.Width = 98;
            // 
            // celular
            // 
            this.celular.DataPropertyName = "celular";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.celular.DefaultCellStyle = dataGridViewCellStyle11;
            this.celular.HeaderText = "Celular";
            this.celular.MinimumWidth = 6;
            this.celular.Name = "celular";
            this.celular.ReadOnly = true;
            this.celular.Width = 108;
            // 
            // email
            // 
            this.email.DataPropertyName = "email";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.email.DefaultCellStyle = dataGridViewCellStyle12;
            this.email.HeaderText = "E-mail";
            this.email.MinimumWidth = 6;
            this.email.Name = "email";
            this.email.ReadOnly = true;
            this.email.Width = 98;
            // 
            // observacao
            // 
            this.observacao.DataPropertyName = "observacao";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.observacao.DefaultCellStyle = dataGridViewCellStyle13;
            this.observacao.HeaderText = "Observação";
            this.observacao.MinimumWidth = 6;
            this.observacao.Name = "observacao";
            this.observacao.ReadOnly = true;
            this.observacao.Width = 138;
            // 
            // situacao
            // 
            this.situacao.DataPropertyName = "situacao";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.situacao.DefaultCellStyle = dataGridViewCellStyle14;
            this.situacao.HeaderText = "Situação";
            this.situacao.MinimumWidth = 6;
            this.situacao.Name = "situacao";
            this.situacao.ReadOnly = true;
            this.situacao.Width = 118;
            // 
            // FrmMenuClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ProjetoCadastroCliente.Properties.Resources.Captura_de_tela_2026_01_31_132337;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1322, 673);
            this.Controls.Add(this.LblAviso);
            this.Controls.Add(this.LblCancelado);
            this.Controls.Add(this.LblAtivos);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgLista);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.LblTotalLocalizado);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Consolas", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMenuClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Clientes C#";
            this.Load += new System.EventHandler(this.FrmMenuClientes_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgLista)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BtAdd;
        private System.Windows.Forms.Button btFicha;
        private System.Windows.Forms.Button btPdf;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.DataGridView dgLista;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.TextBox PesqCod;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox PesqNome;
        private System.Windows.Forms.Label LblTotalLocalizado;
        private System.Windows.Forms.ComboBox PesqEstCivil;
        private System.Windows.Forms.ComboBox PesqGenero;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox PesqEndereco;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox PesqNasc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton PesqCancelado;
        private System.Windows.Forms.RadioButton PesqAtivo;
        private System.Windows.Forms.RadioButton PesqTodos;
        private System.Windows.Forms.Label LblAtivos;
        private System.Windows.Forms.Label LblCancelado;
        private System.Windows.Forms.Label LblAviso;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewImageColumn Foto;
        private System.Windows.Forms.DataGridViewTextBoxColumn nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn documento;
        private System.Windows.Forms.DataGridViewTextBoxColumn genero;
        private System.Windows.Forms.DataGridViewTextBoxColumn rg;
        private System.Windows.Forms.DataGridViewTextBoxColumn estado_civil;
        private System.Windows.Forms.DataGridViewTextBoxColumn nascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn cep;
        private System.Windows.Forms.DataGridViewTextBoxColumn endereco;
        private System.Windows.Forms.DataGridViewTextBoxColumn bairro;
        private System.Windows.Forms.DataGridViewTextBoxColumn numero;
        private System.Windows.Forms.DataGridViewTextBoxColumn estado;
        private System.Windows.Forms.DataGridViewTextBoxColumn cidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn celular;
        private System.Windows.Forms.DataGridViewTextBoxColumn email;
        private System.Windows.Forms.DataGridViewTextBoxColumn observacao;
        private System.Windows.Forms.DataGridViewTextBoxColumn situacao;
    }
}