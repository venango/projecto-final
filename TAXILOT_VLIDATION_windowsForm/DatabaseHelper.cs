using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TAXILOT_VLIDATION_windowsForm
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = 
            ConfigurationManager.ConnectionStrings["DbConnection"]?.ConnectionString;

        public static bool Login(string login, string senha)
        {
            if (string.IsNullOrEmpty(ConnectionString))
                throw new InvalidOperationException("String de conexão 'DbConnection' não configurada no App.config.");

            using (var conn = new SqlConnection(ConnectionString))
            {
                const string query = @"
                    SELECT ID_Usuario, usuario_Nome, Nivel_Acesso 
                    FROM Usuario 
                    WHERE usuario_Login = @login AND usuario_Senha = @senha";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@login", SqlDbType.VarChar).Value = login;
                    cmd.Parameters.Add("@senha", SqlDbType.VarChar).Value = senha;

                    try
                    {
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]);
                                Session.Nome = reader["usuario_Nome"].ToString();
                                Session.Nivel_Acesso = reader["Nivel_Acesso"].ToString();
                                return true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Erro no Login: " + ex.Message);
                        throw;
                    }
                }
            }
            return false;
        }

        public static string ValidarCartaoEProcessar(string uid, decimal tarifa, int idUsuario)
        {
            if (string.IsNullOrEmpty(ConnectionString))
                throw new InvalidOperationException("String de conexão 'DbConnection' não configurada.");

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        // 1. Consulta o cartão pelo UID
                        const string queryCartao = "SELECT ID_Cartao, Saldo, Estado FROM Cartao WHERE UID = @uid";
                        int idCartao = 0;
                        decimal saldo = 0;
                        string estado = string.Empty;
                        bool cartaoExiste = false;

                        using (var cmdCartao = new SqlCommand(queryCartao, conn, transaction))
                        {
                            cmdCartao.Parameters.Add("@uid", SqlDbType.VarChar).Value = uid;
                            using (var reader = cmdCartao.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    idCartao = Convert.ToInt32(reader["ID_Cartao"]);
                                    saldo = Convert.ToDecimal(reader["Saldo"]);
                                    estado = reader["Estado"].ToString();
                                    cartaoExiste = true;
                                }
                            }
                        }

                        // 2. Se não encontrado → não regista nada no banco de dados, apenas retorna 'NaoEncontrado'
                        if (!cartaoExiste)
                        {
                            transaction.Rollback(); // Nenhuma alteração feita
                            return "NaoEncontrado";
                        }

                        var dataHora = DateTime.Now;

                        // 3. Se Estado = 'Inactivo' → regista na Validacao com resultado 'Inactivo'. Não faz desconto.
                        if (estado.Equals("Inactivo", StringComparison.OrdinalIgnoreCase))
                        {
                            const string insertValidacao = @"
                                INSERT INTO Validacao (ID_Cartao, ID_Usuario, Data_Hora, Valor_Descontado, Resultado) 
                                VALUES (@idCartao, @idUsuario, @dataHora, 0, 'Inactivo')";
                            
                            using (var cmdInsert = new SqlCommand(insertValidacao, conn, transaction))
                            {
                                cmdInsert.Parameters.Add("@idCartao", SqlDbType.Int).Value = idCartao;
                                cmdInsert.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                                cmdInsert.Parameters.Add("@dataHora", SqlDbType.DateTime).Value = dataHora;
                                cmdInsert.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            return "Inactivo";
                        }

                        // 4. Se Estado = 'Activo' e Saldo < tarifa → regista com resultado 'Negado'. Não faz desconto.
                        if (estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) && saldo < tarifa)
                        {
                            const string insertValidacao = @"
                                INSERT INTO Validacao (ID_Cartao, ID_Usuario, Data_Hora, Valor_Descontado, Resultado) 
                                VALUES (@idCartao, @idUsuario, @dataHora, 0, 'Negado')";
                            
                            using (var cmdInsert = new SqlCommand(insertValidacao, conn, transaction))
                            {
                                cmdInsert.Parameters.Add("@idCartao", SqlDbType.Int).Value = idCartao;
                                cmdInsert.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                                cmdInsert.Parameters.Add("@dataHora", SqlDbType.DateTime).Value = dataHora;
                                cmdInsert.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            return "Negado";
                        }

                        // 5. Se Estado = 'Activo' e Saldo >= tarifa → desconta o saldo, actualiza Cartao, regista Validacao
                        if (estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) && saldo >= tarifa)
                        {
                            // Actualizar o cartão
                            const string updateCartao = "UPDATE Cartao SET Saldo = Saldo - @tarifa WHERE ID_Cartao = @idCartao";
                            using (var cmdUpdate = new SqlCommand(updateCartao, conn, transaction))
                            {
                                cmdUpdate.Parameters.Add("@tarifa", SqlDbType.Decimal).Value = tarifa;
                                cmdUpdate.Parameters.Add("@idCartao", SqlDbType.Int).Value = idCartao;
                                cmdUpdate.ExecuteNonQuery();
                            }

                            // Registar a validação
                            const string insertValidacao = @"
                                INSERT INTO Validacao (ID_Cartao, ID_Usuario, Data_Hora, Valor_Descontado, Resultado) 
                                VALUES (@idCartao, @idUsuario, @dataHora, @tarifa, 'Permitido')";
                            
                            using (var cmdInsert = new SqlCommand(insertValidacao, conn, transaction))
                            {
                                cmdInsert.Parameters.Add("@idCartao", SqlDbType.Int).Value = idCartao;
                                cmdInsert.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                                cmdInsert.Parameters.Add("@dataHora", SqlDbType.DateTime).Value = dataHora;
                                cmdInsert.Parameters.Add("@tarifa", SqlDbType.Decimal).Value = tarifa;
                                cmdInsert.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            return "Permitido";
                        }

                        // Caso de segurança se o estado for outro não reconhecido
                        transaction.Rollback();
                        return "Negado";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        System.Diagnostics.Debug.WriteLine("Erro na validação do cartão: " + ex.Message);
                        throw;
                    }
                }
            }
        }

        public static decimal ObterSaldoCartao(string uid)
        {
            if (string.IsNullOrEmpty(ConnectionString))
                throw new InvalidOperationException("String de conexão 'DbConnection' não configurada.");

            using (var conn = new SqlConnection(ConnectionString))
            {
                const string query = "SELECT Saldo FROM Cartao WHERE UID = @uid";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@uid", SqlDbType.VarChar).Value = uid;
                    try
                    {
                        conn.Open();
                        object res = cmd.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            return Convert.ToDecimal(res);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Erro ao obter saldo: " + ex.Message);
                    }
                }
            }
            return 0;
        }
    }
}
