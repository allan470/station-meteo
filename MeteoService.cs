using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace station_météo
{
    /// <summary>
    /// Accès à l'API Open-Meteo. Un SEUL HttpClient (champ static) pour toute l'application.
    /// </summary>
    internal static class MeteoService
    {
        private const bool UtiliserProxy = false; // false hors du lycée

        // Étape 3 : un seul HttpClient partagé.
        // Étape 6 : délai maximal de 5 secondes (TaskCanceledException si dépassé).
        private static readonly HttpClient Client = CreerClient();

        private static HttpClient CreerClient()
        {
            var handler = new HttpClientHandler();
            if (UtiliserProxy)
            {
                handler.Proxy = new WebProxy(new Uri("http://192.168.100.1:3128"))
                {
                    BypassProxyOnLocal = false,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential("awilloquet", "ZapperRemise36")
                };
                handler.UseProxy = true;
            }
            var http = new HttpClient(handler, disposeHandler: true)
            {
                Timeout = TimeSpan.FromSeconds(5)
            };
            http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            http.DefaultRequestHeaders.Add("User-Agent", "TP-StationMeteo-SIO");
            return http;
        }

        /// <summary>Étape 3 : retourne la météo actuelle d'une ville (un appel API par ville).</summary>
        public static async Task<MeteoReponse> GetMeteoAsync(Ville ville, CancellationToken ct = default)
        {
            // InvariantCulture obligatoire : en français, 50.176 serait écrit "50,176" et casserait l'URL.
            string lat = ville.Latitude.ToString(CultureInfo.InvariantCulture);
            string lon = ville.Longitude.ToString(CultureInfo.InvariantCulture);
            string url = "https://api.open-meteo.com/v1/forecast" +
                         $"?latitude={lat}&longitude={lon}" +
                         "&current=temperature_2m,wind_speed_10m,relative_humidity_2m,weather_code";

            string json = await LireAsync(url, ct).ConfigureAwait(false);

            var reponse = JsonSerializer.Deserialize<MeteoReponse>(json);
            if (reponse?.Current == null)
                throw new JsonException("Champ 'current' absent de la réponse.");
            return reponse;
        }

        /// <summary>Étape 7 (bonus) : retrouve latitude/longitude d'une ville à partir de son nom.</summary>
        public static async Task<GeocodageResultat?> RechercherVilleAsync(string nom, CancellationToken ct = default)
        {
            string url = "https://geocoding-api.open-meteo.com/v1/search" +
                         $"?name={Uri.EscapeDataString(nom)}&count=1&language=fr&format=json";

            string json = await LireAsync(url, ct).ConfigureAwait(false);

            var reponse = JsonSerializer.Deserialize<GeocodageReponse>(json);
            return reponse?.Resultats?.FirstOrDefault(); // pas de "results" dans le JSON = ville introuvable
        }

        /// <summary>GET + lecture du corps. Si le code HTTP n'est pas 2xx, lève une HttpRequestException lisible.</summary>
        private static async Task<string> LireAsync(string url, CancellationToken ct)
        {
            using var reponse = await Client.GetAsync(url, ct).ConfigureAwait(false);
            string corps = await reponse.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            if (!reponse.IsSuccessStatusCode)
            {
                // Open-Meteo répond par ex. HTTP 400 + {"error":true,"reason":"..."}
                string message = ExtraireRaison(corps) ?? reponse.ReasonPhrase ?? "erreur HTTP";
                throw new HttpRequestException(message, null, reponse.StatusCode);
            }
            return corps;
        }

        private static string? ExtraireRaison(string corps)
        {
            try
            {
                using var doc = JsonDocument.Parse(corps);
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty("reason", out var raison))
                    return raison.GetString();
            }
            catch (JsonException)
            {
                // corps non JSON (page HTML d'un proxy par exemple) : on ignore
            }
            return null;
        }
    }
}
