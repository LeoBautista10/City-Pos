using ITNS.ERP.Services.Production.Dtos;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Production
{
    public interface IJarbossWebhookService
    {
        Task<bool> EnviarNotificacionAsync(PlaneacionRequest request);
        void SetCredentials(string ApiToken, string JarbossUrl, bool ProjectInProduction);
    }
    public class JarbossService : IJarbossWebhookService
    {

        //private readonly HttpClient _httpClient;

        private  string _ApiToken;
        private  string _JarbossUrl;
        private bool _ProjectInProduction;
        //private static readonly HttpClient client = new HttpClient();

        private static readonly HttpClient client = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

        private const bool ModoPrueba = true;

        public void SetCredentials(string ApiToken, string JarbossUrl, bool ProjectInProduction)
        {
            _ApiToken = EncryptionService.Decrypt(ApiToken); ;
            _JarbossUrl = JarbossUrl;
            _ProjectInProduction = ProjectInProduction;

        }

        /// FALTA IMPLEMETAR LA API DE JARBOSS 
        public async Task<bool> EnviarNotificacionAsync(PlaneacionRequest Data)
        {
            if (Data == null)
                return false;

            string json = JsonConvert.SerializeObject(Data);

            if (ModoPrueba)
            {
                Console.WriteLine("[PRUEBA] Notificación simulada:");
                Console.WriteLine(json);
                return true;
            }

            int intentos = 0;
            int maxIntentos = 5;

            while (intentos < maxIntentos)
            {
                try
                {
                    intentos++;

                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("x-api-key", _ApiToken);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(_JarbossUrl, content);

                    var responseBody = await response.Content.ReadAsStringAsync();

                    _Utils._Utilities.AddLog2(
                        $"Intento #{intentos} - Código HTTP: {(int)response.StatusCode} ({response.ReasonPhrase})"
                    );

                    _Utils._Utilities.AddLog2($"Response: {responseBody} - Folio {Data.Folio_Sale}");

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"[OK] Notificación enviada en intento {intentos}");
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    _Utils._Utilities.AddLog2(
                        $"[EXCEPTION] intento #{intentos}: {ex}"
                    );
                }

                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, intentos)));
            }

            Console.WriteLine("[ERROR] No se pudo enviar la notificación");
            return false;
        }
    }
}
