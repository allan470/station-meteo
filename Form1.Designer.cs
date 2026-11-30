namespace station_météo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblVille = new Label();
            txtVille = new TextBox();
            btnAjouter = new Button();
            btnSupprimer = new Button();
            btnActualiser = new Button();
            btnAnnuler = new Button();
            lblMode = new Label();
            radioParallele = new RadioButton();
            radioSequentiel = new RadioButton();
            lblAppels = new Label();
            numMax = new NumericUpDown();
            checkAuto = new CheckBox();
            dgvVilles = new DataGridView();
            colVille = new DataGridViewTextBoxColumn();
            colTemperature = new DataGridViewTextBoxColumn();
            colVent = new DataGridViewTextBoxColumn();
            colHumidite = new DataGridViewTextBoxColumn();
            colStatut = new DataGridViewTextBoxColumn();
            lblProgression = new Label();
            progressBar = new ProgressBar();
            lblTemps = new Label();
            statusStrip = new StatusStrip();
            lblMaj = new ToolStripStatusLabel();
            lblMessage = new ToolStripStatusLabel();
            lnkOpenMeteo = new ToolStripStatusLabel();
            timerAuto = new System.Windows.Forms.Timer(components);
            timerChrono = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)numMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVilles).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // lblVille
            // 
            lblVille.AutoSize = true;
            lblVille.ForeColor = SystemColors.GrayText;
            lblVille.Location = new Point(20, 12);
            lblVille.Name = "lblVille";
            lblVille.Size = new Size(29, 15);
            lblVille.TabIndex = 0;
            lblVille.Text = "Ville";
            // 
            // txtVille
            // 
            txtVille.Location = new Point(20, 30);
            txtVille.Name = "txtVille";
            txtVille.PlaceholderText = "Ex. : Amiens";
            txtVille.Size = new Size(230, 23);
            txtVille.TabIndex = 1;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(262, 29);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(80, 25);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(352, 29);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(150, 25);
            btnSupprimer.TabIndex = 3;
            btnSupprimer.Text = "Supprimer la sélection";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActualiser.BackColor = Color.FromArgb(0, 103, 192);
            btnActualiser.FlatAppearance.BorderSize = 0;
            btnActualiser.FlatStyle = FlatStyle.Flat;
            btnActualiser.ForeColor = Color.White;
            btnActualiser.Location = new Point(765, 29);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(100, 25);
            btnActualiser.TabIndex = 4;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = false;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnnuler.Location = new Point(875, 29);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 25);
            btnAnnuler.TabIndex = 5;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.ForeColor = SystemColors.GrayText;
            lblMode.Location = new Point(20, 68);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(38, 15);
            lblMode.TabIndex = 6;
            lblMode.Text = "Mode";
            // 
            // radioParallele
            // 
            radioParallele.AutoSize = true;
            radioParallele.Checked = true;
            radioParallele.Location = new Point(66, 66);
            radioParallele.Name = "radioParallele";
            radioParallele.Size = new Size(158, 19);
            radioParallele.TabIndex = 7;
            radioParallele.TabStop = true;
            radioParallele.Text = "Parallèle (Task.WhenAll)";
            radioParallele.UseVisualStyleBackColor = true;
            // 
            // radioSequentiel
            // 
            radioSequentiel.AutoSize = true;
            radioSequentiel.Location = new Point(240, 66);
            radioSequentiel.Name = "radioSequentiel";
            radioSequentiel.Size = new Size(79, 19);
            radioSequentiel.TabIndex = 8;
            radioSequentiel.Text = "Séquentiel";
            radioSequentiel.UseVisualStyleBackColor = true;
            // 
            // lblAppels
            // 
            lblAppels.AutoSize = true;
            lblAppels.Location = new Point(340, 68);
            lblAppels.Name = "lblAppels";
            lblAppels.Size = new Size(129, 15);
            lblAppels.TabIndex = 9;
            lblAppels.Text = "Appels simultanés max";
            // 
            // numMax
            // 
            numMax.Location = new Point(480, 64);
            numMax.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numMax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMax.Name = "numMax";
            numMax.Size = new Size(50, 23);
            numMax.TabIndex = 10;
            numMax.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // checkAuto
            // 
            checkAuto.AutoSize = true;
            checkAuto.Location = new Point(560, 67);
            checkAuto.Name = "checkAuto";
            checkAuto.Size = new Size(153, 19);
            checkAuto.TabIndex = 11;
            checkAuto.Text = "Actualisation auto (60 s)";
            checkAuto.UseVisualStyleBackColor = true;
            checkAuto.CheckedChanged += checkAuto_CheckedChanged;
            // 
            // dgvVilles
            // 
            dgvVilles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVilles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVilles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVilles.Columns.AddRange(new DataGridViewColumn[] { colVille, colTemperature, colVent, colHumidite, colStatut });
            dgvVilles.Location = new Point(12, 100);
            dgvVilles.Name = "dgvVilles";
            dgvVilles.Size = new Size(936, 430);
            dgvVilles.TabIndex = 12;
            // 
            // colVille
            // 
            colVille.FillWeight = 20F;
            colVille.HeaderText = "Ville";
            colVille.Name = "colVille";
            colVille.ReadOnly = true;
            // 
            // colTemperature
            // 
            colTemperature.FillWeight = 20F;
            colTemperature.HeaderText = "Température (°C)";
            colTemperature.Name = "colTemperature";
            colTemperature.ReadOnly = true;
            // 
            // colVent
            // 
            colVent.FillWeight = 15F;
            colVent.HeaderText = "Vent (km/h)";
            colVent.Name = "colVent";
            colVent.ReadOnly = true;
            // 
            // colHumidite
            // 
            colHumidite.FillWeight = 15F;
            colHumidite.HeaderText = "Humidité (%)";
            colHumidite.Name = "colHumidite";
            colHumidite.ReadOnly = true;
            // 
            // colStatut
            // 
            colStatut.FillWeight = 30F;
            colStatut.HeaderText = "Statut";
            colStatut.Name = "colStatut";
            colStatut.ReadOnly = true;
            // 
            // lblProgression
            // 
            lblProgression.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblProgression.AutoSize = true;
            lblProgression.Location = new Point(12, 546);
            lblProgression.Name = "lblProgression";
            lblProgression.Size = new Size(140, 15);
            lblProgression.TabIndex = 13;
            lblProgression.Text = "Progression : 0 / 10 villes";
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(190, 543);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(560, 20);
            progressBar.TabIndex = 14;
            // 
            // lblTemps
            // 
            lblTemps.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTemps.Location = new Point(768, 546);
            lblTemps.Name = "lblTemps";
            lblTemps.Size = new Size(180, 15);
            lblTemps.TabIndex = 15;
            lblTemps.Text = "Temps écoulé : 0,0 s";
            lblTemps.TextAlign = ContentAlignment.MiddleRight;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblMaj, lblMessage, lnkOpenMeteo });
            statusStrip.Location = new Point(0, 578);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(960, 22);
            statusStrip.TabIndex = 16;
            // 
            // lblMaj
            // 
            lblMaj.Name = "lblMaj";
            lblMaj.Size = new Size(150, 17);
            lblMaj.Text = "Dernière mise à jour : —";
            // 
            // lblMessage
            // 
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(600, 17);
            lblMessage.Spring = true;
            // 
            // lnkOpenMeteo
            // 
            lnkOpenMeteo.IsLink = true;
            lnkOpenMeteo.Name = "lnkOpenMeteo";
            lnkOpenMeteo.Size = new Size(185, 17);
            lnkOpenMeteo.Text = "Weather data by Open-Meteo.com";
            lnkOpenMeteo.Click += lnkOpenMeteo_Click;
            // 
            // timerAuto
            // 
            timerAuto.Interval = 60000;
            timerAuto.Tick += timerAuto_Tick;
            // 
            // timerChrono
            // 
            timerChrono.Interval = 100;
            timerChrono.Tick += timerChrono_Tick;
            // 
            // Form1
            // 
            AcceptButton = btnAjouter;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 600);
            Controls.Add(statusStrip);
            Controls.Add(lblTemps);
            Controls.Add(progressBar);
            Controls.Add(lblProgression);
            Controls.Add(dgvVilles);
            Controls.Add(checkAuto);
            Controls.Add(numMax);
            Controls.Add(lblAppels);
            Controls.Add(radioSequentiel);
            Controls.Add(radioParallele);
            Controls.Add(lblMode);
            Controls.Add(btnAnnuler);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(txtVille);
            Controls.Add(lblVille);
            MinimumSize = new Size(900, 460);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Station météo multi-villes";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)numMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVilles).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVille;
        private TextBox txtVille;
        private Button btnAjouter;
        private Button btnSupprimer;
        private Button btnActualiser;
        private Button btnAnnuler;
        private Label lblMode;
        private RadioButton radioParallele;
        private RadioButton radioSequentiel;
        private Label lblAppels;
        private NumericUpDown numMax;
        private CheckBox checkAuto;
        private DataGridView dgvVilles;
        private DataGridViewTextBoxColumn colVille;
        private DataGridViewTextBoxColumn colTemperature;
        private DataGridViewTextBoxColumn colVent;
        private DataGridViewTextBoxColumn colHumidite;
        private DataGridViewTextBoxColumn colStatut;
        private Label lblProgression;
        private ProgressBar progressBar;
        private Label lblTemps;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblMaj;
        private ToolStripStatusLabel lblMessage;
        private ToolStripStatusLabel lnkOpenMeteo;
        private System.Windows.Forms.Timer timerAuto;
        private System.Windows.Forms.Timer timerChrono;
    }
}
