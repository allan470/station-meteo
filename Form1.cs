using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;

namespace station_météo
{
    public partial class Form1 : Form
    {
        // ÉTAPE 2 (observation) : mettre à true pour voir ce qui se passe quand on bloque le thread de l'interface
        // avec .GetAwaiter().GetResult() (équivalent de .Result) en mode « Séquentiel » : la fenêtre se fige.
        // À remettre à false pour la version finale.
        private const bool ModeBloquantEtape2 = false;

        private readonly List<Ville> _villes = new();

        // Étape 6 : plusieurs tâches écrivent en même temps dans ce dictionnaire -> ConcurrentDictionary (clé : nom de la ville).
        private readonly ConcurrentDictionary<string, ResultatMeteo> _resultats = new();

        private CancellationTokenSource? _cts;      // étape 4
        private readonly Stopwatch _chrono = new(); // étape 2
        private bool _chargementEnCours;            // empêche deux chargements de se chevaucher (étape 6)
        private bool _ajoutEnCours;
        private int _terminees;                     // nombre de villes traitées (incrémenté avec Interlocked)

        public Form1()
        {
            InitializeComponent();
            ConfigurerGrille();

            foreach (var v in new[]
            {
                new Ville("Cambrai", 50.176, 3.234),
                new Ville("Lille", 50.629, 3.057),
                new Ville("Paris", 48.857, 2.352),
                new Ville("Lyon", 45.764, 4.836),
                new Ville("Marseille", 43.297, 5.370),
                new Ville("Bordeaux", 44.838, -0.579),
                new Ville("Toulouse", 43.605, 1.444),
                new Ville("Nantes", 47.218, -1.554),
                new Ville("Strasbourg", 48.573, 7.752),
                new Ville("Nice", 43.710, 7.262),
            })
            {
                _villes.Add(v);
                _resultats[v.Nom] = new ResultatMeteo(StatutVille.EnAttente);
                AjouterLigne(v);
            }

            MettreAJourProgression(0, _villes.Count);
            MettreAJourBoutons();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Actualisation (étapes 2 à 6)
        // ════════════════════════════════════════════════════════════════════

        // async void : acceptable ici car c'est un gestionnaire d'événement (personne ne peut "await" un événement).
        private async void btnActualiser_Click(object? sender, EventArgs e)
        {
            await ChargerAsync();
        }

        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            btnAnnuler.Enabled = false;
        }

        private async Task ChargerAsync()
        {
            if (_chargementEnCours || _ajoutEnCours) return; // pas de chevauchement

            _chargementEnCours = true;
            _cts = new CancellationTokenSource();            // un nouveau CTS à chaque actualisation
            CancellationToken ct = _cts.Token;

            bool sequentiel = radioSequentiel.Checked;
            int max = sequentiel ? 1 : (int)numMax.Value;    // séquentiel = 1 appel à la fois
            using var semaphore = new SemaphoreSlim(max, max); // étape 5

            List<Ville> villes = _villes.ToList();           // copie : la liste ne change pas pendant le chargement
            _terminees = 0;

            foreach (var v in villes)
            {
                _resultats[v.Nom] = new ResultatMeteo(StatutVille.EnAttente);
                RafraichirLigne(v.Nom);
            }

            progressBar.Maximum = Math.Max(1, villes.Count);
            progressBar.Value = 0;
            MettreAJourProgression(0, villes.Count);
            lblMessage.Text = "Chargement en cours…";
            MettreAJourBoutons();

            // Progress<int> créé ici, donc sur le thread de l'interface : il capture son SynchronizationContext
            // et exécute le callback sur ce thread -> on peut toucher à la ProgressBar sans Invoke.
            var progress = new Progress<int>(n => MettreAJourProgression(n, villes.Count));

            _chrono.Restart();
            timerChrono.Start();

            try
            {
                if (sequentiel)
                {
                    foreach (var v in villes)
                    {
                        if (ModeBloquantEtape2)
                            TraiterVilleAsync(v, semaphore, progress, ct).GetAwaiter().GetResult(); // fige l'interface
                        else
                            await TraiterVilleAsync(v, semaphore, progress, ct);
                    }
                }
                else
                {
                    // Une tâche par ville, toutes lancées d'un coup ; le sémaphore limite celles qui tournent vraiment.
                    List<Task> taches = villes.Select(v => TraiterVilleAsync(v, semaphore, progress, ct)).ToList();
                    await Task.WhenAll(taches);
                }
            }
            catch (Exception ex)
            {
                // Filet de sécurité : TraiterVilleAsync gère ses propres erreurs, on ne devrait jamais arriver ici.
                lblMessage.Text = "Erreur inattendue : " + ex.Message;
            }
            finally
            {
                _chrono.Stop();
                bool annule = ct.IsCancellationRequested;
                _cts?.Dispose();
                _cts = null;
                _chargementEnCours = false;

                if (!IsDisposed)
                {
                    timerChrono.Stop();
                    AfficherTemps();
                    TerminerChargement(villes, annule);
                    MettreAJourBoutons();
                }
            }
        }

