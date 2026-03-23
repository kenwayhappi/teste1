namespace teste1
{
    partial class FormEtudiant
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabDashboard = new TabPage();
            lblPretsEnCoursTitre = new Label();
            lblPretsEnCours = new Label();
            lblAlerte = new Label();
            lblBienvenue = new Label();
            tabRechercheLivres = new TabPage();
            lblRechLivre = new Label();
            txtRechLivre = new TextBox();
            dgvLivresDispo = new DataGridView();
            tabMesPrets = new TabPage();
            dgvMesPrets = new DataGridView();
            tabProfil = new TabPage();
            lblNomProfil = new Label();
            txtNomProfil = new TextBox();
            lblEmailProfil = new Label();
            txtEmailProfil = new TextBox();
            lblNouveauMdp = new Label();
            txtNouveauMdp = new TextBox();
            btnEnregistrerProfil = new Button();
            btnDeconnexion = new Button();
            tabControl1.SuspendLayout();
            tabDashboard.SuspendLayout();
            tabRechercheLivres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivresDispo).BeginInit();
            tabMesPrets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMesPrets).BeginInit();
            tabProfil.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDashboard);
            tabControl1.Controls.Add(tabRechercheLivres);
            tabControl1.Controls.Add(tabMesPrets);
            tabControl1.Controls.Add(tabProfil);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(900, 600);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(lblPretsEnCoursTitre);
            tabDashboard.Controls.Add(lblPretsEnCours);
            tabDashboard.Controls.Add(lblAlerte);
            tabDashboard.Controls.Add(lblBienvenue);
            tabDashboard.Location = new Point(4, 29);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Size = new Size(892, 567);
            tabDashboard.TabIndex = 0;
            tabDashboard.Text = "Accueil";
            // 
            // lblPretsEnCoursTitre
            // 
            lblPretsEnCoursTitre.AutoSize = true;
            lblPretsEnCoursTitre.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPretsEnCoursTitre.Location = new Point(50, 80);
            lblPretsEnCoursTitre.Name = "lblPretsEnCoursTitre";
            lblPretsEnCoursTitre.Size = new Size(220, 28);
            lblPretsEnCoursTitre.Text = "Prêts en cours :";
            // 
            // lblPretsEnCours
            // 
            lblPretsEnCours.AutoSize = true;
            lblPretsEnCours.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPretsEnCours.ForeColor = Color.DodgerBlue;
            lblPretsEnCours.Location = new Point(50, 110);
            lblPretsEnCours.Name = "lblPretsEnCours";
            lblPretsEnCours.Size = new Size(40, 41);
            lblPretsEnCours.Text = "0";
            // 
            // lblAlerte
            // 
            lblAlerte.AutoSize = true;
            lblAlerte.Font = new Font("Segoe UI", 11F);
            lblAlerte.Location = new Point(50, 170);
            lblAlerte.Name = "lblAlerte";
            lblAlerte.Size = new Size(200, 20);
            lblAlerte.Text = "Aucun prêt urgent.";
            // 
            // lblBienvenue
            // 
            lblBienvenue.AutoSize = true;
            lblBienvenue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBienvenue.Location = new Point(50, 20);
            lblBienvenue.Name = "lblBienvenue";
            lblBienvenue.Size = new Size(300, 36);
            lblBienvenue.Text = "Bienvenue sur votre espace";
            // 
            // tabRechercheLivres
            // 
            tabRechercheLivres.Controls.Add(lblRechLivre);
            tabRechercheLivres.Controls.Add(txtRechLivre);
            tabRechercheLivres.Controls.Add(dgvLivresDispo);
            tabRechercheLivres.Location = new Point(4, 29);
            tabRechercheLivres.Name = "tabRechercheLivres";
            tabRechercheLivres.Size = new Size(892, 567);
            tabRechercheLivres.TabIndex = 1;
            tabRechercheLivres.Text = "Rechercher un livre";
            // 
            // lblRechLivre
            // 
            lblRechLivre.AutoSize = true;
            lblRechLivre.Location = new Point(30, 20);
            lblRechLivre.Name = "lblRechLivre";
            lblRechLivre.Size = new Size(89, 20);
            lblRechLivre.Text = "Rechercher :";
            // 
            // txtRechLivre
            // 
            txtRechLivre.Location = new Point(30, 45);
            txtRechLivre.Name = "txtRechLivre";
            txtRechLivre.Size = new Size(400, 27);
            txtRechLivre.TabIndex = 1;
            // 
            // dgvLivresDispo
            // 
            dgvLivresDispo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivresDispo.Location = new Point(30, 90);
            dgvLivresDispo.Name = "dgvLivresDispo";
            dgvLivresDispo.RowHeadersWidth = 51;
            dgvLivresDispo.Size = new Size(830, 450);
            dgvLivresDispo.TabIndex = 2;
            // 
            // tabMesPrets
            // 
            tabMesPrets.Controls.Add(dgvMesPrets);
            tabMesPrets.Location = new Point(4, 29);
            tabMesPrets.Name = "tabMesPrets";
            tabMesPrets.Size = new Size(892, 567);
            tabMesPrets.TabIndex = 2;
            tabMesPrets.Text = "Mes prêts";
            // 
            // dgvMesPrets
            // 
            dgvMesPrets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesPrets.Location = new Point(30, 30);
            dgvMesPrets.Name = "dgvMesPrets";
            dgvMesPrets.RowHeadersWidth = 51;
            dgvMesPrets.Size = new Size(830, 500);
            dgvMesPrets.TabIndex = 0;
            // 
            // tabProfil
            // 
            tabProfil.Controls.Add(lblNomProfil);
            tabProfil.Controls.Add(txtNomProfil);
            tabProfil.Controls.Add(lblEmailProfil);
            tabProfil.Controls.Add(txtEmailProfil);
            tabProfil.Controls.Add(lblNouveauMdp);
            tabProfil.Controls.Add(txtNouveauMdp);
            tabProfil.Controls.Add(btnEnregistrerProfil);
            tabProfil.Controls.Add(btnDeconnexion);
            tabProfil.Location = new Point(4, 29);
            tabProfil.Name = "tabProfil";
            tabProfil.Size = new Size(892, 567);
            tabProfil.TabIndex = 3;
            tabProfil.Text = "Mon profil";
            // 
            // lblNomProfil
            // 
            lblNomProfil.AutoSize = true;
            lblNomProfil.Location = new Point(200, 100);
            lblNomProfil.Name = "lblNomProfil";
            lblNomProfil.Size = new Size(49, 20);
            lblNomProfil.Text = "Nom :";
            // 
            // txtNomProfil
            // 
            txtNomProfil.Location = new Point(200, 125);
            txtNomProfil.Name = "txtNomProfil";
            txtNomProfil.Size = new Size(400, 27);
            txtNomProfil.TabIndex = 1;
            // 
            // lblEmailProfil
            // 
            lblEmailProfil.AutoSize = true;
            lblEmailProfil.Location = new Point(200, 170);
            lblEmailProfil.Name = "lblEmailProfil";
            lblEmailProfil.Size = new Size(53, 20);
            lblEmailProfil.Text = "Email :";
            // 
            // txtEmailProfil
            // 
            txtEmailProfil.Location = new Point(200, 195);
            txtEmailProfil.Name = "txtEmailProfil";
            txtEmailProfil.Size = new Size(400, 27);
            txtEmailProfil.TabIndex = 2;
            // 
            // lblNouveauMdp
            // 
            lblNouveauMdp.AutoSize = true;
            lblNouveauMdp.Location = new Point(200, 240);
            lblNouveauMdp.Name = "lblNouveauMdp";
            lblNouveauMdp.Size = new Size(168, 20);
            lblNouveauMdp.Text = "Nouveau mot de passe :";
            // 
            // txtNouveauMdp
            // 
            txtNouveauMdp.Location = new Point(200, 265);
            txtNouveauMdp.Name = "txtNouveauMdp";
            txtNouveauMdp.PasswordChar = '*';
            txtNouveauMdp.Size = new Size(400, 27);
            txtNouveauMdp.TabIndex = 3;
            // 
            // btnEnregistrerProfil
            // 
            btnEnregistrerProfil.BackColor = Color.RoyalBlue;
            btnEnregistrerProfil.FlatStyle = FlatStyle.Flat;
            btnEnregistrerProfil.ForeColor = Color.White;
            btnEnregistrerProfil.Location = new Point(200, 320);
            btnEnregistrerProfil.Name = "btnEnregistrerProfil";
            btnEnregistrerProfil.Size = new Size(250, 50);
            btnEnregistrerProfil.TabIndex = 4;
            btnEnregistrerProfil.Text = "Enregistrer modifications";
            btnEnregistrerProfil.UseVisualStyleBackColor = false;
            btnEnregistrerProfil.Click += btnEnregistrerProfil_Click;
            // 
            // btnDeconnexion
            // 
            btnDeconnexion.BackColor = Color.IndianRed;
            btnDeconnexion.FlatStyle = FlatStyle.Flat;
            btnDeconnexion.ForeColor = Color.White;
            btnDeconnexion.Location = new Point(200, 400);
            btnDeconnexion.Name = "btnDeconnexion";
            btnDeconnexion.Size = new Size(250, 50);
            btnDeconnexion.TabIndex = 5;
            btnDeconnexion.Text = "Se déconnecter";
            btnDeconnexion.UseVisualStyleBackColor = false;
            btnDeconnexion.Click += btnDeconnexion_Click;
            // 
            // FormEtudiant
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormEtudiant";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Espace Étudiant - Bibliothèque";
            tabControl1.ResumeLayout(false);
            tabDashboard.ResumeLayout(false);
            tabDashboard.PerformLayout();
            tabRechercheLivres.ResumeLayout(false);
            tabRechercheLivres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivresDispo).EndInit();
            tabMesPrets.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMesPrets).EndInit();
            tabProfil.ResumeLayout(false);
            tabProfil.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabDashboard, tabRechercheLivres, tabMesPrets, tabProfil;

        private Label lblPretsEnCoursTitre, lblPretsEnCours, lblAlerte, lblBienvenue;
        private Label lblRechLivre, lblNomProfil, lblEmailProfil, lblNouveauMdp;
        private TextBox txtRechLivre, txtNomProfil, txtEmailProfil, txtNouveauMdp;
        private DataGridView dgvLivresDispo, dgvMesPrets;
        private Button btnEnregistrerProfil, btnDeconnexion;
    }
}