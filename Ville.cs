namespace station_météo
{
    internal class Ville
    {
        public string Nom { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        /// <summary>
        /// Vrai si le géocodage n'a trouvé aucune ville pour ce nom (bonus étape 7).
        /// </summary>
        public bool Introuvable { get; set; }

        public Ville(string nom, double latitude, double longitude)
        {
            this.Nom = nom;
            this.Latitude = latitude;
            this.Longitude = longitude;
        }
    }
}
