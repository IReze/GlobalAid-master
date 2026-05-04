using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace GlobalAid.Shared.Helpers
{
    public static class Contexto
    {
        private static IConfiguration _config;

        static Contexto()
        {
            // [RNF] Carga dinámica para evitar exposición de datos sensibles
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _config = builder.Build();
        }

        // [RF] Tiempos de espera configurables
        public static int SEGUNDOS_ESPERA =>
            int.TryParse(_config["Configuraciones:SegundosEspera"], out var segundos) ? segundos : 4;

        // [RNF] Cadena de conexión protegida fuera del código fuente
        public static string GLOBALDBCONEXION =>
            _config.GetConnectionString("GlobalAidDb") ?? string.Empty;
    }
}