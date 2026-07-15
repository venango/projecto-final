using System;

namespace TAXILOT_VLIDATION_windowsForm
{
    public class ValidadorCartao
    {
        public string ValidarCartao(string uid, decimal tarifa, int idUsuario)
        {
            // Orquestra a lógica chamando a base de dados
            return DatabaseHelper.ValidarCartaoEProcessar(uid, tarifa, idUsuario);
        }
    }
}
