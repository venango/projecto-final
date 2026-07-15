using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TAXILOT_VLIDATION_windowsForm
{
    public partial class Historico : Form
    {
        private static readonly string ConnectionString = 
            ConfigurationManager.ConnectionStrings["DbConnection"]?.ConnectionString;

        public Historico()
        {
            InitializeComponent();
        }

        private void Historico_Load(object sender, EventArgs e)
        {
            // Ajusta visual conforme nível de acesso
            lblUsuario.Text = $"Operador: {Session.Nome} | Acesso: {Session.Nivel_Acesso}";

            // Configura filtros de data inicial (7 dias atrás até hoje)
            dtpInicio.Value = DateTime.Today.AddDays(-7);
            dtpFim.Value = DateTime.Today;

            // Preenche Filtro de Resultados
            cmbFiltroResultado.Items.Clear();
            cmbFiltroResultado.Items.AddRange(new object[] { "Todos", "Permitido", "Negado", "Inactivo", "NaoEncontrado" });
            cmbFiltroResultado.SelectedIndex = 0;

            if (Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                // Mostra filtros de motorista para Admin
                lblFiltroMotorista.Visible = true;
                cmbFiltroMotorista.Visible = true;
                CarregarMotoristasNoFiltro();
            }
            else
            {
                // Esconde filtros de motorista para Motoristas normais
                lblFiltroMotorista.Visible = false;
                cmbFiltroMotorista.Visible = false;
            }

            // Carrega e exibe os dados
            CarregarDadosFiltrados();
        }

        private void CarregarMotoristasNoFiltro()
        {
            if (string.IsNullOrEmpty(ConnectionString)) return;

            using (var conn = new SqlConnection(ConnectionString))
            {
                const string query = "SELECT ID_Usuario, usuario_Nome FROM Usuario ORDER BY usuario_Nome";
                using (var cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        var dt = new DataTable();
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }

                        // Adiciona opção "Todos"
                        DataRow row = dt.NewRow();
                        row["ID_Usuario"] = 0;
                        row["usuario_Nome"] = "Todos";
                        dt.Rows.InsertAt(row, 0);

                        cmbFiltroMotorista.DataSource = dt;
                        cmbFiltroMotorista.DisplayMember = "usuario_Nome";
                        cmbFiltroMotorista.ValueMember = "ID_Usuario";
                        cmbFiltroMotorista.SelectedIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Erro ao carregar motoristas: " + ex.Message);
                    }
                }
            }
        }

        private void CarregarDadosFiltrados()
        {
            if (string.IsNullOrEmpty(ConnectionString)) return;

            using (var conn = new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT 
                        V.Data_Hora AS [Data/Hora],
                        ISNULL(C.UID, 'Não Registado') AS [UID],
                        V.Valor_Descontado AS [Valor Descontado],
                        V.Resultado AS [Resultado],
                        U.usuario_Nome AS [Motorista]
                    FROM Validacao V
                    LEFT JOIN Cartao C ON V.ID_Cartao = C.ID_Cartao
                    INNER JOIN Usuario U ON V.ID_Usuario = U.ID_Usuario
                    WHERE 1=1";

                // Se for Motorista, vê apenas os seus próprios dados
                if (!Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND V.ID_Usuario = @idUsuarioSessao";
                }

                // Filtro por UID
                string uidFiltro = txtFiltroUid.Text.Trim();
                if (!string.IsNullOrEmpty(uidFiltro))
                {
                    query += " AND C.UID LIKE @uidFiltro";
                }

                // Filtro por Resultado
                string resultadoFiltro = cmbFiltroResultado.Text;
                if (!string.IsNullOrEmpty(resultadoFiltro) && resultadoFiltro != "Todos")
                {
                    query += " AND V.Resultado = @resultadoFiltro";
                }

                // Filtro por Datas
                DateTime dataIni = dtpInicio.Value.Date;
                DateTime dataFim = dtpFim.Value.Date.AddDays(1).AddTicks(-1); // final do dia selecionado
                query += " AND V.Data_Hora BETWEEN @dataIni AND @dataFim";

                // Filtro por Motorista (Admin)
                if (Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase) && cmbFiltroMotorista.SelectedValue != null)
                {
                    int idMoto = Convert.ToInt32(cmbFiltroMotorista.SelectedValue);
                    if (idMoto > 0)
                    {
                        query += " AND V.ID_Usuario = @idMotoristaFiltro";
                    }
                }

                query += " ORDER BY V.Data_Hora DESC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Adiciona os parâmetros com tipos corretos
                    if (!Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        cmd.Parameters.Add("@idUsuarioSessao", SqlDbType.Int).Value = Session.ID_Usuario;
                    }

                    if (!string.IsNullOrEmpty(uidFiltro))
                    {
                        cmd.Parameters.Add("@uidFiltro", SqlDbType.VarChar).Value = "%" + uidFiltro + "%";
                    }

                    if (!string.IsNullOrEmpty(resultadoFiltro) && resultadoFiltro != "Todos")
                    {
                        cmd.Parameters.Add("@resultadoFiltro", SqlDbType.VarChar).Value = resultadoFiltro;
                    }

                    cmd.Parameters.Add("@dataIni", SqlDbType.DateTime).Value = dataIni;
                    cmd.Parameters.Add("@dataFim", SqlDbType.DateTime).Value = dataFim;

                    if (Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase) && cmbFiltroMotorista.SelectedValue != null)
                    {
                        int idMoto = Convert.ToInt32(cmbFiltroMotorista.SelectedValue);
                        if (idMoto > 0)
                        {
                            cmd.Parameters.Add("@idMotoristaFiltro", SqlDbType.Int).Value = idMoto;
                        }
                    }

                    try
                    {
                        var dt = new DataTable();
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }

                        // Atualiza a Grid
                        dgvHistorico.DataSource = dt;

                        // Formata colunas de valor
                        if (dgvHistorico.Columns.Contains("Valor Descontado"))
                        {
                            dgvHistorico.Columns["Valor Descontado"].DefaultCellStyle.Format = "0.00' Kz'";
                        }

                        // Atualiza Contadores
                        AtualizarContadores(dt);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar histórico:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AtualizarContadores(DataTable dt)
        {
            int total = dt.Rows.Count;
            int permitidos = 0;
            int negados = 0;

            foreach (DataRow row in dt.Rows)
            {
                string res = row["Resultado"].ToString();
                if (res.Equals("Permitido", StringComparison.OrdinalIgnoreCase))
                {
                    permitidos++;
                }
                else
                {
                    // Qualquer resultado que não seja 'Permitido' (Negado, Inactivo, etc.) é contado como Negado
                    negados++;
                }
            }

            lblTotalCount.Text = total.ToString();
            lblPermitidosCount.Text = permitidos.ToString();
            lblNegadosCount.Text = negados.ToString();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarDadosFiltrados();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtFiltroUid.Clear();
            cmbFiltroResultado.SelectedIndex = 0;
            dtpInicio.Value = DateTime.Today.AddDays(-7);
            dtpFim.Value = DateTime.Today;

            if (Session.Nivel_Acesso.Equals("Admin", StringComparison.OrdinalIgnoreCase) && cmbFiltroMotorista.Items.Count > 0)
            {
                cmbFiltroMotorista.SelectedIndex = 0;
            }

            CarregarDadosFiltrados();
        }
    }
}
