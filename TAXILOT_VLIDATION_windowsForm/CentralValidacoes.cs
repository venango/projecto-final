/* using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TAXILOT_VLIDATION_windowsForm
{
    public partial class CentralValidacoes : Form
    {
        private readonly GsmService gsmService = new GsmService();
        private readonly ValidadorCartao validadorCartao = new ValidadorCartao();

        public CentralValidacoes()
        {
            InitializeComponent();
        }

        private void CentralValidacoes_Load(object sender, EventArgs e)
        {
            // Carrega os dados da Sessão
            lblUsuarioLogado.Text = $"Operador: {Session.Nome} ({Session.Nivel_Acesso})";

            // Preenche as portas COM
            AtualizarPortasCOM();

            // Preenche os Baud Rates padrão
            cmbBaudRate.Items.AddRange(new object[] { 9600, 19200, 38400, 57600, 115200 });
            cmbBaudRate.SelectedIndex = 0; // Default: 9600

            // Subscreve o evento do GsmService
            gsmService.MessageReceived += GsmService_MessageReceived;
        }

        private void cmbPortas_Click(object sender, EventArgs e)
        {
            // Actualiza portas ao clicar no ComboBox
            AtualizarPortasCOM();
        }

        private void AtualizarPortasCOM()
        {
            string current = cmbPortas.Text;
            cmbPortas.Items.Clear();
            string[] portas = SerialPort.GetPortNames();
            if (portas.Length > 0)
            {
                cmbPortas.Items.AddRange(portas);
                if (cmbPortas.Items.Contains(current))
                    cmbPortas.Text = current;
                else
                    cmbPortas.SelectedIndex = 0;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!gsmService.IsOpen)
                {
                    if (string.IsNullOrEmpty(cmbPortas.Text))
                    {
                        MessageBox.Show("Selecione uma porta COM válida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int baudRate = Convert.ToInt32(cmbBaudRate.Text);
                    gsmService.AbrirConexao(cmbPortas.Text, baudRate);

                    btnConectar.Text = "DESLIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(231, 76, 60); // Red
                    
                    lblStatusTitle.Text = "Porta Conectada!";
                    lblStatusDetail.Text = $"Escutando na porta {cmbPortas.Text} a {baudRate} bps...";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
                else
                {
                    gsmService.FecharConexao();

                    btnConectar.Text = "LIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(9, 132, 227); // Blue
                    
                    lblStatusTitle.Text = "Aguardando Leitura...";
                    lblStatusDetail.Text = "Ligue a porta serial ou use o simulador manual à esquerda para começar a validar cartões.";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar à porta serial:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GsmService_MessageReceived(string uid, decimal tarifa)
        {
            // Fluxo ao receber mensagem via serial
            ProcessarValidador(uid, tarifa, true);
        }

        private void btnSimular_Click(object sender, EventArgs e)
        {
            string uid = txtUid.Text.Trim();
            if (string.IsNullOrEmpty(uid))
            {
                MessageBox.Show("Insira um UID para simular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTarifa.Text.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tarifa))
            {
                MessageBox.Show("Insira uma tarifa válida (Ex: 200.00).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Executa o fluxo idêntico à serial, mas marca como simulação (não exige serial aberta)
            ProcessarValidador(uid, tarifa, false);
        }

        private void ProcessarValidador(string uid, decimal tarifa, bool originadoNaSerial)
        {
            // 1. Se originado na serial, envia "processando\r\n" imediatamente
            if (originadoNaSerial)
            {
                gsmService.EnviarRespostaRaw("processando\r\n");
            }

            // Atualiza a UI para indicar processamento
            this.Invoke((MethodInvoker)delegate {
                lblStatusTitle.Text = "Processando...";
                lblStatusDetail.Text = $"Validando cartão UID: {uid} | Tarifa: {tarifa.ToString("F2")} €";
                pnlStatus.FillColor = Color.FromArgb(40, 40, 50); // Dark Gray
            });

            // 2. Executa ValidadorCartao.ValidarCartao() em background thread
            Task.Run(() =>
            {
                string resultado = "Negado";
                decimal saldoActual = 0;
                string serialMsg = string.Empty;

                try
                {
                    resultado = validadorCartao.ValidarCartao(uid, tarifa, Session.ID_Usuario);

                    if (resultado == "Permitido")
                    {
                        saldoActual = DatabaseHelper.ObterSaldoCartao(uid);
                        serialMsg = $"PERMITIDO:{saldoActual.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}\r\n";
                    }
                    else if (resultado == "Negado")
                    {
                        serialMsg = "NEGADO:Saldo Insuficiente\r\n";
                    }
                    else if (resultado == "Inactivo")
                    {
                        serialMsg = "NEGADO:Cartao Inactivo\r\n";
                    }
                    else if (resultado == "NaoEncontrado")
                    {
                        serialMsg = "NEGADO:Cartao Nao Encontrado\r\n";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro na Task de validação: " + ex.Message);
                    serialMsg = "NEGADO:Erro Interno\r\n";
                }

                // 3. Ao concluir envia a resposta via serial se estiver aberta
                if (gsmService.IsOpen)
                {
                    gsmService.EnviarRespostaRaw(serialMsg);
                }

                // 4. Actualiza o painel visual com o resultado (na UI Thread)
                this.Invoke((MethodInvoker)delegate {
                    AtualizarUIResultado(resultado, uid, tarifa, saldoActual);
                });
            });
        }

        private void AtualizarUIResultado(string resultado, string uid, decimal tarifa, decimal saldoActual)
        {
            string timeStr = DateTime.Now.ToString("HH:mm:ss");

            if (resultado == "Permitido")
            {
                pnlStatus.FillColor = Color.FromArgb(46, 204, 113); // Verde
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "PERMITIDO";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Descontada: {tarifa.ToString("F2")} €\n" +
                                       $"Novo Saldo: {saldoActual.ToString("F2")} €\n" +
                                       $"Status: Transação concluída com sucesso.";
            }
            else if (resultado == "Negado")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Saldo Insuficiente)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Solicitada: {tarifa.ToString("F2")} €\n" +
                                       $"Status: Saldo insuficiente no cartão.";
            }
            else if (resultado == "Inactivo")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Cartão Inativo)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Status: O cartão encontra-se no estado 'Inactivo'.";
            }
            else if (resultado == "NaoEncontrado")
            {
                pnlStatus.FillColor = Color.FromArgb(241, 196, 15); // Amarelo
                lblStatusTitle.ForeColor = Color.Black;
                lblStatusTitle.Text = "NÃO ENCONTRADO";
                lblStatusDetail.ForeColor = Color.Black;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Status: Cartão não cadastrado no sistema.";
            }
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            // Abre o histórico como modal
            using (Historico hist = new Historico())
            {
                hist.ShowDialog();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desliga a porta ao fechar
            gsmService.FecharConexao();
            base.OnFormClosing(e);
        }
    }
}

Primeira versão, qualquer coisa, descomenta!

     é necessári implementar  a questão  da mensagem do número de remetente. 
new code.
*/

