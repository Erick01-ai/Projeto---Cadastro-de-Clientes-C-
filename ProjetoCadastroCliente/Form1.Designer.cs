namespace ProjetoCadastroCliente
{
    partial class FormCadCliente
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCadCliente));
            this.label1 = new System.Windows.Forms.Label();
            this.TextNome = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TextId = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.TextNum = new System.Windows.Forms.TextBox();
            this.TextEmail = new System.Windows.Forms.TextBox();
            this.TextObs = new System.Windows.Forms.TextBox();
            this.OpMasc = new System.Windows.Forms.RadioButton();
            this.OpFem = new System.Windows.Forms.RadioButton();
            this.OpOutros = new System.Windows.Forms.RadioButton();
            this.CkSituacao = new System.Windows.Forms.CheckBox();
            this.TextCell = new System.Windows.Forms.MaskedTextBox();
            this.TextRg = new System.Windows.Forms.MaskedTextBox();
            this.TextCep = new System.Windows.Forms.MaskedTextBox();
            this.TextDoc = new System.Windows.Forms.MaskedTextBox();
            this.TextNasc = new System.Windows.Forms.MaskedTextBox();
            this.OpCpf = new System.Windows.Forms.RadioButton();
            this.OpCnpj = new System.Windows.Forms.RadioButton();
            this.BoxGenero = new System.Windows.Forms.GroupBox();
            this.TextEstado = new System.Windows.Forms.ComboBox();
            this.TextEstCivil = new System.Windows.Forms.ComboBox();
            this.TextCidade = new System.Windows.Forms.ComboBox();
            this.TextEndereco = new System.Windows.Forms.ComboBox();
            this.TextBairro = new System.Windows.Forms.ComboBox();
            this.ImgCliente = new System.Windows.Forms.PictureBox();
            this.BtAddFoto = new System.Windows.Forms.Button();
            this.BtRemoveFoto = new System.Windows.Forms.Button();
            this.BtFechar = new System.Windows.Forms.Button();
            this.BtNovo = new System.Windows.Forms.Button();
            this.BtSalvar = new System.Windows.Forms.Button();
            this.LblAviso = new System.Windows.Forms.Label();
            this.BoxGenero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImgCliente)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(189, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nome Cliente";
            // 
            // TextNome
            // 
            this.TextNome.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextNome.Location = new System.Drawing.Point(193, 80);
            this.TextNome.Name = "TextNome";
            this.TextNome.Size = new System.Drawing.Size(427, 22);
            this.TextNome.TabIndex = 0;
            this.TextNome.TextChanged += new System.EventHandler(this.TextNome_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(622, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Código";
            // 
            // TextId
            // 
            this.TextId.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextId.Location = new System.Drawing.Point(626, 80);
            this.TextId.Name = "TextId";
            this.TextId.ReadOnly = true;
            this.TextId.Size = new System.Drawing.Size(148, 22);
            this.TextId.TabIndex = 1;
            this.TextId.TabStop = false;
            this.TextId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label5.Location = new System.Drawing.Point(394, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "RG";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label6.Location = new System.Drawing.Point(190, 187);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(117, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Estado Civil";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label7.Location = new System.Drawing.Point(189, 115);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Data Nascimento";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label8.Location = new System.Drawing.Point(584, 293);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "CEP";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label9.Location = new System.Drawing.Point(390, 354);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(27, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "N°";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label10.Location = new System.Drawing.Point(36, 354);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(81, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Endereço";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label11.Location = new System.Drawing.Point(36, 404);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(63, 20);
            this.label11.TabIndex = 0;
            this.label11.Text = "Bairro";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label12.Location = new System.Drawing.Point(383, 293);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(63, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "Cidade";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label13.Location = new System.Drawing.Point(189, 293);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(63, 20);
            this.label13.TabIndex = 0;
            this.label13.Text = "Estado";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label14.Location = new System.Drawing.Point(29, 293);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(72, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "Celular";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label15.Location = new System.Drawing.Point(36, 466);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(63, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "E-mail";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label16.Location = new System.Drawing.Point(36, 534);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(108, 20);
            this.label16.TabIndex = 0;
            this.label16.Text = "Observações";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label17.Location = new System.Drawing.Point(36, 652);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(171, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "Situação Cadastral";
            // 
            // TextNum
            // 
            this.TextNum.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextNum.Location = new System.Drawing.Point(390, 379);
            this.TextNum.Name = "TextNum";
            this.TextNum.Size = new System.Drawing.Size(96, 22);
            this.TextNum.TabIndex = 12;
            // 
            // TextEmail
            // 
            this.TextEmail.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextEmail.Location = new System.Drawing.Point(40, 489);
            this.TextEmail.Name = "TextEmail";
            this.TextEmail.Size = new System.Drawing.Size(384, 22);
            this.TextEmail.TabIndex = 14;
            // 
            // TextObs
            // 
            this.TextObs.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextObs.Location = new System.Drawing.Point(36, 557);
            this.TextObs.Multiline = true;
            this.TextObs.Name = "TextObs";
            this.TextObs.Size = new System.Drawing.Size(845, 77);
            this.TextObs.TabIndex = 15;
            // 
            // OpMasc
            // 
            this.OpMasc.AutoSize = true;
            this.OpMasc.BackColor = System.Drawing.Color.Transparent;
            this.OpMasc.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpMasc.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.OpMasc.Location = new System.Drawing.Point(16, 20);
            this.OpMasc.Name = "OpMasc";
            this.OpMasc.Size = new System.Drawing.Size(111, 24);
            this.OpMasc.TabIndex = 0;
            this.OpMasc.TabStop = true;
            this.OpMasc.Text = "Masculino";
            this.OpMasc.UseVisualStyleBackColor = false;
            this.OpMasc.CheckedChanged += new System.EventHandler(this.OpMasc_CheckedChanged);
            // 
            // OpFem
            // 
            this.OpFem.AutoSize = true;
            this.OpFem.BackColor = System.Drawing.Color.Transparent;
            this.OpFem.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpFem.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.OpFem.Location = new System.Drawing.Point(148, 18);
            this.OpFem.Name = "OpFem";
            this.OpFem.Size = new System.Drawing.Size(102, 24);
            this.OpFem.TabIndex = 2;
            this.OpFem.Text = "Feminino";
            this.OpFem.UseVisualStyleBackColor = false;
            this.OpFem.CheckedChanged += new System.EventHandler(this.OpFem_CheckedChanged);
            // 
            // OpOutros
            // 
            this.OpOutros.AutoSize = true;
            this.OpOutros.BackColor = System.Drawing.Color.Transparent;
            this.OpOutros.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpOutros.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.OpOutros.Location = new System.Drawing.Point(272, 18);
            this.OpOutros.Name = "OpOutros";
            this.OpOutros.Size = new System.Drawing.Size(84, 24);
            this.OpOutros.TabIndex = 2;
            this.OpOutros.Text = "Outros";
            this.OpOutros.UseVisualStyleBackColor = false;
            this.OpOutros.CheckedChanged += new System.EventHandler(this.OpOutros_CheckedChanged);
            // 
            // CkSituacao
            // 
            this.CkSituacao.AutoSize = true;
            this.CkSituacao.BackColor = System.Drawing.Color.Transparent;
            this.CkSituacao.Checked = true;
            this.CkSituacao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CkSituacao.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CkSituacao.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.CkSituacao.Location = new System.Drawing.Point(236, 652);
            this.CkSituacao.Name = "CkSituacao";
            this.CkSituacao.Size = new System.Drawing.Size(76, 24);
            this.CkSituacao.TabIndex = 3;
            this.CkSituacao.TabStop = false;
            this.CkSituacao.Text = "Ativo";
            this.CkSituacao.UseVisualStyleBackColor = false;
            // 
            // TextCell
            // 
            this.TextCell.BeepOnError = true;
            this.TextCell.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextCell.Location = new System.Drawing.Point(33, 316);
            this.TextCell.Mask = "(00)00000-0000";
            this.TextCell.Name = "TextCell";
            this.TextCell.Size = new System.Drawing.Size(143, 22);
            this.TextCell.TabIndex = 7;
            // 
            // TextRg
            // 
            this.TextRg.BeepOnError = true;
            this.TextRg.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextRg.Location = new System.Drawing.Point(387, 138);
            this.TextRg.Mask = "00,000,000-0";
            this.TextRg.Name = "TextRg";
            this.TextRg.Size = new System.Drawing.Size(143, 22);
            this.TextRg.TabIndex = 2;
            // 
            // TextCep
            // 
            this.TextCep.BeepOnError = true;
            this.TextCep.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextCep.Location = new System.Drawing.Point(591, 316);
            this.TextCep.Mask = "00000-000";
            this.TextCep.Name = "TextCep";
            this.TextCep.Size = new System.Drawing.Size(143, 22);
            this.TextCep.TabIndex = 10;
            this.TextCep.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.TextCep.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.TextCep_MaskInputRejected);
            this.TextCep.Validating += new System.ComponentModel.CancelEventHandler(this.TextCep_Validating);
            // 
            // TextDoc
            // 
            this.TextDoc.BeepOnError = true;
            this.TextDoc.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextDoc.Location = new System.Drawing.Point(348, 210);
            this.TextDoc.Name = "TextDoc";
            this.TextDoc.Size = new System.Drawing.Size(143, 22);
            this.TextDoc.TabIndex = 6;
            this.TextDoc.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.TextDoc.Validating += new System.ComponentModel.CancelEventHandler(this.TextDoc_Validating);
            // 
            // TextNasc
            // 
            this.TextNasc.BeepOnError = true;
            this.TextNasc.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextNasc.Location = new System.Drawing.Point(193, 135);
            this.TextNasc.Mask = "00/00/0000";
            this.TextNasc.Name = "TextNasc";
            this.TextNasc.Size = new System.Drawing.Size(118, 22);
            this.TextNasc.TabIndex = 1;
            this.TextNasc.Validating += new System.ComponentModel.CancelEventHandler(this.TextNasc_Validating);
            // 
            // OpCpf
            // 
            this.OpCpf.AutoSize = true;
            this.OpCpf.BackColor = System.Drawing.Color.Transparent;
            this.OpCpf.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpCpf.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.OpCpf.Location = new System.Drawing.Point(348, 182);
            this.OpCpf.Name = "OpCpf";
            this.OpCpf.Size = new System.Drawing.Size(57, 24);
            this.OpCpf.TabIndex = 5;
            this.OpCpf.TabStop = true;
            this.OpCpf.Text = "CPF";
            this.OpCpf.UseVisualStyleBackColor = false;
            this.OpCpf.CheckedChanged += new System.EventHandler(this.OpCpf_CheckedChanged);
            // 
            // OpCnpj
            // 
            this.OpCnpj.AutoSize = true;
            this.OpCnpj.BackColor = System.Drawing.Color.Transparent;
            this.OpCnpj.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpCnpj.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.OpCnpj.Location = new System.Drawing.Point(415, 180);
            this.OpCnpj.Name = "OpCnpj";
            this.OpCnpj.Size = new System.Drawing.Size(66, 24);
            this.OpCnpj.TabIndex = 2;
            this.OpCnpj.Text = "CNPJ";
            this.OpCnpj.UseVisualStyleBackColor = false;
            this.OpCnpj.CheckedChanged += new System.EventHandler(this.OpCnpj_CheckedChanged);
            // 
            // BoxGenero
            // 
            this.BoxGenero.BackColor = System.Drawing.Color.Transparent;
            this.BoxGenero.Controls.Add(this.OpMasc);
            this.BoxGenero.Controls.Add(this.OpFem);
            this.BoxGenero.Controls.Add(this.OpOutros);
            this.BoxGenero.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoxGenero.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BoxGenero.Location = new System.Drawing.Point(558, 115);
            this.BoxGenero.Name = "BoxGenero";
            this.BoxGenero.Size = new System.Drawing.Size(375, 54);
            this.BoxGenero.TabIndex = 3;
            this.BoxGenero.TabStop = false;
            this.BoxGenero.Text = "Gênero";
            // 
            // TextEstado
            // 
            this.TextEstado.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TextEstado.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.TextEstado.DropDownHeight = 200;
            this.TextEstado.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextEstado.FormattingEnabled = true;
            this.TextEstado.IntegralHeight = false;
            this.TextEstado.Items.AddRange(new object[] {
            "Acre (AC)",
            "Alagoas (AL)",
            "Amapá (AP)",
            "Amazonas (AM)",
            "Bahia (BA)",
            "Ceará (CE)",
            "Distrito Federal (DF)",
            "Espírito Santo (ES)",
            "Goiás (GO)",
            "Maranhão (MA)",
            "Mato Grosso (MT)",
            "Mato Grosso do Sul (MS)",
            "Minas Gerais (MG)",
            "Pará (PA)",
            "Paraíba (PB)",
            "Paraná (PR)",
            "Pernambuco (PE)",
            "Piauí (PI)",
            "Rio de Janeiro (RJ)",
            "Rio Grande do Norte (RN)",
            "Rio Grande do Sul (RS)",
            "Rondônia (RO)",
            "Roraima (RR)",
            "Santa Catarina (SC)",
            "São Paulo (SP)",
            "Sergipe (SE)",
            "Tocantins (TO)"});
            this.TextEstado.Location = new System.Drawing.Point(183, 316);
            this.TextEstado.Name = "TextEstado";
            this.TextEstado.Size = new System.Drawing.Size(187, 24);
            this.TextEstado.TabIndex = 8;
            this.TextEstado.Validating += new System.ComponentModel.CancelEventHandler(this.TextEstado_Validating);
            // 
            // TextEstCivil
            // 
            this.TextEstCivil.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TextEstCivil.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.TextEstCivil.DropDownHeight = 200;
            this.TextEstCivil.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextEstCivil.FormattingEnabled = true;
            this.TextEstCivil.IntegralHeight = false;
            this.TextEstCivil.Items.AddRange(new object[] {
            "Solteiro(a)",
            "Casado(a)",
            "Divorciado(a)",
            "Viúvo(a)",
            "União Estável"});
            this.TextEstCivil.Location = new System.Drawing.Point(193, 208);
            this.TextEstCivil.Name = "TextEstCivil";
            this.TextEstCivil.Size = new System.Drawing.Size(140, 24);
            this.TextEstCivil.TabIndex = 4;
            this.TextEstCivil.Validating += new System.ComponentModel.CancelEventHandler(this.TextEstCivil_Validating);
            // 
            // TextCidade
            // 
            this.TextCidade.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TextCidade.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.TextCidade.DropDownHeight = 200;
            this.TextCidade.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextCidade.FormattingEnabled = true;
            this.TextCidade.IntegralHeight = false;
            this.TextCidade.Location = new System.Drawing.Point(376, 316);
            this.TextCidade.Name = "TextCidade";
            this.TextCidade.Size = new System.Drawing.Size(187, 24);
            this.TextCidade.TabIndex = 9;
            // 
            // TextEndereco
            // 
            this.TextEndereco.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TextEndereco.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.TextEndereco.DisplayMember = "endereco";
            this.TextEndereco.DropDownHeight = 200;
            this.TextEndereco.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextEndereco.FormattingEnabled = true;
            this.TextEndereco.IntegralHeight = false;
            this.TextEndereco.Location = new System.Drawing.Point(40, 377);
            this.TextEndereco.Name = "TextEndereco";
            this.TextEndereco.Size = new System.Drawing.Size(344, 24);
            this.TextEndereco.TabIndex = 11;
            // 
            // TextBairro
            // 
            this.TextBairro.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TextBairro.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.TextBairro.DropDownHeight = 200;
            this.TextBairro.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.TextBairro.FormattingEnabled = true;
            this.TextBairro.IntegralHeight = false;
            this.TextBairro.Location = new System.Drawing.Point(40, 427);
            this.TextBairro.Name = "TextBairro";
            this.TextBairro.Size = new System.Drawing.Size(344, 24);
            this.TextBairro.TabIndex = 13;
            // 
            // ImgCliente
            // 
            this.ImgCliente.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ImgCliente.Image = global::ProjetoCadastroCliente.Properties.Resources._2avatar_2092113_1280;
            this.ImgCliente.Location = new System.Drawing.Point(36, 51);
            this.ImgCliente.Name = "ImgCliente";
            this.ImgCliente.Size = new System.Drawing.Size(140, 176);
            this.ImgCliente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ImgCliente.TabIndex = 7;
            this.ImgCliente.TabStop = false;
            this.ImgCliente.Click += new System.EventHandler(this.ImgCliente_Click);
            // 
            // BtAddFoto
            // 
            this.BtAddFoto.BackColor = System.Drawing.Color.Coral;
            this.BtAddFoto.FlatAppearance.BorderSize = 0;
            this.BtAddFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtAddFoto.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtAddFoto.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtAddFoto.Image = ((System.Drawing.Image)(resources.GetObject("BtAddFoto.Image")));
            this.BtAddFoto.Location = new System.Drawing.Point(33, 233);
            this.BtAddFoto.Name = "BtAddFoto";
            this.BtAddFoto.Size = new System.Drawing.Size(111, 32);
            this.BtAddFoto.TabIndex = 8;
            this.BtAddFoto.TabStop = false;
            this.BtAddFoto.Text = "Imagem";
            this.BtAddFoto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtAddFoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtAddFoto.UseVisualStyleBackColor = false;
            this.BtAddFoto.Click += new System.EventHandler(this.BtAddFoto_Click);
            // 
            // BtRemoveFoto
            // 
            this.BtRemoveFoto.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.BtRemoveFoto.FlatAppearance.BorderSize = 0;
            this.BtRemoveFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtRemoveFoto.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtRemoveFoto.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtRemoveFoto.Image = ((System.Drawing.Image)(resources.GetObject("BtRemoveFoto.Image")));
            this.BtRemoveFoto.Location = new System.Drawing.Point(150, 232);
            this.BtRemoveFoto.Name = "BtRemoveFoto";
            this.BtRemoveFoto.Size = new System.Drawing.Size(37, 32);
            this.BtRemoveFoto.TabIndex = 8;
            this.BtRemoveFoto.TabStop = false;
            this.BtRemoveFoto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtRemoveFoto.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtRemoveFoto.UseVisualStyleBackColor = false;
            this.BtRemoveFoto.Click += new System.EventHandler(this.BtRemoveFoto_Click);
            // 
            // BtFechar
            // 
            this.BtFechar.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.BtFechar.FlatAppearance.BorderSize = 0;
            this.BtFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtFechar.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtFechar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtFechar.Location = new System.Drawing.Point(33, 710);
            this.BtFechar.Name = "BtFechar";
            this.BtFechar.Size = new System.Drawing.Size(111, 39);
            this.BtFechar.TabIndex = 8;
            this.BtFechar.TabStop = false;
            this.BtFechar.Text = "Fechar";
            this.BtFechar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtFechar.UseVisualStyleBackColor = false;
            this.BtFechar.Click += new System.EventHandler(this.BtFechar_Click);
            // 
            // BtNovo
            // 
            this.BtNovo.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.BtNovo.FlatAppearance.BorderSize = 0;
            this.BtNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtNovo.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtNovo.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtNovo.Image = ((System.Drawing.Image)(resources.GetObject("BtNovo.Image")));
            this.BtNovo.Location = new System.Drawing.Point(159, 710);
            this.BtNovo.Name = "BtNovo";
            this.BtNovo.Size = new System.Drawing.Size(125, 39);
            this.BtNovo.TabIndex = 8;
            this.BtNovo.TabStop = false;
            this.BtNovo.Text = "Novo";
            this.BtNovo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtNovo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtNovo.UseVisualStyleBackColor = false;
            this.BtNovo.Click += new System.EventHandler(this.BtNovo_Click);
            // 
            // BtSalvar
            // 
            this.BtSalvar.BackColor = System.Drawing.Color.SeaGreen;
            this.BtSalvar.FlatAppearance.BorderSize = 0;
            this.BtSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtSalvar.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtSalvar.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtSalvar.Image = ((System.Drawing.Image)(resources.GetObject("BtSalvar.Image")));
            this.BtSalvar.Location = new System.Drawing.Point(770, 710);
            this.BtSalvar.Name = "BtSalvar";
            this.BtSalvar.Size = new System.Drawing.Size(144, 39);
            this.BtSalvar.TabIndex = 16;
            this.BtSalvar.Text = "Salvar";
            this.BtSalvar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtSalvar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtSalvar.UseVisualStyleBackColor = false;
            this.BtSalvar.Click += new System.EventHandler(this.BtSalvar_Click);
            // 
            // LblAviso
            // 
            this.LblAviso.AutoSize = true;
            this.LblAviso.BackColor = System.Drawing.Color.Transparent;
            this.LblAviso.Font = new System.Drawing.Font("Consolas", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.LblAviso.Location = new System.Drawing.Point(587, 341);
            this.LblAviso.Name = "LblAviso";
            this.LblAviso.Size = new System.Drawing.Size(171, 20);
            this.LblAviso.TabIndex = 0;
            this.LblAviso.Text = "Consultando CEP...";
            this.LblAviso.Visible = false;
            // 
            // FormCadCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImage = global::ProjetoCadastroCliente.Properties.Resources.Captura_de_tela_2026_01_31_132337;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1003, 781);
            this.Controls.Add(this.BtRemoveFoto);
            this.Controls.Add(this.BtSalvar);
            this.Controls.Add(this.BtNovo);
            this.Controls.Add(this.BtFechar);
            this.Controls.Add(this.BtAddFoto);
            this.Controls.Add(this.ImgCliente);
            this.Controls.Add(this.TextEstCivil);
            this.Controls.Add(this.TextBairro);
            this.Controls.Add(this.TextEndereco);
            this.Controls.Add(this.TextCidade);
            this.Controls.Add(this.TextEstado);
            this.Controls.Add(this.TextCep);
            this.Controls.Add(this.TextDoc);
            this.Controls.Add(this.TextNasc);
            this.Controls.Add(this.TextRg);
            this.Controls.Add(this.TextCell);
            this.Controls.Add(this.CkSituacao);
            this.Controls.Add(this.OpCnpj);
            this.Controls.Add(this.OpCpf);
            this.Controls.Add(this.TextNum);
            this.Controls.Add(this.TextId);
            this.Controls.Add(this.TextObs);
            this.Controls.Add(this.TextEmail);
            this.Controls.Add(this.TextNome);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LblAviso);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BoxGenero);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCadCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Cliente";
            this.Load += new System.EventHandler(this.FormCadCliente_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormCadCliente_KeyDown);
            this.BoxGenero.ResumeLayout(false);
            this.BoxGenero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImgCliente)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TextNome;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox TextNum;
        private System.Windows.Forms.TextBox TextEmail;
        private System.Windows.Forms.TextBox TextObs;
        private System.Windows.Forms.RadioButton OpMasc;
        private System.Windows.Forms.RadioButton OpFem;
        private System.Windows.Forms.RadioButton OpOutros;
        private System.Windows.Forms.CheckBox CkSituacao;
        private System.Windows.Forms.MaskedTextBox TextCell;
        private System.Windows.Forms.MaskedTextBox TextRg;
        private System.Windows.Forms.MaskedTextBox TextCep;
        private System.Windows.Forms.MaskedTextBox TextDoc;
        private System.Windows.Forms.MaskedTextBox TextNasc;
        private System.Windows.Forms.RadioButton OpCpf;
        private System.Windows.Forms.RadioButton OpCnpj;
        private System.Windows.Forms.GroupBox BoxGenero;
        private System.Windows.Forms.ComboBox TextEstado;
        private System.Windows.Forms.ComboBox TextEstCivil;
        private System.Windows.Forms.ComboBox TextCidade;
        private System.Windows.Forms.ComboBox TextEndereco;
        private System.Windows.Forms.ComboBox TextBairro;
        private System.Windows.Forms.PictureBox ImgCliente;
        private System.Windows.Forms.Button BtAddFoto;
        private System.Windows.Forms.Button BtRemoveFoto;
        private System.Windows.Forms.Button BtFechar;
        private System.Windows.Forms.Button BtNovo;
        private System.Windows.Forms.Button BtSalvar;
        public System.Windows.Forms.TextBox TextId;
        private System.Windows.Forms.Label LblAviso;
    }
}

