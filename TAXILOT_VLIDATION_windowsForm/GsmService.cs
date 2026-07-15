/*using System;
using System.IO.Ports;
using System.Text;

namespace TAXILOT_VLIDATION_windowsForm
{
    public class GsmService
    {
        private SerialPort serialPort;
        private StringBuilder rxBuffer = new StringBuilder();
        private bool waitingForSmsBody = false;

        public event Action<string, decimal> MessageReceived;

        public bool IsOpen => serialPort != null && serialPort.IsOpen;

        public string PortName => serialPort?.PortName ?? string.Empty;

        public void AbrirConexao(string porta, int baudRate)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                FecharConexao();
            }

            serialPort = new SerialPort(porta, baudRate, Parity.None, 8, StopBits.One);
            serialPort.ReadTimeout = 2000;
            serialPort.WriteTimeout = 2000;
            serialPort.Encoding = Encoding.ASCII;
            serialPort.DataReceived += OnDataReceived;

            serialPort.Open();
            rxBuffer.Clear();
            waitingForSmsBody = false;
        }

        public void FecharConexao()
        {
            if (serialPort != null)
            {
                try
                {
                    serialPort.DataReceived -= OnDataReceived;
                    if (serialPort.IsOpen)
                    {
                        serialPort.Close();
                    }
                    serialPort.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro ao fechar conexao: " + ex.Message);
                }
                finally
                {
                    serialPort = null;
                }
            }
        }

        public void EnviarMensagem(string numero, string mensagem)
        {
            if (serialPort == null || !serialPort.IsOpen)
                throw new InvalidOperationException("Porta serial não está aberta.");

            try
            {
                // Entrar em modo de texto SMS
                serialPort.Write("AT+CMGF=1\r");
                System.Threading.Thread.Sleep(300);

                // Enviar comando para enviar SMS
                serialPort.Write($"AT+CMGS=\"{numero}\"\r");
                System.Threading.Thread.Sleep(500); // Tempo para o modem responder com '>'

                // Enviar o corpo da mensagem e terminar com Ctrl+Z (char 26)
                serialPort.Write(mensagem + (char)26);
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao enviar SMS: " + ex.Message);
                throw;
            }
        }

        public void EnviarRespostaRaw(string data)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    serialPort.Write(data);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro ao enviar dados raw: " + ex.Message);
                }
            }
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (serialPort == null || !serialPort.IsOpen) return;

            try
            {
                string incoming = serialPort.ReadExisting();
                rxBuffer.Append(incoming);

                string content = rxBuffer.ToString();
                
                // Processa linhas completas
                int lineEndIndex;
                while ((lineEndIndex = GetFirstLineEndIndex(content)) != -1)
                {
                    int delimiterLength = 1;
                    if (lineEndIndex < content.Length - 1 && content[lineEndIndex] == '\r' && content[lineEndIndex + 1] == '\n')
                    {
                        delimiterLength = 2;
                    }

                    string line = content.Substring(0, lineEndIndex).Trim();
                    content = content.Substring(lineEndIndex + delimiterLength);
                    
                    rxBuffer.Clear();
                    rxBuffer.Append(content);

                    if (!string.IsNullOrEmpty(line))
                    {
                        ProcessLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao processar recepção serial: " + ex.Message);
            }
        }

        private int GetFirstLineEndIndex(string text)
        {
            int indexR = text.IndexOf('\r');
            int indexN = text.IndexOf('\n');

            if (indexR == -1) return indexN;
            if (indexN == -1) return indexR;

            return Math.Min(indexR, indexN);
        }

        private void ProcessLine(string line)
        {
            // Verifica se é o cabeçalho do SMS (+CMT)
            if (line.StartsWith("+CMT:", StringComparison.OrdinalIgnoreCase))
            {
                waitingForSmsBody = true;
                return;
            }

            if (waitingForSmsBody)
            {
                waitingForSmsBody = false;
                ParseAndTrigger(line);
                return;
            }

            // Formato direto: UID,TARIFA (deve conter vírgula e o segundo parâmetro deve ser numérico)
            if (line.Contains(","))
            {
                ParseAndTrigger(line);
            }
        }

        private void ParseAndTrigger(string line)
        {
            try
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string uid = parts[0].Trim();
                    string tarifaStr = parts[1].Trim();

                    // Converte para decimal usando InvariantCulture (ponto como separador)
                    if (decimal.TryParse(tarifaStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal tarifa))
                    {
                        MessageReceived?.Invoke(uid, tarifa);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao parsear dados: " + ex.Message);
            }
        }
    }
}


versão 1 do código, depois poderás apagar com segurança, já está no word!


*/



using System;
using System.IO.Ports;
using System.Text;

namespace TAXILOT_VLIDATION_windowsForm
{
    public class GsmService
    {
        private SerialPort serialPort;
        private StringBuilder rxBuffer = new StringBuilder();
        private bool waitingForSmsBody = false;

        // ── NOVO: guarda o número do remetente extraído do +CMT
        private string numeroRemetente = string.Empty;

        // ── ALTERADO: o evento agora passa também o número do remetente
        // ORIGINAL: public event Action<string, decimal> MessageReceived;
        public event Action<string, decimal, string> MessageReceived;

        public bool IsOpen => serialPort != null && serialPort.IsOpen;

        public string PortName => serialPort?.PortName ?? string.Empty;

