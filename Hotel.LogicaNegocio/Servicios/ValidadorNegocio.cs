using System.Net.Mail;
using System.Text;
using Hotel.Dominio.Enums;

namespace Hotel.LogicaNegocio.Servicios
{
    public static class ValidadorNegocio
    {
        public static string? NormalizarTipoDocumento(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            string normalizado = valor
                .Trim()
                .Normalize(NormalizationForm.FormC)
                .ToLowerInvariant()
                .Replace('é', 'e');

            return normalizado switch
            {
                "cedula" => TipoDocumentoConst.Cedula,
                "dni" => TipoDocumentoConst.DNI,
                "pasaporte" => TipoDocumentoConst.Pasaporte,
                _ => null
            };
        }

        public static bool EsEmailValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string limpio = email.Trim();
            if (limpio.Any(char.IsWhiteSpace))
                return false;

            if (!MailAddress.TryCreate(limpio, out MailAddress? mail))
                return false;

            if (!string.Equals(mail.Address, limpio, StringComparison.Ordinal))
                return false;

            string host = mail.Host;
            if (string.IsNullOrWhiteSpace(host) ||
                host.StartsWith('.') ||
                host.EndsWith('.') ||
                host.Contains("..", StringComparison.Ordinal))
                return false;

            int ultimoPunto = host.LastIndexOf('.');
            if (ultimoPunto <= 0 || ultimoPunto >= host.Length - 2)
                return false;

            string usuario = mail.User;
            if (string.IsNullOrWhiteSpace(usuario) ||
                usuario.StartsWith('.') ||
                usuario.EndsWith('.') ||
                usuario.Contains("..", StringComparison.Ordinal))
                return false;

            return true;
        }

        public static string? ValidarLongitud(string? valor, int max, string campo)
        {
            if (string.IsNullOrEmpty(valor))
                return null;

            if (valor.Trim().Length > max)
                return $"El campo '{campo}' no puede exceder los {max} caracteres.";

            return null;
        }

        public static string AnexarObservacionSegura(string? actual, string anexo, int max = 500)
        {
            if (max <= 0)
                return string.Empty;

            string actualLimpio = (actual ?? string.Empty).Trim();
            string anexoLimpio = (anexo ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(anexoLimpio))
                return actualLimpio.Length <= max ? actualLimpio : actualLimpio[..max].TrimEnd();

            if (string.IsNullOrEmpty(actualLimpio))
                return anexoLimpio.Length <= max ? anexoLimpio : anexoLimpio[..max].TrimEnd();

            if (actualLimpio.Length + 3 >= max)
                return actualLimpio.Length <= max ? actualLimpio : actualLimpio[..max].TrimEnd();

            string combinado = $"{actualLimpio} | {anexoLimpio}";
            return combinado.Length <= max ? combinado : combinado[..max].TrimEnd();
        }
    }
}