/*
using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TAXILOT_VLIDATION_windowsForm
{
    public partial class CentralValidacoes : Form
    {
        private readonly GsmService gsmService = new GsmService();
        private readonly ValidadorCartao validadorCartao = new ValidadorCartao();

        public CentralValidacoes()
        {
            InitializeComponent();
        }

        private void CentralValidacoes_Load(object sender, EventArgs e)
        {
            // Carrega os dados da Sessão
            lblUsuarioLogado.Text = $"Operador: {Session.Nome} ({Session.Nivel_Acesso})";

            // Preenche as portas COM
            AtualizarPortasCOM();

            // Preenche os Baud Rates padrão
            cmbBaudRate.Items.AddRange(new object[] { 9600, 19200, 38400, 57600, 115200 });
            cmbBaudRate.SelectedIndex = 0; // Default: 9600

            // Subscreve o evento do GsmService
            gsmService.MessageReceived += GsmService_MessageReceived;
        }

        private void cmbPortas_Click(object sender, EventArgs e)
        {
            // Actualiza portas ao clicar no ComboBox
            AtualizarPortasCOM();
        }

        private void AtualizarPortasCOM()
        {
            string current = cmbPortas.Text;
            cmbPortas.Items.Clear();
            string[] portas = SerialPort.GetPortNames();
            if (portas.Length > 0)
            {
                cmbPortas.Items.AddRange(portas);
                if (cmbPortas.Items.Contains(current))
                    cmbPortas.Text = current;
                else
                    cmbPortas.SelectedIndex = 0;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!gsmService.IsOpen)
                {
                    if (string.IsNullOrEmpty(cmbPortas.Text))
                    {
                        MessageBox.Show("Selecione uma porta COM válida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int baudRate = Convert.ToInt32(cmbBaudRate.Text);
                    gsmService.AbrirConexao(cmbPortas.Text, baudRate);

                    btnConectar.Text = "DESLIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(231, 76, 60); // Red

                    lblStatusTitle.Text = "Porta Conectada!";
                    lblStatusDetail.Text = $"Escutando na porta {cmbPortas.Text} a {baudRate} bps...";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
                else
                {
                    gsmService.FecharConexao();

                    btnConectar.Text = "LIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(9, 132, 227); // Blue

                    lblStatusTitle.Text = "Aguardando Leitura...";
                    lblStatusDetail.Text = "Ligue a porta serial ou use o simulador manual à esquerda para começar a validar cartões.";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar à porta serial:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── ALTERAÇÃO 1: recebe agora o terceiro parâmetro numeroRemetente
        // ORIGINAL: private void GsmService_MessageReceived(string uid, decimal tarifa)
        // ORIGINAL: {
        // ORIGINAL:     ProcessarValidador(uid, tarifa, true);
        // ORIGINAL: }
        private void GsmService_MessageReceived(string uid, decimal tarifa, string numeroRemetente)
        {
            // Fluxo ao receber mensagem via serial
            ProcessarValidador(uid, tarifa, true, numeroRemetente);
        }

        private void btnSimular_Click(object sender, EventArgs e)
        {
            string uid = txtUid.Text.Trim();
            if (string.IsNullOrEmpty(uid))
            {
                MessageBox.Show("Insira um UID para simular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTarifa.Text.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tarifa))
            {
                MessageBox.Show("Insira uma tarifa válida (Ex: 200.00).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── ALTERAÇÃO 2: passa string.Empty como numeroRemetente na simulação
            // ORIGINAL: ProcessarValidador(uid, tarifa, false);
            ProcessarValidador(uid, tarifa, false, string.Empty);
        }

        // ── ALTERAÇÃO 3: recebe o parâmetro numeroRemetente
        // ORIGINAL: private void ProcessarValidador(string uid, decimal tarifa, bool originadoNaSerial)
        private void ProcessarValidador(string uid, decimal tarifa, bool originadoNaSerial, string numeroRemetente)
        {
            // 1. Se originado na serial, envia "processando" imediatamente
            // ── ALTERAÇÃO 4: se há número de remetente envia SMS, caso contrário envia raw
            // ORIGINAL: if (originadoNaSerial)
            // ORIGINAL: {
            // ORIGINAL:     gsmService.EnviarRespostaRaw("processando\r\n");
            // ORIGINAL: }
            if (originadoNaSerial && gsmService.IsOpen)
            {
                if (!string.IsNullOrEmpty(numeroRemetente))
                    gsmService.EnviarMensagem(numeroRemetente, "processando");
                else
                    gsmService.EnviarRespostaRaw("processando\r\n");
            }

            // Atualiza a UI para indicar processamento
            this.Invoke((MethodInvoker)delegate {
                lblStatusTitle.Text = "Processando...";
                lblStatusDetail.Text = $"Validando cartão UID: {uid} | Tarifa: {tarifa.ToString("F2")} Kz";
                pnlStatus.FillColor = Color.FromArgb(40, 40, 50); // Dark Gray
            });

            // 2. Executa ValidadorCartao.ValidarCartao() em background thread
            Task.Run(() =>
            {
                string resultado = "Negado";
                decimal saldoActual = 0;
                string serialMsg = string.Empty;

                try
                {
                    resultado = validadorCartao.ValidarCartao(uid, tarifa, Session.ID_Usuario);

                    if (resultado == "Permitido")
                    {
                        saldoActual = DatabaseHelper.ObterSaldoCartao(uid);
                        serialMsg = $"PERMITIDO:{saldoActual.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}\r\n";
                    }
                    else if (resultado == "Negado")
                    {
                        serialMsg = "NEGADO:Saldo Insuficiente\r\n";
                    }
                    else if (resultado == "Inactivo")
                    {
                        serialMsg = "NEGADO:Cartao Inactivo\r\n";
                    }
                    else if (resultado == "NaoEncontrado")
                    {
                        serialMsg = "NEGADO:Cartao Nao Encontrado\r\n";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro na Task de validação: " + ex.Message);
                    serialMsg = "NEGADO:Erro Interno\r\n";
                }

                // 3. Ao concluir envia a resposta via serial
                // ── ALTERAÇÃO 4 (continuação): usa EnviarMensagem se veio via SMS, EnviarRespostaRaw se foi simulação
                // ORIGINAL: if (gsmService.IsOpen)
                // ORIGINAL: {
                // ORIGINAL:     gsmService.EnviarRespostaRaw(serialMsg);
                // ORIGINAL: }
                if (gsmService.IsOpen)
                {
                    if (!string.IsNullOrEmpty(numeroRemetente))
                        gsmService.EnviarMensagem(numeroRemetente, serialMsg.Replace("\r\n", ""));
                    else
                        gsmService.EnviarRespostaRaw(serialMsg);
                }

                // 4. Actualiza o painel visual com o resultado (na UI Thread)
                this.Invoke((MethodInvoker)delegate {
                    AtualizarUIResultado(resultado, uid, tarifa, saldoActual);
                });
            });
        }

        private void AtualizarUIResultado(string resultado, string uid, decimal tarifa, decimal saldoActual)
        {
            string timeStr = DateTime.Now.ToString("HH:mm:ss");

            if (resultado == "Permitido")
            {
                pnlStatus.FillColor = Color.FromArgb(46, 204, 113); // Verde
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "PERMITIDO";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Descontada: {tarifa.ToString("F2")} Kz\n" +
                                       $"Novo Saldo: {saldoActual.ToString("F2")} Kz\n" +
                                       $"Status: Transação concluída com sucesso.";
            }
            else if (resultado == "Negado")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Saldo Insuficiente)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Solicitada: {tarifa.ToString("F2")} Kz\n" +
                                       $"Status: Saldo insuficiente no cartão.";
            }
            else if (resultado == "Inactivo")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Cartão Inativo)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Status: O cartão encontra-se no estado 'Inactivo'.";
            }
            else if (resultado == "NaoEncontrado")
            {
                pnlStatus.FillColor = Color.FromArgb(241, 196, 15); // Amarelo
                lblStatusTitle.ForeColor = Color.Black;
                lblStatusTitle.Text = "NÃO ENCONTRADO";
                lblStatusDetail.ForeColor = Color.Black;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Status: Cartão não cadastrado no sistema.";
            }
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            // Abre o histórico como modal
            using (Historico hist = new Historico())
            {
                hist.ShowDialog();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desliga a porta ao fechar
            gsmService.FecharConexao();
            base.OnFormClosing(e);
        }
    }
}
 é necessári implementar  a questão  da mensagem do número de remetente. 
new code., está em baixo deste mesmo , versão final. 


*/


