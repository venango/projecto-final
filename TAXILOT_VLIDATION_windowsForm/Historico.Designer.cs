namespace TAXILOT_VLIDATION_windowsForm
{
    partial class Historico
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlTotal = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlPermitidos = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPermitidosCount = new System.Windows.Forms.Label();
            this.lblPermitidosTitle = new System.Windows.Forms.Label();
            this.pnlNegados = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNegadosCount = new System.Windows.Forms.Label();
            this.lblNegadosTitle = new System.Windows.Forms.Label();
            this.pnlFiltros = new Guna.UI2.WinForms.Guna2Panel();
            this.btnLimpar = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiltrar = new Guna.UI2.WinForms.Guna2Button();
            this.cmbFiltroMotorista = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFiltroMotorista = new System.Windows.Forms.Label();
            this.dtpFim = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFiltroFim = new System.Windows.Forms.Label();
            this.dtpInicio = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblFiltroInicio = new System.Windows.Forms.Label();
            this.cmbFiltroResultado = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFiltroResultado = new System.Windows.Forms.Label();
            this.txtFiltroUid = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblFiltroUid = new System.Windows.Forms.Label();
            this.dgvHistorico = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlTotal.SuspendLayout();
            this.pnlPermitidos.SuspendLayout();
            this.pnlNegados.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).BeginInit();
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(264, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Histórico de Validações";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblUsuario.Location = new System.Drawing.Point(27, 50);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(89, 15);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Acesso: Admin";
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
            this.btnClose.Location = new System.Drawing.Point(895, 12);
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
            this.btnMinimize.Location = new System.Drawing.Point(856, 12);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(33, 29);
            this.btnMinimize.TabIndex = 3;
            // 
            // pnlTotal
            // 
            this.pnlTotal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlTotal.BorderRadius = 6;
            this.pnlTotal.BorderThickness = 1;
            this.pnlTotal.Controls.Add(this.lblTotalCount);
            this.pnlTotal.Controls.Add(this.lblTotalTitle);
            this.pnlTotal.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlTotal.Location = new System.Drawing.Point(30, 80);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(270, 70);
            this.pnlTotal.TabIndex = 4;
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.White;
            this.lblTotalCount.Location = new System.Drawing.Point(12, 28);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(246, 30);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(133, 13);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "TOTAL DE VALIDAÇÕES";
            // 
            // pnlPermitidos
            // 
            this.pnlPermitidos.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlPermitidos.BorderRadius = 6;
            this.pnlPermitidos.BorderThickness = 1;
            this.pnlPermitidos.Controls.Add(this.lblPermitidosCount);
            this.pnlPermitidos.Controls.Add(this.lblPermitidosTitle);
            this.pnlPermitidos.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlPermitidos.Location = new System.Drawing.Point(335, 80);
            this.pnlPermitidos.Name = "pnlPermitidos";
            this.pnlPermitidos.Size = new System.Drawing.Size(270, 70);
            this.pnlPermitidos.TabIndex = 5;
            // 
            // lblPermitidosCount
            // 
            this.lblPermitidosCount.BackColor = System.Drawing.Color.Transparent;
            this.lblPermitidosCount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPermitidosCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.lblPermitidosCount.Location = new System.Drawing.Point(12, 28);
            this.lblPermitidosCount.Name = "lblPermitidosCount";
            this.lblPermitidosCount.Size = new System.Drawing.Size(246, 30);
            this.lblPermitidosCount.TabIndex = 1;
            this.lblPermitidosCount.Text = "0";
            this.lblPermitidosCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPermitidosTitle
            // 
            this.lblPermitidosTitle.AutoSize = true;
            this.lblPermitidosTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPermitidosTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPermitidosTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblPermitidosTitle.Location = new System.Drawing.Point(12, 10);
            this.lblPermitidosTitle.Name = "lblPermitidosTitle";
            this.lblPermitidosTitle.Size = new System.Drawing.Size(74, 13);
            this.lblPermitidosTitle.TabIndex = 0;
            this.lblPermitidosTitle.Text = "PERMITIDOS";
            // 
            // pnlNegados
            // 
            this.pnlNegados.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlNegados.BorderRadius = 6;
            this.pnlNegados.BorderThickness = 1;
            this.pnlNegados.Controls.Add(this.lblNegadosCount);
            this.pnlNegados.Controls.Add(this.lblNegadosTitle);
            this.pnlNegados.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlNegados.Location = new System.Drawing.Point(640, 80);
            this.pnlNegados.Name = "pnlNegados";
            this.pnlNegados.Size = new System.Drawing.Size(270, 70);
            this.pnlNegados.TabIndex = 5;
            // 
            // lblNegadosCount
            // 
            this.lblNegadosCount.BackColor = System.Drawing.Color.Transparent;
            this.lblNegadosCount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNegadosCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblNegadosCount.Location = new System.Drawing.Point(12, 28);
            this.lblNegadosCount.Name = "lblNegadosCount";
            this.lblNegadosCount.Size = new System.Drawing.Size(246, 30);
            this.lblNegadosCount.TabIndex = 1;
            this.lblNegadosCount.Text = "0";
            this.lblNegadosCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNegadosTitle
            // 
            this.lblNegadosTitle.AutoSize = true;
            this.lblNegadosTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblNegadosTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNegadosTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblNegadosTitle.Location = new System.Drawing.Point(12, 10);
            this.lblNegadosTitle.Name = "lblNegadosTitle";
            this.lblNegadosTitle.Size = new System.Drawing.Size(59, 13);
            this.lblNegadosTitle.TabIndex = 0;
            this.lblNegadosTitle.Text = "NEGADOS";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.pnlFiltros.BorderRadius = 8;
            this.pnlFiltros.BorderThickness = 1;
            this.pnlFiltros.Controls.Add(this.btnLimpar);
            this.pnlFiltros.Controls.Add(this.btnFiltrar);
            this.pnlFiltros.Controls.Add(this.cmbFiltroMotorista);
            this.pnlFiltros.Controls.Add(this.lblFiltroMotorista);
            this.pnlFiltros.Controls.Add(this.dtpFim);
            this.pnlFiltros.Controls.Add(this.lblFiltroFim);
            this.pnlFiltros.Controls.Add(this.dtpInicio);
            this.pnlFiltros.Controls.Add(this.lblFiltroInicio);
            this.pnlFiltros.Controls.Add(this.cmbFiltroResultado);
            this.pnlFiltros.Controls.Add(this.lblFiltroResultado);
            this.pnlFiltros.Controls.Add(this.txtFiltroUid);
            this.pnlFiltros.Controls.Add(this.lblFiltroUid);
            this.pnlFiltros.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.pnlFiltros.Location = new System.Drawing.Point(30, 165);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(880, 90);
            this.pnlFiltros.TabIndex = 6;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Animated = true;
            this.btnLimpar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.btnLimpar.BorderRadius = 5;
            this.btnLimpar.BorderThickness = 1;
            this.btnLimpar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLimpar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLimpar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLimpar.FillColor = System.Drawing.Color.Transparent;
            this.btnLimpar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.btnLimpar.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.btnLimpar.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnLimpar.Location = new System.Drawing.Point(780, 48);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(85, 30);
            this.btnLimpar.TabIndex = 11;
            this.btnLimpar.Text = "LIMPAR";
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Animated = true;
            this.btnFiltrar.BorderRadius = 5;
            this.btnFiltrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltrar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiltrar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFiltrar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFiltrar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFiltrar.ForeColor = System.Drawing.Color.White;
            this.btnFiltrar.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(145)))), ((int)(((byte)(249)))));
            this.btnFiltrar.Location = new System.Drawing.Point(685, 48);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(85, 30);
            this.btnFiltrar.TabIndex = 10;
            this.btnFiltrar.Text = "FILTRAR";
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // cmbFiltroMotorista
            // 
            this.cmbFiltroMotorista.BackColor = System.Drawing.Color.Transparent;
            this.cmbFiltroMotorista.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.cmbFiltroMotorista.BorderRadius = 4;
            this.cmbFiltroMotorista.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFiltroMotorista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroMotorista.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.cmbFiltroMotorista.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbFiltroMotorista.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbFiltroMotorista.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroMotorista.ForeColor = System.Drawing.Color.White;
            this.cmbFiltroMotorista.ItemHeight = 24;
            this.cmbFiltroMotorista.Location = new System.Drawing.Point(525, 48);
            this.cmbFiltroMotorista.Name = "cmbFiltroMotorista";
            this.cmbFiltroMotorista.Size = new System.Drawing.Size(145, 30);
            this.cmbFiltroMotorista.TabIndex = 9;
            // 
            // lblFiltroMotorista
            // 
            this.lblFiltroMotorista.AutoSize = true;
            this.lblFiltroMotorista.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltroMotorista.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFiltroMotorista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblFiltroMotorista.Location = new System.Drawing.Point(522, 32);
            this.lblFiltroMotorista.Name = "lblFiltroMotorista";
            this.lblFiltroMotorista.Size = new System.Drawing.Size(59, 13);
            this.lblFiltroMotorista.TabIndex = 8;
            this.lblFiltroMotorista.Text = "Motorista:";
            // 
            // dtpFim
            // 
            this.dtpFim.BackColor = System.Drawing.Color.Transparent;
            this.dtpFim.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dtpFim.BorderRadius = 4;
            this.dtpFim.BorderThickness = 1;
            this.dtpFim.Checked = true;
            this.dtpFim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dtpFim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.dtpFim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFim.ForeColor = System.Drawing.Color.White;
            this.dtpFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFim.Location = new System.Drawing.Point(395, 48);
            this.dtpFim.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFim.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFim.Name = "dtpFim";
            this.dtpFim.Size = new System.Drawing.Size(115, 30);
            this.dtpFim.TabIndex = 7;
            this.dtpFim.Value = new System.DateTime(2026, 6, 11, 23, 0, 0, 0);
            // 
            // lblFiltroFim
            // 
            this.lblFiltroFim.AutoSize = true;
            this.lblFiltroFim.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltroFim.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFiltroFim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblFiltroFim.Location = new System.Drawing.Point(392, 32);
            this.lblFiltroFim.Name = "lblFiltroFim";
            this.lblFiltroFim.Size = new System.Drawing.Size(28, 13);
            this.lblFiltroFim.TabIndex = 6;
            this.lblFiltroFim.Text = "Até:";
            // 
            // dtpInicio
            // 
            this.dtpInicio.BackColor = System.Drawing.Color.Transparent;
            this.dtpInicio.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dtpInicio.BorderRadius = 4;
            this.dtpInicio.BorderThickness = 1;
            this.dtpInicio.Checked = true;
            this.dtpInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dtpInicio.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.dtpInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpInicio.ForeColor = System.Drawing.Color.White;
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicio.Location = new System.Drawing.Point(265, 48);
            this.dtpInicio.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpInicio.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(115, 30);
            this.dtpInicio.TabIndex = 5;
            this.dtpInicio.Value = new System.DateTime(2026, 6, 11, 23, 0, 0, 0);
            // 
            // lblFiltroInicio
            // 
            this.lblFiltroInicio.AutoSize = true;
            this.lblFiltroInicio.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltroInicio.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFiltroInicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblFiltroInicio.Location = new System.Drawing.Point(262, 32);
            this.lblFiltroInicio.Name = "lblFiltroInicio";
            this.lblFiltroInicio.Size = new System.Drawing.Size(24, 13);
            this.lblFiltroInicio.TabIndex = 4;
            this.lblFiltroInicio.Text = "De:";
            // 
            // cmbFiltroResultado
            // 
            this.cmbFiltroResultado.BackColor = System.Drawing.Color.Transparent;
            this.cmbFiltroResultado.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.cmbFiltroResultado.BorderRadius = 4;
            this.cmbFiltroResultado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFiltroResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroResultado.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.cmbFiltroResultado.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbFiltroResultado.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.cmbFiltroResultado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroResultado.ForeColor = System.Drawing.Color.White;
            this.cmbFiltroResultado.ItemHeight = 24;
            this.cmbFiltroResultado.Location = new System.Drawing.Point(135, 48);
            this.cmbFiltroResultado.Name = "cmbFiltroResultado";
            this.cmbFiltroResultado.Size = new System.Drawing.Size(115, 30);
            this.cmbFiltroResultado.TabIndex = 3;
            // 
            // lblFiltroResultado
            // 
            this.lblFiltroResultado.AutoSize = true;
            this.lblFiltroResultado.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltroResultado.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFiltroResultado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblFiltroResultado.Location = new System.Drawing.Point(132, 32);
            this.lblFiltroResultado.Name = "lblFiltroResultado";
            this.lblFiltroResultado.Size = new System.Drawing.Size(62, 13);
            this.lblFiltroResultado.TabIndex = 2;
            this.lblFiltroResultado.Text = "Resultado:";
            // 
            // txtFiltroUid
            // 
            this.txtFiltroUid.BackColor = System.Drawing.Color.Transparent;
            this.txtFiltroUid.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.txtFiltroUid.BorderRadius = 4;
            this.txtFiltroUid.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFiltroUid.DefaultText = "";
            this.txtFiltroUid.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFiltroUid.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFiltroUid.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFiltroUid.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFiltroUid.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.txtFiltroUid.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtFiltroUid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFiltroUid.ForeColor = System.Drawing.Color.White;
            this.txtFiltroUid.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            this.txtFiltroUid.Location = new System.Drawing.Point(15, 48);
            this.txtFiltroUid.Name = "txtFiltroUid";
            this.txtFiltroUid.PasswordChar = '\0';
            this.txtFiltroUid.PlaceholderText = "Ex: A1B2";
            this.txtFiltroUid.SelectedText = "";
            this.txtFiltroUid.Size = new System.Drawing.Size(105, 30);
            this.txtFiltroUid.TabIndex = 1;
            // 
            // lblFiltroUid
            // 
            this.lblFiltroUid.AutoSize = true;
            this.lblFiltroUid.BackColor = System.Drawing.Color.Transparent;
            this.lblFiltroUid.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFiltroUid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(190)))));
            this.lblFiltroUid.Location = new System.Drawing.Point(12, 32);
            this.lblFiltroUid.Name = "lblFiltroUid";
            this.lblFiltroUid.Size = new System.Drawing.Size(29, 13);
            this.lblFiltroUid.TabIndex = 0;
            this.lblFiltroUid.Text = "UID:";
            // 
            // dgvHistorico
            // 
            this.dgvHistorico.AllowUserToAddRows = false;
            this.dgvHistorico.AllowUserToDeleteRows = false;
            this.dgvHistorico.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvHistorico.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHistorico.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHistorico.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHistorico.ColumnHeadersHeight = 32;
            this.dgvHistorico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHistorico.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvHistorico.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dgvHistorico.Location = new System.Drawing.Point(30, 270);
            this.dgvHistorico.Name = "dgvHistorico";
            this.dgvHistorico.ReadOnly = true;
            this.dgvHistorico.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(132)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dgvHistorico.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvHistorico.RowTemplate.Height = 28;
            this.dgvHistorico.Size = new System.Drawing.Size(880, 280);
            this.dgvHistorico.TabIndex = 7;
            this.dgvHistorico.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.Empty;
            this.dgvHistorico.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvHistorico.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvHistorico.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvHistorico.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvHistorico.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(36)))));
            this.dgvHistorico.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.dgvHistorico.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvHistorico.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvHistorico.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvHistorico.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            // Removed Heighlight
            this.dgvHistorico.ThemeStyle.HeaderStyle.Height = 32;
            this.dgvHistorico.ThemeStyle.ReadOnly = true;
            this.dgvHistorico.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvHistorico.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHistorico.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvHistorico.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvHistorico.ThemeStyle.RowsStyle.Height = 28;
            this.dgvHistorico.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvHistorico.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // Historico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(940, 580);
            this.Controls.Add(this.dgvHistorico);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlNegados);
            this.Controls.Add(this.pnlPermitidos);
            this.Controls.Add(this.pnlTotal);
            this.Controls.Add(this.btnMinimize);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblHeaderTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Historico";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RFIDPay - Histórico de Validações";
            this.Load += new System.EventHandler(this.Historico_Load);
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.pnlPermitidos.ResumeLayout(false);
            this.pnlPermitidos.PerformLayout();
            this.pnlNegados.ResumeLayout(false);
            this.pnlNegados.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblUsuario;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Label lblTotalTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlNegados;
        private System.Windows.Forms.Label lblNegadosCount;
        private System.Windows.Forms.Label lblNegadosTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlPermitidos;
        private System.Windows.Forms.Label lblPermitidosCount;
        private System.Windows.Forms.Label lblPermitidosTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlFiltros;
        private System.Windows.Forms.Label lblFiltroUid;
        private Guna.UI2.WinForms.Guna2TextBox txtFiltroUid;
        private System.Windows.Forms.Label lblFiltroResultado;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFiltroResultado;
        private System.Windows.Forms.Label lblFiltroInicio;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpInicio;
        private System.Windows.Forms.Label lblFiltroFim;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFim;
        private System.Windows.Forms.Label lblFiltroMotorista;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFiltroMotorista;
        private Guna.UI2.WinForms.Guna2Button btnLimpar;
        private Guna.UI2.WinForms.Guna2Button btnFiltrar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvHistorico;
    }
}