        /// <summary>
        /// Traite UNE ville. Toutes les erreurs sont attrapées ici : une ville en erreur n'arrête jamais les autres,
        /// et Task.WhenAll ne reçoit jamais de tâche en échec.
        /// </summary>
        private async Task TraiterVilleAsync(Ville ville, SemaphoreSlim semaphore, IProgress<int> progress, CancellationToken ct)
        {
            ResultatMeteo resultat;
            bool acquis = false;
            try
            {
                if (ville.Introuvable)
                {
                    resultat = new ResultatMeteo(StatutVille.Erreur, Message: "ville introuvable");
                }
                else
                {
                    // Étape 5 : on attend une place (annulable). Pendant ce temps le statut reste "En attente".
                    await semaphore.WaitAsync(ct).ConfigureAwait(false);
                    acquis = true;

                    Publier(ville, new ResultatMeteo(StatutVille.EnCours));

                    MeteoReponse reponse = await MeteoService.GetMeteoAsync(ville, ct).ConfigureAwait(false);
                    MeteoCourant c = reponse.Current!;
                    resultat = new ResultatMeteo(StatutVille.Termine, c.Temperature, c.Vent, c.Humidite);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // Annulation demandée par l'utilisateur (bouton Annuler)
                resultat = new ResultatMeteo(StatutVille.Annule);
            }
            catch (TaskCanceledException)
            {
                // Annulation NON demandée par l'utilisateur = délai de 5 s du HttpClient dépassé
                resultat = new ResultatMeteo(StatutVille.Erreur, Message: "délai dépassé (5 s)");
            }
            catch (HttpRequestException ex)
            {
                string message = ex.StatusCode is { } code
                    ? $"HTTP {(int)code} ({ex.Message})"
                    : "réseau indisponible";
                resultat = new ResultatMeteo(StatutVille.Erreur, Message: message);
            }
            catch (JsonException)
            {
                resultat = new ResultatMeteo(StatutVille.Erreur, Message: "réponse illisible");
            }
            catch (Exception ex)
            {
                resultat = new ResultatMeteo(StatutVille.Erreur, Message: ex.Message);
            }
            finally
            {
                if (acquis) semaphore.Release(); // toujours libéré, même en cas d'erreur ou d'annulation
            }

            Publier(ville, resultat);

            if (resultat.Statut != StatutVille.Annule)
                progress.Report(Interlocked.Increment(ref _terminees)); // étape 4 : IProgress<int>
        }

        /// <summary>Range le résultat dans le dictionnaire (thread-safe) puis demande l'affichage au thread de l'interface.</summary>
        private void Publier(Ville ville, ResultatMeteo resultat)
        {
            _resultats[ville.Nom] = resultat;
            SurInterface(() => RafraichirLigne(ville.Nom));
        }

        private void SurInterface(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(action); }
            catch (InvalidOperationException) { /* fenêtre en cours de fermeture */ }
        }

