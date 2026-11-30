using System.Text.Json.Serialization;

namespace station_météo
{
    // ───────── Étape 1 : classes qui représentent la réponse JSON d'Open-Meteo ─────────

    internal class MeteoReponse
    {
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
        [JsonPropertyName("current_units")] public MeteoUnites? CurrentUnits { get; set; }
        [JsonPropertyName("current")] public MeteoCourant? Current { get; set; }
    }

    /// <summary>Objet "current" : les valeurs mesurées à l'instant T.</summary>
    internal class MeteoCourant
    {
        [JsonPropertyName("time")] public string Heure { get; set; } = "";
        [JsonPropertyName("interval")] public int Intervalle { get; set; }
        [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double Vent { get; set; }
        [JsonPropertyName("relative_humidity_2m")] public double Humidite { get; set; }
        [JsonPropertyName("weather_code")] public int CodeMeteo { get; set; }
    }

    /// <summary>Objet "current_units" : les unités de chaque valeur (°C, km/h, %, wmo code).</summary>
    internal class MeteoUnites
    {
        [JsonPropertyName("temperature_2m")] public string Temperature { get; set; } = "";
        [JsonPropertyName("wind_speed_10m")] public string Vent { get; set; } = "";
        [JsonPropertyName("relative_humidity_2m")] public string Humidite { get; set; } = "";
        [JsonPropertyName("weather_code")] public string CodeMeteo { get; set; } = "";
    }

    // ───────── Étape 7 : API de géocodage ─────────

    internal class GeocodageReponse
    {
        [JsonPropertyName("results")] public List<GeocodageResultat>? Resultats { get; set; }
    }

    internal class GeocodageResultat
    {
        [JsonPropertyName("name")] public string Nom { get; set; } = "";
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
        [JsonPropertyName("country")] public string? Pays { get; set; }
    }

    // ───────── Résultat d'une ville, stocké dans le ConcurrentDictionary (étape 6) ─────────

    internal enum StatutVille { EnAttente, EnCours, Termine, Erreur, Annule }

    /// <summary>
    /// Record immuable : on remplace l'objet entier dans le dictionnaire, jamais de modification partielle
    /// (un lecteur ne peut donc pas voir un résultat "à moitié écrit").
    /// </summary>
    internal sealed record ResultatMeteo(
        StatutVille Statut,
        double? Temperature = null,
        double? Vent = null,
        double? Humidite = null,
        string? Message = null);
}
