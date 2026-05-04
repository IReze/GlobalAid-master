using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GlobalAid.Shared.Models.Response;
using GlobalAid.Shared.Models.Request;

namespace GlobalAid.Shared.Data
{
    public class SyncApiService
    {
        // En Blazor, HttpClient se suele inyectar, pero para mantener tu arquitectura simple:
        private static readonly HttpClient client = new HttpClient();

        // ── LA URL REAL DE TU API ──
        private readonly string API_ENDPOINT = "https://illicitly-outboard-rubdown.ngrok-free.dev/api/Main/RecibirSincronizacion";
        public async Task<Apiresponse<SyncIdsRequest>> EnviarDatosNube(SyncResponse payload)
        {
            var response = new Apiresponse<SyncIdsRequest>();

            try
            {
                // 1. Armamos el paquete JSON
                var jsonPayload = JsonContent.Create(payload);

                // 2. Hacemos la llamada POST a la API en la nube
                var apiResult = await client.PostAsync(API_ENDPOINT, jsonPayload);

                // 3. Validar si la petición fue exitosa (HTTP 200 OK)
                if (apiResult.IsSuccessStatusCode)
                {
                    // La API de la nube devuelve un Apiresponse<SyncIdsRequest>, así que lo leemos tal cual
                    var resultData = await apiResult.Content.ReadFromJsonAsync<Apiresponse<SyncIdsRequest>>();

                    if (resultData != null)
                    {
                        return resultData; // Retornamos la respuesta íntegra que mandó la nube
                    }
                    else
                    {
                        response.Exito = false;
                        response.Mensaje = "La API respondió con éxito pero el contenido estaba vacío.";
                    }
                }
                else
                {
                    // Si la API mandó un BadRequest (400) o un InternalServerError (500)
                    // intentamos leer el mensaje de error que tú mismo programaste en el Controlador
                    try
                    {
                        var errorData = await apiResult.Content.ReadFromJsonAsync<Apiresponse<SyncIdsRequest>>();
                        response.Exito = false;
                        response.Mensaje = errorData?.Mensaje ?? $"Error del servidor en la nube: {apiResult.StatusCode}";
                    }
                    catch
                    {
                        response.Exito = false;
                        response.Mensaje = $"El servidor respondió con código {apiResult.StatusCode}. No se pudo leer el detalle exacto.";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                // Error clásico si la API está apagada o no hay internet
                response.Exito = false;
                response.Mensaje = "Error de red al conectar con la nube. Verifique si la API está ejecutándose. Detalle: " + ex.Message;
            }
            catch (Exception ex)
            {
                response.Exito = false;
                response.Mensaje = "Error inesperado en el cliente HTTP al enviar los datos: " + ex.Message;
            }

            return response;
        }
    }
}