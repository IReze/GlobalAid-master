using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace GlobalAid.Shared.Helpers
{
    public static class LoggerForense
    {
        // Llave secreta para firmar el log (no debe exponerse)
        private static readonly string SECRET_SALT = "Gl0b4lA1d_F0r3ns1c_2026!";

        public static void RegistrarEvento(string usuario, string accion, string resultado, string ip = "127.0.0.1")
        {
            try
            {
                // Ruta: Carpeta Descargas del usuario actual
                string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                string logFilePath = Path.Combine(downloadsPath, "GlobalAid_ForensicLog.log");

                // Formato ISO 8601 en UTC
                string fechaUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

                // Estructura del Log
                string logRaw = $"{fechaUtc} | USER:{usuario} | IP:{ip} | ACTION:{accion} | RESULT:{resultado}";

                // Firma digital para inmutabilidad
                string firmaDigital = GenerarFirmaDigital(logRaw);

                // Línea final a guardar
                string logFinal = $"{logRaw} | SIGN:{firmaDigital}{Environment.NewLine}";

                // Guardar en archivo independiente
                File.AppendAllText(logFilePath, logFinal);
            }
            catch (Exception ex)
            {
                // Un error también es un evento importante, idealmente esto iría al Visor de Eventos de Windows
                Console.WriteLine($"Error crítico al escribir log forense: {ex.Message}");
            }
        }

        private static string GenerarFirmaDigital(string contenido)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SECRET_SALT)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(contenido));
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}