        private void TerminerChargement(List<Ville> villes, bool annule)
        {
            int ok = 0, erreurs = 0, annules = 0;
            foreach (var v in villes)
            {
                if (!_resultats.TryGetValue(v.Nom, out var r)) continue;
                switch (r.Statut)
                {
                    case StatutVille.Termine: ok++; break;
                    case StatutVille.Erreur: erreurs++; break;
                    case StatutVille.Annule: annules++; break;
                }
            }

            double secondes = _chrono.Elapsed.TotalSeconds;
            if (annule)
            {
                lblMessage.Text = $"Chargement annulé : {ok} ville(s) terminée(s), {annules} annulée(s).";
            }
            else
            {
                lblMaj.Text = "Dernière mise à jour : " + DateTime.Now.ToString("HH:mm:ss");
                lblMessage.Text = erreurs == 0
                    ? $"Chargement terminé : {ok} ville(s) en {secondes:0.0} s."
                    : $"Chargement terminé : {ok} ville(s), {erreurs} erreur(s), en {secondes:0.0} s.";
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  Actualisation automatique (étape 6)
        // ════════════════════════════════════════════════════════════════════

        private void checkAuto_CheckedChanged(object? sender, EventArgs e)
        {
            timerAuto.Enabled = checkAuto.Checked;
        }

        private async void timerAuto_Tick(object? sender, EventArgs e)
        {
            // Si un chargement est déjà en cours, on saute ce tick : pas de chevauchement.
            if (!_chargementEnCours && !_ajoutEnCours)
                await ChargerAsync();
        }

        private void timerChrono_Tick(object? sender, EventArgs e)
        {
            AfficherTemps();
        }

        private void AfficherTemps()
        {
            lblTemps.Text = $"Temps écoulé : {_chrono.Elapsed.TotalSeconds:0.0} s";
        }

        // ════════════════════════════════════════════════════════════════════
        //  Ajouter / supprimer une ville (étape 7 : géocodage)
        // ════════════════════════════════════════════════════════════════════

        private async void btnAjouter_Click(object? sender, EventArgs e)
        {
            string saisie = txtVille.Text.Trim();
            if (saisie.Length == 0)
            {
                lblMessage.Text = "Saisissez le nom d'une ville.";
                return;
            }
            if (ExisteDeja(saisie))
            {
                lblMessage.Text = $"{saisie} est déjà dans la liste.";
                return;
            }

            _ajoutEnCours = true;
            MettreAJourBoutons();
            lblMessage.Text = "Recherche de la ville…";
            try
            {
                GeocodageResultat? trouvee = await MeteoService.RechercherVilleAsync(saisie);

                Ville ville;
                if (trouvee == null)
                {
                    // Ville inexistante : on l'ajoute quand même, en erreur (cf. maquette et test de l'étape 6)
                    ville = new Ville(saisie, 0, 0) { Introuvable = true };
                }
                else
                {
                    if (ExisteDeja(trouvee.Nom))
                    {
                        lblMessage.Text = $"{trouvee.Nom} est déjà dans la liste.";
                        return;
                    }
                    ville = new Ville(trouvee.Nom, trouvee.Latitude, trouvee.Longitude);
                }

                _villes.Add(ville);
                _resultats[ville.Nom] = ville.Introuvable
                    ? new ResultatMeteo(StatutVille.Erreur, Message: "ville introuvable")
                    : new ResultatMeteo(StatutVille.EnAttente);
                AjouterLigne(ville);
                MettreAJourProgression(0, _villes.Count);
                txtVille.Clear();
                lblMessage.Text = ville.Introuvable ? $"Ville « {saisie} » introuvable." : $"{ville.Nom} ajoutée.";
            }
            catch (TaskCanceledException)
            {
                lblMessage.Text = "Recherche impossible : délai dépassé (5 s).";
            }
            catch (HttpRequestException ex)
            {
                lblMessage.Text = "Recherche impossible : " + (ex.StatusCode is { } code ? $"HTTP {(int)code}" : "réseau indisponible");
            }
            catch (JsonException)
            {
                lblMessage.Text = "Recherche impossible : réponse illisible.";
            }
            finally
            {
                _ajoutEnCours = false;
                MettreAJourBoutons();
            }
        }

        private bool ExisteDeja(string nom)
        {
            return _villes.Any(v => string.Equals(v.Nom, nom, StringComparison.OrdinalIgnoreCase));
        }

        private void btnSupprimer_Click(object? sender, EventArgs e)
        {
            foreach (DataGridViewRow ligne in dgvVilles.SelectedRows.Cast<DataGridViewRow>().ToList())
            {
                string nom = (string?)ligne.Cells[colVille.Index].Value ?? "";
                _villes.RemoveAll(v => v.Nom == nom);
                _resultats.TryRemove(nom, out _);
                dgvVilles.Rows.Remove(ligne);
            }
            MettreAJourProgression(0, _villes.Count);
        }

        // ════════════════════════════════════════════════════════════════════
        //  Affichage
        // ════════════════════════════════════════════════════════════════════

        private void ConfigurerGrille()
        {
            dgvVilles.AllowUserToAddRows = false;
            dgvVilles.AllowUserToDeleteRows = false;
            dgvVilles.AllowUserToResizeRows = false;
            dgvVilles.ReadOnly = true;
            dgvVilles.RowHeadersVisible = false;
            dgvVilles.MultiSelect = true;
            dgvVilles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVilles.BackgroundColor = Color.White;
            dgvVilles.BorderStyle = BorderStyle.None;
            dgvVilles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVilles.GridColor = Color.FromArgb(235, 235, 235);
            dgvVilles.EnableHeadersVisualStyles = false;
            dgvVilles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVilles.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvVilles.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvVilles.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvVilles.ColumnHeadersDefaultCellStyle.Font = new Font(Font, FontStyle.Bold);
            dgvVilles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 250);
            dgvVilles.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvVilles.RowTemplate.Height = 28;
        }

        private void AjouterLigne(Ville v)
        {
            dgvVilles.Rows.Add(v.Nom, "—", "—", "—", "");
            RafraichirLigne(v.Nom);
        }

        /// <summary>Met à jour la ligne d'une ville à partir du dernier résultat stocké. Thread de l'interface uniquement.</summary>
        private void RafraichirLigne(string nom)
        {
            DataGridViewRow? ligne = dgvVilles.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (string?)r.Cells[colVille.Index].Value == nom);
            if (ligne == null || !_resultats.TryGetValue(nom, out var r)) return;

            ligne.Cells[colTemperature.Index].Value = r.Temperature is double t ? t.ToString("0.0") : "—";
            ligne.Cells[colVent.Index].Value = r.Vent is double w ? w.ToString("0") : "—";
            ligne.Cells[colHumidite.Index].Value = r.Humidite is double h ? h.ToString("0") : "—";

            (string texte, Color couleur) = r.Statut switch
            {
                StatutVille.Termine => ("● Terminé", Color.FromArgb(0, 110, 0)),        // vert
                StatutVille.EnCours => ("● En cours…", Color.FromArgb(0, 102, 204)),    // bleu
                StatutVille.EnAttente => ("● En attente", Color.FromArgb(89, 89, 89)),  // gris
                StatutVille.Annule => ("● Annulé", Color.FromArgb(89, 89, 89)),         // gris
                _ => ("● Erreur : " + r.Message, Color.FromArgb(190, 30, 30)),          // rouge
            };
            DataGridViewCell cellule = ligne.Cells[colStatut.Index];
            cellule.Value = texte;
            cellule.Style.ForeColor = couleur;
            cellule.Style.SelectionForeColor = couleur;
        }

        private void MettreAJourProgression(int n, int total)
        {
            progressBar.Maximum = Math.Max(1, total);
            progressBar.Value = Math.Min(n, progressBar.Maximum);
            lblProgression.Text = $"Progression : {n} / {total} villes";
        }

        private void MettreAJourBoutons()
        {
            bool libre = !_chargementEnCours && !_ajoutEnCours;
            btnActualiser.Enabled = libre;                       // désactivé pendant un chargement
            btnAnnuler.Enabled = _chargementEnCours;             // actif seulement pendant un chargement
            btnAjouter.Enabled = libre;
            btnSupprimer.Enabled = libre;
            radioParallele.Enabled = !_chargementEnCours;
            radioSequentiel.Enabled = !_chargementEnCours;
            numMax.Enabled = !_chargementEnCours;
        }

        private void lnkOpenMeteo_Click(object? sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://open-meteo.com") { UseShellExecute = true });
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            timerAuto.Stop();
            timerChrono.Stop();
            _cts?.Cancel(); // on arrête proprement les requêtes en cours
        }
    }
}