using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TAXILOT_VLIDATION_windowsForm
{
    public partial class CentralValidacoes : Form
    {
        private readonly GsmService gsmService = new GsmService();
        private readonly ValidadorCartao validadorCartao = new ValidadorCartao();

        public CentralValidacoes()
        {
            InitializeComponent();
        }

        private void CentralValidacoes_Load(object sender, EventArgs e)
        {
            // Carrega os dados da Sessão
            lblUsuarioLogado.Text = $"Operador: {Session.Nome} ({Session.Nivel_Acesso})";

            // Preenche as portas COM
            AtualizarPortasCOM();

            // Preenche os Baud Rates padrão
            cmbBaudRate.Items.AddRange(new object[] { 9600, 19200, 38400, 57600, 115200 });
            cmbBaudRate.SelectedIndex = 0; // Default: 9600

            // Subscreve o evento do GsmService
            gsmService.MessageReceived += GsmService_MessageReceived;
        }

        private void cmbPortas_Click(object sender, EventArgs e)
        {
            // Actualiza portas ao clicar no ComboBox
            AtualizarPortasCOM();
        }

        private void AtualizarPortasCOM()
        {
            string current = cmbPortas.Text;
            cmbPortas.Items.Clear();
            string[] portas = SerialPort.GetPortNames();
            if (portas.Length > 0)
            {
                cmbPortas.Items.AddRange(portas);
                if (cmbPortas.Items.Contains(current))
                    cmbPortas.Text = current;
                else
                    cmbPortas.SelectedIndex = 0;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!gsmService.IsOpen)
                {
                    if (string.IsNullOrEmpty(cmbPortas.Text))
                    {
                        MessageBox.Show("Selecione uma porta COM válida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int baudRate = Convert.ToInt32(cmbBaudRate.Text);
                    gsmService.AbrirConexao(cmbPortas.Text, baudRate);

                    btnConectar.Text = "DESLIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(231, 76, 60); // Red

                    lblStatusTitle.Text = "Porta Conectada!";
                    lblStatusDetail.Text = $"Escutando na porta {cmbPortas.Text} a {baudRate} bps...";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
                else
                {
                    gsmService.FecharConexao();

                    btnConectar.Text = "LIGAR PORTA";
                    btnConectar.FillColor = Color.FromArgb(9, 132, 227); // Blue

                    lblStatusTitle.Text = "Aguardando Leitura...";
                    lblStatusDetail.Text = "Ligue a porta serial ou use o simulador manual à esquerda para começar a validar cartões.";
                    pnlStatus.FillColor = Color.FromArgb(28, 28, 36); // Neutral
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar à porta serial:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── ALTERAÇÃO 1: recebe agora o terceiro parâmetro numeroRemetente
        // ORIGINAL: private void GsmService_MessageReceived(string uid, decimal tarifa)
        // ORIGINAL: {
        // ORIGINAL:     ProcessarValidador(uid, tarifa, true);
        // ORIGINAL: }
        private void GsmService_MessageReceived(string uid, decimal tarifa, string numeroRemetente)
        {
            // Fluxo ao receber mensagem via serial
            ProcessarValidador(uid, tarifa, true, numeroRemetente);
        }

        private void btnSimular_Click(object sender, EventArgs e)
        {
            string uid = txtUid.Text.Trim();
            if (string.IsNullOrEmpty(uid))
            {
                MessageBox.Show("Insira um UID para simular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTarifa.Text.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tarifa))
            {
                MessageBox.Show("Insira uma tarifa válida (Ex: 200.00).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── ALTERAÇÃO 2: passa string.Empty como numeroRemetente na simulação
            // ORIGINAL: ProcessarValidador(uid, tarifa, false);
            ProcessarValidador(uid, tarifa, false, string.Empty);
        }

        // ── ALTERAÇÃO 3: recebe o parâmetro numeroRemetente
        // ORIGINAL: private void ProcessarValidador(string uid, decimal tarifa, bool originadoNaSerial)
        private void ProcessarValidador(string uid, decimal tarifa, bool originadoNaSerial, string numeroRemetente)
        {
            // 1. Se originado na serial, envia "processando" imediatamente
            // ── ALTERAÇÃO 4: se há número de remetente envia SMS, caso contrário envia raw
            // ORIGINAL: if (originadoNaSerial)
            // ORIGINAL: {
            // ORIGINAL:     gsmService.EnviarRespostaRaw("processando\r\n");
            // ORIGINAL: }
            if (originadoNaSerial && gsmService.IsOpen)
            {
                if (!string.IsNullOrEmpty(numeroRemetente))
                    gsmService.EnviarMensagem(numeroRemetente, "processando");
                else
                    gsmService.EnviarRespostaRaw("processando\r\n");
            }

            // Atualiza a UI para indicar processamento
            this.Invoke((MethodInvoker)delegate {
                lblStatusTitle.Text = "Processando...";
                lblStatusDetail.Text = $"Validando cartão UID: {uid} | Tarifa: {tarifa.ToString("F2")} Kz";
                pnlStatus.FillColor = Color.FromArgb(40, 40, 50); // Dark Gray
            });

            // 2. Executa ValidadorCartao.ValidarCartao() em background thread
            Task.Run(() =>
            {
                string resultado = "Negado";
                decimal saldoActual = 0;
                string serialMsg = string.Empty;

                try
                {
                    resultado = validadorCartao.ValidarCartao(uid, tarifa, Session.ID_Usuario);

                    if (resultado == "Permitido")
                    {
                        saldoActual = DatabaseHelper.ObterSaldoCartao(uid);
                        serialMsg = $"PERMITIDO:{saldoActual.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}\r\n";
                    }
                    else if (resultado == "Negado")
                    {
                        serialMsg = "NEGADO:Saldo Insuficiente\r\n";
                    }
                    else if (resultado == "Inactivo")
                    {
                        serialMsg = "NEGADO:Cartao Inactivo\r\n";
                    }
                    else if (resultado == "NaoEncontrado")
                    {
                        serialMsg = "NEGADO:Cartao Nao Encontrado\r\n";
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro na Task de validação: " + ex.Message);
                    serialMsg = "NEGADO:Erro Interno\r\n";
                }

                // 3. Ao concluir envia a resposta via serial
                // ── ALTERAÇÃO 4 (continuação): usa EnviarMensagem se veio via SMS, EnviarRespostaRaw se foi simulação
                // ORIGINAL: if (gsmService.IsOpen)
                // ORIGINAL: {
                // ORIGINAL:     gsmService.EnviarRespostaRaw(serialMsg);
                // ORIGINAL: }
                if (gsmService.IsOpen)
                {
                    if (!string.IsNullOrEmpty(numeroRemetente))
                        gsmService.EnviarMensagem(numeroRemetente, serialMsg.Replace("\r\n", ""));
                    else
                        gsmService.EnviarRespostaRaw(serialMsg);
                }

                // 4. Actualiza o painel visual com o resultado (na UI Thread)
                // ── ALTERAÇÃO 5: passa numeroRemetente para AtualizarUIResultado
                // ORIGINAL: AtualizarUIResultado(resultado, uid, tarifa, saldoActual);
                this.Invoke((MethodInvoker)delegate {
                    AtualizarUIResultado(resultado, uid, tarifa, saldoActual, numeroRemetente);
                });
            });
        }

        // ── ALTERAÇÃO 6: novo parâmetro numeroRemetente
        // ORIGINAL: private void AtualizarUIResultado(string resultado, string uid, decimal tarifa, decimal saldoActual)
        private void AtualizarUIResultado(string resultado, string uid, decimal tarifa, decimal saldoActual, string numeroRemetente)
        {
            string timeStr = DateTime.Now.ToString("HH:mm:ss");

            // ── ALTERAÇÃO 7: linha "Respondido para" só aparece se vier via SMS real
            // ORIGINAL: não existia esta linha
            // Se numeroRemetente estiver vazio (simulação), a linha não aparece
            string linhaRemetente = string.IsNullOrEmpty(numeroRemetente)
                ? ""
                : $"Respondido para: {numeroRemetente}\n";

            if (resultado == "Permitido")
            {
                pnlStatus.FillColor = Color.FromArgb(46, 204, 113); // Verde
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "PERMITIDO";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Descontada: {tarifa.ToString("F2")} Kz\n" +
                                       $"Novo Saldo: {saldoActual.ToString("F2")} Kz\n" +
                                       linhaRemetente +
                                       $"Status: Transação concluída com sucesso.";
            }
            else if (resultado == "Negado")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Saldo Insuficiente)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       $"Tarifa Solicitada: {tarifa.ToString("F2")} Kz\n" +
                                       linhaRemetente +
                                       $"Status: Saldo insuficiente no cartão.";
            }
            else if (resultado == "Inactivo")
            {
                pnlStatus.FillColor = Color.FromArgb(231, 76, 60); // Vermelho
                lblStatusTitle.ForeColor = Color.White;
                lblStatusTitle.Text = "NEGADO (Cartão Inativo)";
                lblStatusDetail.ForeColor = Color.White;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       linhaRemetente +
                                       $"Status: O cartão encontra-se no estado 'Inactivo'.";
            }
            else if (resultado == "NaoEncontrado")
            {
                pnlStatus.FillColor = Color.FromArgb(241, 196, 15); // Amarelo
                lblStatusTitle.ForeColor = Color.Black;
                lblStatusTitle.Text = "NÃO ENCONTRADO";
                lblStatusDetail.ForeColor = Color.Black;
                lblStatusDetail.Text = $"Hora: {timeStr}\n" +
                                       $"UID: {uid}\n" +
                                       linhaRemetente +
                                       $"Status: Cartão não cadastrado no sistema.";
            }
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            // Abre o histórico como modal
            using (Historico hist = new Historico())
            {
                hist.ShowDialog();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desliga a porta ao fechar
            gsmService.FecharConexao();
            base.OnFormClosing(e);
        }
    }
}