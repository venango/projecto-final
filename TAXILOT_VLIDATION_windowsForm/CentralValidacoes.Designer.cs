namespace TAXILOT_VLIDATION_windowsForm
{
    partial class CentralValidacoes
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
            this.components = new System.ComponentModel.Container();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblUsuarioLogado = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlSerial = new Guna.UI2.WinForms.Guna2Panel();
            this.lblBaudRate = new System.Windows.Forms.Label();
            this.lblPortaCOM = new System.Windows.Forms.Label();
            this.lblSerialTitle = new System.Windows.Forms.Label();
            this.btnConectar = new Guna.UI2.WinForms.Guna2Button();
            this.cmbBaudRate = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbPortas = new Guna.UI2.WinForms.Guna2ComboBox();
            this.pnlSimulacao = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTarifa = new System.Windows.Forms.Label();
            this.lblUidCartao = new System.Windows.Forms.Label();
            this.lblSimuTitle = new System.Windows.Forms.Label();
            this.btnSimular = new Guna.UI2.WinForms.Guna2Button();
            this.txtTarifa = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtUid = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlStatus = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatusDetail = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.btnHistorico = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSerial.SuspendLayout();
            this.pnlSimulacao.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockForm = true;
            this.guna2DragControl1.TargetControl = this;
            this.guna2DragControl1.TransparentWhileDrag = true;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(25, 20);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(243, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Central de Validações";
            // 
            // lblUsuarioLogado
            // 
            this.lblUsuarioLogado.AutoSize = true;
            this.lblUsuarioLogado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuarioLogado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblUsuarioLogado.Location = new System.Drawing.Point(27, 50);
            this.lblUsuarioLogado.Name = "lblUsuarioLogado";
            this.lblUsuarioLogado.Size = new System.Drawing.Size(124, 15);
            this.lblUsuarioLogado.TabIndex = 1;
            this.lblUsuarioLogado.Text = "Sessão: João (Motorista)";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BorderRadius = 4;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnClose.HoverState.IconColor = System.Drawing.Color.White;
            this.btnClose.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.btnClose.Location = new System.Drawing.Point(835, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(33, 29);
            this.btnClose.TabIndex = 2;
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.BorderRadius = 4;
            this.btnMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.FillColor = System.Drawing.Color.Transparent;
            this.btnMinimize.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.btnMinimize.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.btnMinimize.Location = new System.Drawing.Point(796, 12);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(33, 29);
            this.btnMinimize.TabIndex = 3;
            // 
            // pnlSerial
            // 
            this.pnlSerial.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlSerial.BorderRadius = 8;
            this.pnlSerial.BorderThickness = 1;
            this.pnlSerial.Controls.Add(this.lblBaudRate);
            this.pnlSerial.Controls.Add(this.lblPortaCOM);
            this.pnlSerial.Controls.Add(this.lblSerialTitle);
            this.pnlSerial.Controls.Add(this.btnConectar);
            this.pnlSerial.Controls.Add(this.cmbBaudRate);
            this.pnlSerial.Controls.Add(this.cmbPortas);
            this.pnlSerial.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlSerial.Location = new System.Drawing.Point(30, 80);
            this.pnlSerial.Name = "pnlSerial";
            this.pnlSerial.Size = new System.Drawing.Size(250, 205);
            this.pnlSerial.TabIndex = 4;
            // 
            // lblBaudRate
            // 
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.BackColor = System.Drawing.Color.Transparent;
            this.lblBaudRate.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaudRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblBaudRate.Location = new System.Drawing.Point(12, 102);
            this.lblBaudRate.Name = "lblBaudRate";
            this.lblBaudRate.Size = new System.Drawing.Size(61, 13);
            this.lblBaudRate.TabIndex = 5;
            this.lblBaudRate.Text = "Baud Rate:";
            // 
            // lblPortaCOM
            // 
            this.lblPortaCOM.AutoSize = true;
            this.lblPortaCOM.BackColor = System.Drawing.Color.Transparent;
            this.lblPortaCOM.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPortaCOM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblPortaCOM.Location = new System.Drawing.Point(12, 44);
            this.lblPortaCOM.Name = "lblPortaCOM";
            this.lblPortaCOM.Size = new System.Drawing.Size(65, 13);
            this.lblPortaCOM.TabIndex = 4;
            this.lblPortaCOM.Text = "Porta COM:";
            // 
            // lblSerialTitle
            // 
            this.lblSerialTitle.AutoSize = true;
            this.lblSerialTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSerialTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSerialTitle.ForeColor = System.Drawing.Color.White;
            this.lblSerialTitle.Location = new System.Drawing.Point(12, 12);
            this.lblSerialTitle.Name = "lblSerialTitle";
            this.lblSerialTitle.Size = new System.Drawing.Size(155, 19);
            this.lblSerialTitle.TabIndex = 3;
            this.lblSerialTitle.Text = "Conexão Modem GSM";
            // 
            // btnConectar
            // 
            this.btnConectar.Animated = true;
            this.btnConectar.BorderRadius = 6;
            this.btnConectar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConectar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnConectar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnConectar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnConectar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnConectar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnConectar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(15, 155);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(220, 36);
            this.btnConectar.TabIndex = 2;
            this.btnConectar.Text = "LIGAR PORTA";
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.BackColor = System.Drawing.Color.Transparent;
            this.cmbBaudRate.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.cmbBaudRate.BorderRadius = 5;
            this.cmbBaudRate.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaudRate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.cmbBaudRate.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbBaudRate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbBaudRate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBaudRate.ForeColor = System.Drawing.Color.White;
            this.cmbBaudRate.ItemHeight = 24;
            this.cmbBaudRate.Location = new System.Drawing.Point(15, 118);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(220, 30);
            this.cmbBaudRate.TabIndex = 1;
            // 
            // cmbPortas
            // 
            this.cmbPortas.BackColor = System.Drawing.Color.Transparent;
            this.cmbPortas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.cmbPortas.BorderRadius = 5;
            this.cmbPortas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPortas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPortas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.cmbPortas.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbPortas.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbPortas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPortas.ForeColor = System.Drawing.Color.White;
            this.cmbPortas.ItemHeight = 24;
            this.cmbPortas.Location = new System.Drawing.Point(15, 60);
            this.cmbPortas.Name = "cmbPortas";
            this.cmbPortas.Size = new System.Drawing.Size(220, 30);
            this.cmbPortas.TabIndex = 0;
            this.cmbPortas.Click += new System.EventHandler(this.cmbPortas_Click);
            // 
            // pnlSimulacao
            // 
            this.pnlSimulacao.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlSimulacao.BorderRadius = 8;
            this.pnlSimulacao.BorderThickness = 1;
            this.pnlSimulacao.Controls.Add(this.lblTarifa);
            this.pnlSimulacao.Controls.Add(this.lblUidCartao);
            this.pnlSimulacao.Controls.Add(this.lblSimuTitle);
            this.pnlSimulacao.Controls.Add(this.btnSimular);
            this.pnlSimulacao.Controls.Add(this.txtTarifa);
            this.pnlSimulacao.Controls.Add(this.txtUid);
            this.pnlSimulacao.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlSimulacao.Location = new System.Drawing.Point(30, 295);
            this.pnlSimulacao.Name = "pnlSimulacao";
            this.pnlSimulacao.Size = new System.Drawing.Size(250, 205);
            this.pnlSimulacao.TabIndex = 5;
            // 
            // lblTarifa
            // 
            this.lblTarifa.AutoSize = true;
            this.lblTarifa.BackColor = System.Drawing.Color.Transparent;
            this.lblTarifa.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTarifa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblTarifa.Location = new System.Drawing.Point(124, 44);
            this.lblTarifa.Name = "lblTarifa";
            this.lblTarifa.Size = new System.Drawing.Size(37, 13);
            this.lblTarifa.TabIndex = 6;
            this.lblTarifa.Text = "Tarifa:";
            // 
            // lblUidCartao
            // 
            this.lblUidCartao.AutoSize = true;
            this.lblUidCartao.BackColor = System.Drawing.Color.Transparent;
            this.lblUidCartao.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUidCartao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblUidCartao.Location = new System.Drawing.Point(12, 44);
            this.lblUidCartao.Name = "lblUidCartao";
            this.lblUidCartao.Size = new System.Drawing.Size(29, 13);
            this.lblUidCartao.TabIndex = 5;
            this.lblUidCartao.Text = "UID:";
            // 
            // lblSimuTitle
            // 
            this.lblSimuTitle.AutoSize = true;
            this.lblSimuTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSimuTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSimuTitle.ForeColor = System.Drawing.Color.White;
            this.lblSimuTitle.Location = new System.Drawing.Point(12, 12);
            this.lblSimuTitle.Name = "lblSimuTitle";
            this.lblSimuTitle.Size = new System.Drawing.Size(129, 19);
            this.lblSimuTitle.TabIndex = 3;
            this.lblSimuTitle.Text = "Simulação Manual";
            // 
            // btnSimular
            // 
            this.btnSimular.Animated = true;
            this.btnSimular.BorderRadius = 6;
            this.btnSimular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimular.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSimular.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSimular.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSimular.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSimular.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnSimular.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSimular.ForeColor = System.Drawing.Color.White;
            this.btnSimular.Location = new System.Drawing.Point(15, 120);
            this.btnSimular.Name = "btnSimular";
            this.btnSimular.Size = new System.Drawing.Size(220, 36);
            this.btnSimular.TabIndex = 2;
            this.btnSimular.Text = "SIMULAR VALIDAÇÃO";
            this.btnSimular.Click += new System.EventHandler(this.btnSimular_Click);
            // 
            // txtTarifa
            // 
            this.txtTarifa.BackColor = System.Drawing.Color.Transparent;
            this.txtTarifa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.txtTarifa.BorderRadius = 5;
            this.txtTarifa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTarifa.DefaultText = "200.00";
            this.txtTarifa.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTarifa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTarifa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTarifa.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTarifa.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.txtTarifa.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtTarifa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTarifa.ForeColor = System.Drawing.Color.White;
            this.txtTarifa.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtTarifa.Location = new System.Drawing.Point(127, 60);
            this.txtTarifa.Name = "txtTarifa";
            this.txtTarifa.PasswordChar = '\0';
            this.txtTarifa.PlaceholderText = "Ex: 200.00";
            this.txtTarifa.SelectedText = "";
            this.txtTarifa.Size = new System.Drawing.Size(108, 36);
            this.txtTarifa.TabIndex = 1;
            // 
            // txtUid
            // 
            this.txtUid.BackColor = System.Drawing.Color.Transparent;
            this.txtUid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.txtUid.BorderRadius = 5;
            this.txtUid.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUid.DefaultText = "";
            this.txtUid.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUid.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUid.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUid.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUid.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.txtUid.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtUid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUid.ForeColor = System.Drawing.Color.White;
            this.txtUid.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtUid.Location = new System.Drawing.Point(15, 60);
            this.txtUid.Name = "txtUid";
            this.txtUid.PasswordChar = '\0';
            this.txtUid.PlaceholderText = "Ex: A1B2C3D4";
            this.txtUid.SelectedText = "";
            this.txtUid.Size = new System.Drawing.Size(106, 36);
            this.txtUid.TabIndex = 0;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlStatus.BorderRadius = 10;
            this.pnlStatus.BorderThickness = 1;
            this.pnlStatus.Controls.Add(this.lblStatusDetail);
            this.pnlStatus.Controls.Add(this.lblStatusTitle);
            this.pnlStatus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlStatus.Location = new System.Drawing.Point(300, 80);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(550, 330);
            this.pnlStatus.TabIndex = 6;
            // 
            // lblStatusDetail
            // 
            this.lblStatusDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusDetail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblStatusDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblStatusDetail.Location = new System.Drawing.Point(30, 110);
            this.lblStatusDetail.Name = "lblStatusDetail";
            this.lblStatusDetail.Size = new System.Drawing.Size(490, 190);
            this.lblStatusDetail.TabIndex = 1;
            this.lblStatusDetail.Text = "Ligue a porta serial ou use o simulador manual à esquerda para começar a validar " +
    "cartões.";
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.White;
            this.lblStatusTitle.Location = new System.Drawing.Point(23, 40);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(287, 37);
            this.lblStatusTitle.TabIndex = 0;
            this.lblStatusTitle.Text = "Aguardando Leitura...";
            // 
            // btnHistorico
            // 
            this.btnHistorico.Animated = true;
            this.btnHistorico.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnHistorico.BorderRadius = 6;
            this.btnHistorico.BorderThickness = 1;
            this.btnHistorico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistorico.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnHistorico.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnHistorico.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnHistorico.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnHistorico.FillColor = System.Drawing.Color.Transparent;
            this.btnHistorico.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHistorico.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnHistorico.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnHistorico.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnHistorico.Location = new System.Drawing.Point(300, 430);
            this.btnHistorico.Name = "btnHistorico";
            this.btnHistorico.Size = new System.Drawing.Size(550, 45);
            this.btnHistorico.TabIndex = 7;
            this.btnHistorico.Text = "VER HISTÓRICO DE VALIDAÇÕES";
            this.btnHistorico.Click += new System.EventHandler(this.btnHistorico_Click);
            // 
            // CentralValidacoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(880, 520);
            this.Controls.Add(this.btnHistorico);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlSimulacao);
            this.Controls.Add(this.pnlSerial);
            this.Controls.Add(this.btnMinimize);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblUsuarioLogado);
            this.Controls.Add(this.lblHeaderTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CentralValidacoes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RFIDPay - Central de Validações";
            this.Load += new System.EventHandler(this.CentralValidacoes_Load);
            this.pnlSerial.ResumeLayout(false);
            this.pnlSerial.PerformLayout();
            this.pnlSimulacao.ResumeLayout(false);
            this.pnlSimulacao.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblUsuarioLogado;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2Panel pnlSerial;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPortas;
        private Guna.UI2.WinForms.Guna2ComboBox cmbBaudRate;
        private Guna.UI2.WinForms.Guna2Button btnConectar;
        private System.Windows.Forms.Label lblSerialTitle;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.Label lblPortaCOM;
        private Guna.UI2.WinForms.Guna2Panel pnlSimulacao;
        private System.Windows.Forms.Label lblTarifa;
        private System.Windows.Forms.Label lblUidCartao;
        private System.Windows.Forms.Label lblSimuTitle;
        private Guna.UI2.WinForms.Guna2Button btnSimular;
        private Guna.UI2.WinForms.Guna2TextBox txtTarifa;
        private Guna.UI2.WinForms.Guna2TextBox txtUid;
        private Guna.UI2.WinForms.Guna2Panel pnlStatus;
        private System.Windows.Forms.Label lblStatusDetail;
        private System.Windows.Forms.Label lblStatusTitle;
        private Guna.UI2.WinForms.Guna2Button btnHistorico;
    }
}