        public void AbrirConexao(string porta, int baudRate)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                FecharConexao();
            }

            serialPort = new SerialPort(porta, baudRate, Parity.None, 8, StopBits.One);
            serialPort.ReadTimeout = 2000;
            serialPort.WriteTimeout = 2000;
            serialPort.Encoding = Encoding.ASCII;
            serialPort.DataReceived += OnDataReceived;

            serialPort.Open();
            rxBuffer.Clear();
            waitingForSmsBody = false;

            // ── NOVO: activa o modo de notificação de SMS recebidos (AT+CNMI)
            // Sem este comando o modem não mostra os SMS recebidos via +CMT na porta serial

            System.Threading.Thread.Sleep(500);
            serialPort.Write("AT+CMGF=1\r"); // modo texto
            System.Threading.Thread.Sleep(300);
            serialPort.Write("AT+CNMI=2,2,0,0,0\r"); // notifica SMS recebidos com +CMT
            System.Threading.Thread.Sleep(300);
        }

        public void FecharConexao()
        {
            if (serialPort != null)
            {
                try
                {
                    serialPort.DataReceived -= OnDataReceived;
                    if (serialPort.IsOpen)
                    {
                        serialPort.Close();
                    }
                    serialPort.Dispose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro ao fechar conexao: " + ex.Message);
                }
                finally
                {
                    serialPort = null;
                }
            }
        }

        public void EnviarMensagem(string numero, string mensagem)
        {
            if (serialPort == null || !serialPort.IsOpen)
                throw new InvalidOperationException("Porta serial não está aberta.");

            try
            {
                // Entrar em modo de texto SMS
                serialPort.Write("AT+CMGF=1\r");
                System.Threading.Thread.Sleep(300);

                // Enviar comando para enviar SMS para o número do remetente
                serialPort.Write($"AT+CMGS=\"{numero}\"\r");
                System.Threading.Thread.Sleep(500);

                // Enviar o corpo da mensagem e terminar com Ctrl+Z (char 26)
                serialPort.Write(mensagem + (char)26);
                System.Threading.Thread.Sleep(500);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao enviar SMS: " + ex.Message);
                throw;
            }
        }

        public void EnviarRespostaRaw(string data)
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    serialPort.Write(data);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Erro ao enviar dados raw: " + ex.Message);
                }
            }
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (serialPort == null || !serialPort.IsOpen) return;

            try
            {
                string incoming = serialPort.ReadExisting();
                rxBuffer.Append(incoming);

                string content = rxBuffer.ToString();

                int lineEndIndex;
                while ((lineEndIndex = GetFirstLineEndIndex(content)) != -1)
                {
                    int delimiterLength = 1;
                    if (lineEndIndex < content.Length - 1 &&
                        content[lineEndIndex] == '\r' &&
                        content[lineEndIndex + 1] == '\n')
                    {
                        delimiterLength = 2;
                    }

                    string line = content.Substring(0, lineEndIndex).Trim();
                    content = content.Substring(lineEndIndex + delimiterLength);

                    rxBuffer.Clear();
                    rxBuffer.Append(content);

                    if (!string.IsNullOrEmpty(line))
                    {
                        ProcessLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao processar recepção serial: " + ex.Message);
            }
        }

        private int GetFirstLineEndIndex(string text)
        {
            int indexR = text.IndexOf('\r');
            int indexN = text.IndexOf('\n');

            if (indexR == -1) return indexN;
            if (indexN == -1) return indexR;

            return Math.Min(indexR, indexN);
        }

        private void ProcessLine(string line)
        {
            // ── Detecta o cabeçalho SMS (+CMT)
            if (line.StartsWith("+CMT:", StringComparison.OrdinalIgnoreCase))
            {
                // ── NOVO: extrai o número do remetente do cabeçalho +CMT
                // Formato da linha: +CMT: "+244923000001","","26/06/15,16:24:33"
                // ORIGINAL: waitingForSmsBody = true; return;
                try
                {
                    var partes = line.Split('"');
                    // partes[0] = "+CMT: "
                    // partes[1] = "+244923000001"  ← número do remetente
                    if (partes.Length >= 2)
                    {
                        numeroRemetente = partes[1].Trim();
                    }
                }
                catch
                {
                    numeroRemetente = string.Empty;
                }

                waitingForSmsBody = true;
                return;
            }

            // ── Linha seguinte ao +CMT é o corpo do SMS
            if (waitingForSmsBody)
            {
                waitingForSmsBody = false;
                ParseAndTrigger(line);
                return;
            }

            // ── Formato directo para simulação: UID,TARIFA
            if (line.Contains(","))
            {
                // ── NOVO: no formato directo não há número de remetente
                // a resposta será enviada via EnviarRespostaRaw pela CentralValidacoes
                numeroRemetente = string.Empty;
                ParseAndTrigger(line);
            }
        }

        private void ParseAndTrigger(string line)
        {
            try
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string uid = parts[0].Trim();
                    string tarifaStr = parts[1].Trim();

                    if (decimal.TryParse(tarifaStr,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out decimal tarifa))
                    {
                        // ── ALTERADO: passa também o número do remetente
                        // ORIGINAL: MessageReceived?.Invoke(uid, tarifa);
                        MessageReceived?.Invoke(uid, tarifa, numeroRemetente);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao parsear dados: " + ex.Message);
            }
        }
    }
}

