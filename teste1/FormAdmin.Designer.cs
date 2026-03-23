namespace teste1
{
    partial class FormAdmin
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
            lblDashTitle = new Label();
            lblTotalLivres = new Label();
            lblTotalEtudiants = new Label();
            lblEnAttente = new Label();
            lblLivresEmpruntes = new Label();
            dgvTopLivres = new DataGridView();
            btnExportStats = new Button();
            tabEtudiants = new TabPage();
            btnRechercherEtudiants = new Button();
            lblRechEtud = new Label();
            txtRechEtud = new TextBox();
            dgvEtudiants = new DataGridView();
            btnValider = new Button();
            btnRefuser = new Button();
            lblAddEtud = new Label();
            lblMatEtud = new Label();
            txtMatEtud = new TextBox();
            lblNomEtud = new Label();
            txtNomEtud = new TextBox();
            lblEmailEtud = new Label();
            txtEmailEtud = new TextBox();
            lblMdpEtud = new Label();
            txtMdpEtud = new TextBox();
            btnAjouterEtudiant = new Button();
            tabLivres = new TabPage();
            lblRechLivre = new Label();
            txtRechLivre = new TextBox();
            dgvLivres = new DataGridView();
            btnRechercherLivres = new Button();
            lblTitreLivre = new Label();
            txtTitreLivre = new TextBox();
            lblAuteurLivre = new Label();
            txtAuteurLivre = new TextBox();
            lblISBNLivre = new Label();
            txtISBNLivre = new TextBox();
            lblExemplairesLivre = new Label();
            numExemplaires = new NumericUpDown();
            btnAjouterLivre = new Button();
            btnModifierLivre = new Button();
            btnSupprimerLivre = new Button();
            tabPrets = new TabPage();
            dgvPrets = new DataGridView();
            btnMarquerRetour = new Button();
            lblCreerPretTitle = new Label();
            lblMatPret = new Label();
            txtMatriculePret = new TextBox();
            dgvEtudRech = new DataGridView();
            lblEtudSel = new Label();
            lblEtudiantSelectionne = new Label();
            lblTitrePret = new Label();
            txtTitreLivrePret = new TextBox();
            dgvLivresDispo = new DataGridView();
            lblLivreSel = new Label();
            lblLivreSelectionne = new Label();
            btnCreerPret = new Button();
            tabProfil = new TabPage();
            lblNom = new Label();
            txtNom = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblMdp = new Label();
            txtMotDePasse = new TextBox();
            btnEnregistrerProfil = new Button();
            tabControl1.SuspendLayout();
            tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopLivres).BeginInit();
            tabEtudiants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).BeginInit();
            tabLivres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).BeginInit();
            tabPrets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEtudRech).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLivresDispo).BeginInit();
            tabProfil.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDashboard);
            tabControl1.Controls.Add(tabEtudiants);
            tabControl1.Controls.Add(tabLivres);
            tabControl1.Controls.Add(tabPrets);
            tabControl1.Controls.Add(tabProfil);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1100, 680);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabDashboard
            // 
            tabDashboard.Controls.Add(lblDashTitle);
            tabDashboard.Controls.Add(lblTotalLivres);
            tabDashboard.Controls.Add(lblTotalEtudiants);
            tabDashboard.Controls.Add(lblEnAttente);
            tabDashboard.Controls.Add(lblLivresEmpruntes);
            tabDashboard.Controls.Add(dgvTopLivres);
            tabDashboard.Controls.Add(btnExportStats);
            tabDashboard.Location = new Point(4, 29);
            tabDashboard.Name = "tabDashboard";
            tabDashboard.Size = new Size(1092, 647);
            tabDashboard.TabIndex = 0;
            tabDashboard.Text = "Dashboard";
            // 
            // lblDashTitle
            // 
            lblDashTitle.AutoSize = true;
            lblDashTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDashTitle.Location = new Point(30, 20);
            lblDashTitle.Name = "lblDashTitle";
            lblDashTitle.Size = new Size(246, 41);
            lblDashTitle.TabIndex = 0;
            lblDashTitle.Text = "Tableau de bord";
            // 
            // lblTotalLivres
            // 
            lblTotalLivres.AutoSize = true;
            lblTotalLivres.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalLivres.ForeColor = Color.DodgerBlue;
            lblTotalLivres.Location = new Point(40, 90);
            lblTotalLivres.Name = "lblTotalLivres";
            lblTotalLivres.Size = new Size(46, 54);
            lblTotalLivres.TabIndex = 1;
            lblTotalLivres.Text = "0";
            // 
            // lblTotalEtudiants
            // 
            lblTotalEtudiants.AutoSize = true;
            lblTotalEtudiants.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalEtudiants.ForeColor = Color.DodgerBlue;
            lblTotalEtudiants.Location = new Point(300, 90);
            lblTotalEtudiants.Name = "lblTotalEtudiants";
            lblTotalEtudiants.Size = new Size(46, 54);
            lblTotalEtudiants.TabIndex = 2;
            lblTotalEtudiants.Text = "0";
            // 
            // lblEnAttente
            // 
            lblEnAttente.AutoSize = true;
            lblEnAttente.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblEnAttente.ForeColor = Color.OrangeRed;
            lblEnAttente.Location = new Point(560, 90);
            lblEnAttente.Name = "lblEnAttente";
            lblEnAttente.Size = new Size(46, 54);
            lblEnAttente.TabIndex = 3;
            lblEnAttente.Text = "0";
            // 
            // lblLivresEmpruntes
            // 
            lblLivresEmpruntes.AutoSize = true;
            lblLivresEmpruntes.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblLivresEmpruntes.ForeColor = Color.DodgerBlue;
            lblLivresEmpruntes.Location = new Point(820, 90);
            lblLivresEmpruntes.Name = "lblLivresEmpruntes";
            lblLivresEmpruntes.Size = new Size(46, 54);
            lblLivresEmpruntes.TabIndex = 4;
            lblLivresEmpruntes.Text = "0";
            // 
            // dgvTopLivres
            // 
            dgvTopLivres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopLivres.Location = new Point(30, 170);
            dgvTopLivres.Name = "dgvTopLivres";
            dgvTopLivres.RowHeadersWidth = 51;
            dgvTopLivres.Size = new Size(520, 420);
            dgvTopLivres.TabIndex = 5;
            // 
            // btnExportStats
            // 
            btnExportStats.BackColor = Color.RoyalBlue;
            btnExportStats.FlatStyle = FlatStyle.Flat;
            btnExportStats.ForeColor = Color.White;
            btnExportStats.Location = new Point(614, 179);
            btnExportStats.Name = "btnExportStats";
            btnExportStats.Size = new Size(220, 45);
            btnExportStats.TabIndex = 6;
            btnExportStats.Text = "Exporter stats CSV";
            btnExportStats.UseVisualStyleBackColor = false;
            btnExportStats.Click += btnExportStats_Click;
            // 
            // tabEtudiants
            // 
            tabEtudiants.Controls.Add(btnRechercherEtudiants);
            tabEtudiants.Controls.Add(lblRechEtud);
            tabEtudiants.Controls.Add(txtRechEtud);
            tabEtudiants.Controls.Add(dgvEtudiants);
            tabEtudiants.Controls.Add(btnValider);
            tabEtudiants.Controls.Add(btnRefuser);
            tabEtudiants.Controls.Add(lblAddEtud);
            tabEtudiants.Controls.Add(lblMatEtud);
            tabEtudiants.Controls.Add(txtMatEtud);
            tabEtudiants.Controls.Add(lblNomEtud);
            tabEtudiants.Controls.Add(txtNomEtud);
            tabEtudiants.Controls.Add(lblEmailEtud);
            tabEtudiants.Controls.Add(txtEmailEtud);
            tabEtudiants.Controls.Add(lblMdpEtud);
            tabEtudiants.Controls.Add(txtMdpEtud);
            tabEtudiants.Controls.Add(btnAjouterEtudiant);
            tabEtudiants.Location = new Point(4, 29);
            tabEtudiants.Name = "tabEtudiants";
            tabEtudiants.Size = new Size(1092, 647);
            tabEtudiants.TabIndex = 1;
            tabEtudiants.Text = "Étudiants";
            // 
            // btnRechercherEtudiants
            // 
            btnRechercherEtudiants.BackColor = Color.RoyalBlue;
            btnRechercherEtudiants.FlatStyle = FlatStyle.Flat;
            btnRechercherEtudiants.ForeColor = Color.White;
            btnRechercherEtudiants.Location = new Point(340, 43);
            btnRechercherEtudiants.Name = "btnRechercherEtudiants";
            btnRechercherEtudiants.Size = new Size(120, 35);
            btnRechercherEtudiants.TabIndex = 15;
            btnRechercherEtudiants.Text = "Rechercher";
            btnRechercherEtudiants.UseVisualStyleBackColor = false;
            btnRechercherEtudiants.Click += btnRechercherEtudiants_Click;
            // 
            // lblRechEtud
            // 
            lblRechEtud.AutoSize = true;
            lblRechEtud.Location = new Point(30, 20);
            lblRechEtud.Name = "lblRechEtud";
            lblRechEtud.Size = new Size(89, 20);
            lblRechEtud.TabIndex = 0;
            lblRechEtud.Text = "Rechercher :";
            // 
            // txtRechEtud
            // 
            txtRechEtud.Location = new Point(30, 45);
            txtRechEtud.Name = "txtRechEtud";
            txtRechEtud.Size = new Size(300, 27);
            txtRechEtud.TabIndex = 1;
            // 
            // dgvEtudiants
            // 
            dgvEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtudiants.Location = new Point(30, 90);
            dgvEtudiants.Name = "dgvEtudiants";
            dgvEtudiants.RowHeadersWidth = 51;
            dgvEtudiants.Size = new Size(825, 500);
            dgvEtudiants.TabIndex = 2;
            // 
            // btnValider
            // 
            btnValider.BackColor = Color.LimeGreen;
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.ForeColor = Color.White;
            btnValider.Location = new Point(900, 85);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(140, 45);
            btnValider.TabIndex = 3;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = false;
            btnValider.Click += btnValider_Click;
            // 
            // btnRefuser
            // 
            btnRefuser.BackColor = Color.OrangeRed;
            btnRefuser.FlatStyle = FlatStyle.Flat;
            btnRefuser.ForeColor = Color.White;
            btnRefuser.Location = new Point(900, 145);
            btnRefuser.Name = "btnRefuser";
            btnRefuser.Size = new Size(140, 45);
            btnRefuser.TabIndex = 4;
            btnRefuser.Text = "Refuser";
            btnRefuser.UseVisualStyleBackColor = false;
            btnRefuser.Click += btnRefuser_Click;
            // 
            // lblAddEtud
            // 
            lblAddEtud.AutoSize = true;
            lblAddEtud.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAddEtud.Location = new Point(900, 205);
            lblAddEtud.Name = "lblAddEtud";
            lblAddEtud.Size = new Size(169, 28);
            lblAddEtud.TabIndex = 5;
            lblAddEtud.Text = "Ajouter étudiant";
            // 
            // lblMatEtud
            // 
            lblMatEtud.AutoSize = true;
            lblMatEtud.Location = new Point(900, 245);
            lblMatEtud.Name = "lblMatEtud";
            lblMatEtud.Size = new Size(78, 20);
            lblMatEtud.TabIndex = 6;
            lblMatEtud.Text = "Matricule :";
            // 
            // txtMatEtud
            // 
            txtMatEtud.Location = new Point(900, 270);
            txtMatEtud.Name = "txtMatEtud";
            txtMatEtud.Size = new Size(140, 27);
            txtMatEtud.TabIndex = 7;
            // 
            // lblNomEtud
            // 
            lblNomEtud.AutoSize = true;
            lblNomEtud.Location = new Point(900, 305);
            lblNomEtud.Name = "lblNomEtud";
            lblNomEtud.Size = new Size(49, 20);
            lblNomEtud.TabIndex = 8;
            lblNomEtud.Text = "Nom :";
            // 
            // txtNomEtud
            // 
            txtNomEtud.Location = new Point(900, 330);
            txtNomEtud.Name = "txtNomEtud";
            txtNomEtud.Size = new Size(140, 27);
            txtNomEtud.TabIndex = 9;
            // 
            // lblEmailEtud
            // 
            lblEmailEtud.AutoSize = true;
            lblEmailEtud.Location = new Point(900, 365);
            lblEmailEtud.Name = "lblEmailEtud";
            lblEmailEtud.Size = new Size(53, 20);
            lblEmailEtud.TabIndex = 10;
            lblEmailEtud.Text = "Email :";
            // 
            // txtEmailEtud
            // 
            txtEmailEtud.Location = new Point(900, 390);
            txtEmailEtud.Name = "txtEmailEtud";
            txtEmailEtud.Size = new Size(140, 27);
            txtEmailEtud.TabIndex = 11;
            // 
            // lblMdpEtud
            // 
            lblMdpEtud.AutoSize = true;
            lblMdpEtud.Location = new Point(900, 425);
            lblMdpEtud.Name = "lblMdpEtud";
            lblMdpEtud.Size = new Size(105, 20);
            lblMdpEtud.TabIndex = 12;
            lblMdpEtud.Text = "Mot de passe :";
            // 
            // txtMdpEtud
            // 
            txtMdpEtud.Location = new Point(900, 450);
            txtMdpEtud.Name = "txtMdpEtud";
            txtMdpEtud.PasswordChar = '*';
            txtMdpEtud.Size = new Size(140, 27);
            txtMdpEtud.TabIndex = 13;
            // 
            // btnAjouterEtudiant
            // 
            btnAjouterEtudiant.BackColor = Color.RoyalBlue;
            btnAjouterEtudiant.FlatStyle = FlatStyle.Flat;
            btnAjouterEtudiant.ForeColor = Color.White;
            btnAjouterEtudiant.Location = new Point(900, 495);
            btnAjouterEtudiant.Name = "btnAjouterEtudiant";
            btnAjouterEtudiant.Size = new Size(140, 45);
            btnAjouterEtudiant.TabIndex = 14;
            btnAjouterEtudiant.Text = "Ajouter";
            btnAjouterEtudiant.UseVisualStyleBackColor = false;
            btnAjouterEtudiant.Click += btnAjouterEtudiant_Click;
            // 
            // tabLivres
            // 
            tabLivres.Controls.Add(lblRechLivre);
            tabLivres.Controls.Add(txtRechLivre);
            tabLivres.Controls.Add(dgvLivres);
            tabLivres.Controls.Add(btnRechercherLivres);
            tabLivres.Controls.Add(lblTitreLivre);
            tabLivres.Controls.Add(txtTitreLivre);
            tabLivres.Controls.Add(lblAuteurLivre);
            tabLivres.Controls.Add(txtAuteurLivre);
            tabLivres.Controls.Add(lblISBNLivre);
            tabLivres.Controls.Add(txtISBNLivre);
            tabLivres.Controls.Add(lblExemplairesLivre);
            tabLivres.Controls.Add(numExemplaires);
            tabLivres.Controls.Add(btnAjouterLivre);
            tabLivres.Controls.Add(btnModifierLivre);
            tabLivres.Controls.Add(btnSupprimerLivre);
            tabLivres.Location = new Point(4, 29);
            tabLivres.Name = "tabLivres";
            tabLivres.Size = new Size(1092, 647);
            tabLivres.TabIndex = 2;
            tabLivres.Text = "Livres";
            // 
            // lblRechLivre
            // 
            lblRechLivre.AutoSize = true;
            lblRechLivre.Location = new Point(30, 20);
            lblRechLivre.Name = "lblRechLivre";
            lblRechLivre.Size = new Size(89, 20);
            lblRechLivre.TabIndex = 0;
            lblRechLivre.Text = "Rechercher :";
            // 
            // txtRechLivre
            // 
            txtRechLivre.Location = new Point(30, 45);
            txtRechLivre.Name = "txtRechLivre";
            txtRechLivre.Size = new Size(300, 27);
            txtRechLivre.TabIndex = 1;
            // 
            // dgvLivres
            // 
            dgvLivres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivres.Location = new Point(30, 90);
            dgvLivres.Name = "dgvLivres";
            dgvLivres.RowHeadersWidth = 51;
            dgvLivres.Size = new Size(829, 500);
            dgvLivres.TabIndex = 2;
            // 
            // btnRechercherLivres
            // 
            btnRechercherLivres.BackColor = Color.RoyalBlue;
            btnRechercherLivres.FlatStyle = FlatStyle.Flat;
            btnRechercherLivres.ForeColor = Color.White;
            btnRechercherLivres.Location = new Point(340, 43);
            btnRechercherLivres.Name = "btnRechercherLivres";
            btnRechercherLivres.Size = new Size(120, 35);
            btnRechercherLivres.TabIndex = 3;
            btnRechercherLivres.Text = "Rechercher";
            btnRechercherLivres.UseVisualStyleBackColor = false;
            btnRechercherLivres.Click += btnRechercherLivres_Click;
            // 
            // lblTitreLivre
            // 
            lblTitreLivre.AutoSize = true;
            lblTitreLivre.Location = new Point(869, 56);
            lblTitreLivre.Name = "lblTitreLivre";
            lblTitreLivre.Size = new Size(46, 20);
            lblTitreLivre.TabIndex = 4;
            lblTitreLivre.Text = "Titre :";
            // 
            // txtTitreLivre
            // 
            txtTitreLivre.Location = new Point(869, 81);
            txtTitreLivre.Name = "txtTitreLivre";
            txtTitreLivre.Size = new Size(220, 27);
            txtTitreLivre.TabIndex = 5;
            // 
            // lblAuteurLivre
            // 
            lblAuteurLivre.AutoSize = true;
            lblAuteurLivre.Location = new Point(869, 126);
            lblAuteurLivre.Name = "lblAuteurLivre";
            lblAuteurLivre.Size = new Size(60, 20);
            lblAuteurLivre.TabIndex = 6;
            lblAuteurLivre.Text = "Auteur :";
            // 
            // txtAuteurLivre
            // 
            txtAuteurLivre.Location = new Point(869, 151);
            txtAuteurLivre.Name = "txtAuteurLivre";
            txtAuteurLivre.Size = new Size(220, 27);
            txtAuteurLivre.TabIndex = 7;
            // 
            // lblISBNLivre
            // 
            lblISBNLivre.AutoSize = true;
            lblISBNLivre.Location = new Point(869, 196);
            lblISBNLivre.Name = "lblISBNLivre";
            lblISBNLivre.Size = new Size(48, 20);
            lblISBNLivre.TabIndex = 8;
            lblISBNLivre.Text = "ISBN :";
            // 
            // txtISBNLivre
            // 
            txtISBNLivre.Location = new Point(869, 221);
            txtISBNLivre.Name = "txtISBNLivre";
            txtISBNLivre.Size = new Size(220, 27);
            txtISBNLivre.TabIndex = 9;
            // 
            // lblExemplairesLivre
            // 
            lblExemplairesLivre.AutoSize = true;
            lblExemplairesLivre.Location = new Point(869, 266);
            lblExemplairesLivre.Name = "lblExemplairesLivre";
            lblExemplairesLivre.Size = new Size(96, 20);
            lblExemplairesLivre.TabIndex = 10;
            lblExemplairesLivre.Text = "Exemplaires :";
            // 
            // numExemplaires
            // 
            numExemplaires.Location = new Point(869, 291);
            numExemplaires.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numExemplaires.Name = "numExemplaires";
            numExemplaires.Size = new Size(100, 27);
            numExemplaires.TabIndex = 11;
            numExemplaires.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAjouterLivre
            // 
            btnAjouterLivre.BackColor = Color.LimeGreen;
            btnAjouterLivre.FlatStyle = FlatStyle.Flat;
            btnAjouterLivre.ForeColor = Color.White;
            btnAjouterLivre.Location = new Point(869, 346);
            btnAjouterLivre.Name = "btnAjouterLivre";
            btnAjouterLivre.Size = new Size(220, 45);
            btnAjouterLivre.TabIndex = 12;
            btnAjouterLivre.Text = "Ajouter";
            btnAjouterLivre.UseVisualStyleBackColor = false;
            btnAjouterLivre.Click += btnAjouterLivre_Click;
            // 
            // btnModifierLivre
            // 
            btnModifierLivre.BackColor = Color.Orange;
            btnModifierLivre.FlatStyle = FlatStyle.Flat;
            btnModifierLivre.ForeColor = Color.White;
            btnModifierLivre.Location = new Point(869, 401);
            btnModifierLivre.Name = "btnModifierLivre";
            btnModifierLivre.Size = new Size(220, 45);
            btnModifierLivre.TabIndex = 13;
            btnModifierLivre.Text = "Modifier";
            btnModifierLivre.UseVisualStyleBackColor = false;
            btnModifierLivre.Click += btnModifierLivre_Click;
            // 
            // btnSupprimerLivre
            // 
            btnSupprimerLivre.BackColor = Color.Red;
            btnSupprimerLivre.FlatStyle = FlatStyle.Flat;
            btnSupprimerLivre.ForeColor = Color.White;
            btnSupprimerLivre.Location = new Point(869, 456);
            btnSupprimerLivre.Name = "btnSupprimerLivre";
            btnSupprimerLivre.Size = new Size(220, 45);
            btnSupprimerLivre.TabIndex = 14;
            btnSupprimerLivre.Text = "Supprimer";
            btnSupprimerLivre.UseVisualStyleBackColor = false;
            btnSupprimerLivre.Click += btnSupprimerLivre_Click;
            // 
            // tabPrets
            // 
            tabPrets.Controls.Add(dgvPrets);
            tabPrets.Controls.Add(btnMarquerRetour);
            tabPrets.Controls.Add(lblCreerPretTitle);
            tabPrets.Controls.Add(lblMatPret);
            tabPrets.Controls.Add(txtMatriculePret);
            tabPrets.Controls.Add(dgvEtudRech);
            tabPrets.Controls.Add(lblEtudSel);
            tabPrets.Controls.Add(lblEtudiantSelectionne);
            tabPrets.Controls.Add(lblTitrePret);
            tabPrets.Controls.Add(txtTitreLivrePret);
            tabPrets.Controls.Add(dgvLivresDispo);
            tabPrets.Controls.Add(lblLivreSel);
            tabPrets.Controls.Add(lblLivreSelectionne);
            tabPrets.Controls.Add(btnCreerPret);
            tabPrets.Location = new Point(4, 29);
            tabPrets.Name = "tabPrets";
            tabPrets.Size = new Size(1092, 647);
            tabPrets.TabIndex = 3;
            tabPrets.Text = "Prêts";
            // 
            // dgvPrets
            // 
            dgvPrets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrets.Location = new Point(30, 40);
            dgvPrets.Name = "dgvPrets";
            dgvPrets.RowHeadersWidth = 51;
            dgvPrets.Size = new Size(864, 220); // ← HAUTEUR RÉDUITE (5 lignes environ)
            dgvPrets.TabIndex = 0;
            // 
            // btnMarquerRetour
            // 
            btnMarquerRetour.BackColor = Color.LimeGreen;
            btnMarquerRetour.FlatStyle = FlatStyle.Flat;
            btnMarquerRetour.ForeColor = Color.White;
            btnMarquerRetour.Location = new Point(920, 100);
            btnMarquerRetour.Name = "btnMarquerRetour";
            btnMarquerRetour.Size = new Size(160, 45);
            btnMarquerRetour.TabIndex = 1;
            btnMarquerRetour.Text = "Marquer rendu";
            btnMarquerRetour.UseVisualStyleBackColor = false;
            btnMarquerRetour.Click += btnMarquerRetour_Click;
            // 
            // lblCreerPretTitle
            // 
            lblCreerPretTitle.AutoSize = true;
            lblCreerPretTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCreerPretTitle.Location = new Point(30, 280);
            lblCreerPretTitle.Name = "lblCreerPretTitle";
            lblCreerPretTitle.Size = new Size(142, 28);
            lblCreerPretTitle.TabIndex = 2;
            lblCreerPretTitle.Text = "Nouveau prêt";
            // 
            // lblMatPret
            // 
            lblMatPret.AutoSize = true;
            lblMatPret.Location = new Point(30, 320);
            lblMatPret.Name = "lblMatPret";
            lblMatPret.Size = new Size(137, 20);
            lblMatPret.TabIndex = 3;
            lblMatPret.Text = "Matricule étudiant :";
            // 
            // txtMatriculePret
            // 
            txtMatriculePret.Location = new Point(30, 345);
            txtMatriculePret.Name = "txtMatriculePret";
            txtMatriculePret.Size = new Size(160, 27);
            txtMatriculePret.TabIndex = 4;
            // 
            // dgvEtudRech
            // 
            dgvEtudRech.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtudRech.Location = new Point(30, 380);
            dgvEtudRech.Name = "dgvEtudRech";
            dgvEtudRech.RowHeadersWidth = 40;
            dgvEtudRech.Size = new Size(300, 140);
            dgvEtudRech.TabIndex = 5;
            // 
            // lblEtudSel
            // 
            lblEtudSel.AutoSize = true;
            lblEtudSel.Location = new Point(30, 530);
            lblEtudSel.Name = "lblEtudSel";
            lblEtudSel.Size = new Size(71, 20);
            lblEtudSel.TabIndex = 6;
            lblEtudSel.Text = "Étudiant :";
            // 
            // lblEtudiantSelectionne
            // 
            lblEtudiantSelectionne.ForeColor = Color.DarkGreen;
            lblEtudiantSelectionne.Location = new Point(30, 555);
            lblEtudiantSelectionne.Name = "lblEtudiantSelectionne";
            lblEtudiantSelectionne.Size = new Size(300, 20);
            lblEtudiantSelectionne.TabIndex = 7;
            lblEtudiantSelectionne.Text = "(aucun)";
            // 
            // lblTitrePret
            // 
            lblTitrePret.AutoSize = true;
            lblTitrePret.Location = new Point(350, 320);
            lblTitrePret.Name = "lblTitrePret";
            lblTitrePret.Size = new Size(78, 20);
            lblTitrePret.TabIndex = 8;
            lblTitrePret.Text = "Titre livre :";
            // 
            // txtTitreLivrePret
            // 
            txtTitreLivrePret.Location = new Point(350, 345);
            txtTitreLivrePret.Name = "txtTitreLivrePret";
            txtTitreLivrePret.Size = new Size(300, 27);
            txtTitreLivrePret.TabIndex = 9;
            // 
            // dgvLivresDispo
            // 
            dgvLivresDispo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivresDispo.Location = new Point(350, 380);
            dgvLivresDispo.Name = "dgvLivresDispo";
            dgvLivresDispo.RowHeadersWidth = 40;
            dgvLivresDispo.Size = new Size(300, 140);
            dgvLivresDispo.TabIndex = 10;
            // 
            // lblLivreSel
            // 
            lblLivreSel.AutoSize = true;
            lblLivreSel.Location = new Point(350, 530);
            lblLivreSel.Name = "lblLivreSel";
            lblLivreSel.Size = new Size(47, 20);
            lblLivreSel.TabIndex = 11;
            lblLivreSel.Text = "Livre :";
            // 
            // lblLivreSelectionne
            // 
            lblLivreSelectionne.ForeColor = Color.DarkGreen;
            lblLivreSelectionne.Location = new Point(350, 555);
            lblLivreSelectionne.Name = "lblLivreSelectionne";
            lblLivreSelectionne.Size = new Size(300, 20);
            lblLivreSelectionne.TabIndex = 12;
            lblLivreSelectionne.Text = "(aucun)";
            // 
            // btnCreerPret
            // 
            btnCreerPret.BackColor = Color.RoyalBlue;
            btnCreerPret.FlatStyle = FlatStyle.Flat;
            btnCreerPret.ForeColor = Color.White;
            btnCreerPret.Location = new Point(30, 590);
            btnCreerPret.Name = "btnCreerPret";
            btnCreerPret.Size = new Size(160, 45);
            btnCreerPret.TabIndex = 13;
            btnCreerPret.Text = "Créer prêt (7j)";
            btnCreerPret.UseVisualStyleBackColor = false;
            btnCreerPret.Click += btnCreerPret_Click;
            // 
            // tabProfil
            // 
            tabProfil.Controls.Add(lblNom);
            tabProfil.Controls.Add(txtNom);
            tabProfil.Controls.Add(lblEmail);
            tabProfil.Controls.Add(txtEmail);
            tabProfil.Controls.Add(lblMdp);
            tabProfil.Controls.Add(txtMotDePasse);
            tabProfil.Controls.Add(btnEnregistrerProfil);
            tabProfil.Location = new Point(4, 29);
            tabProfil.Name = "tabProfil";
            tabProfil.Size = new Size(1092, 647);
            tabProfil.TabIndex = 4;
            tabProfil.Text = "Profil";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(200, 100);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(49, 20);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(200, 125);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(450, 27);
            txtNom.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(200, 170);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(53, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email :";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(200, 195);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(450, 27);
            txtEmail.TabIndex = 3;
            // 
            // lblMdp
            // 
            lblMdp.AutoSize = true;
            lblMdp.Location = new Point(200, 240);
            lblMdp.Name = "lblMdp";
            lblMdp.Size = new Size(168, 20);
            lblMdp.TabIndex = 4;
            lblMdp.Text = "Nouveau mot de passe :";
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.Location = new Point(200, 265);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.PasswordChar = '*';
            txtMotDePasse.Size = new Size(450, 27);
            txtMotDePasse.TabIndex = 5;
            // 
            // btnEnregistrerProfil
            // 
            btnEnregistrerProfil.BackColor = Color.RoyalBlue;
            btnEnregistrerProfil.FlatStyle = FlatStyle.Flat;
            btnEnregistrerProfil.ForeColor = Color.White;
            btnEnregistrerProfil.Location = new Point(200, 330);
            btnEnregistrerProfil.Name = "btnEnregistrerProfil";
            btnEnregistrerProfil.Size = new Size(250, 50);
            btnEnregistrerProfil.TabIndex = 6;
            btnEnregistrerProfil.Text = "Enregistrer modifications";
            btnEnregistrerProfil.UseVisualStyleBackColor = false;
            btnEnregistrerProfil.Click += btnEnregistrerProfil_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 680);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration - Bibliothèque";
            tabControl1.ResumeLayout(false);
            tabDashboard.ResumeLayout(false);
            tabDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopLivres).EndInit();
            tabEtudiants.ResumeLayout(false);
            tabEtudiants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).EndInit();
            tabLivres.ResumeLayout(false);
            tabLivres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExemplaires).EndInit();
            tabPrets.ResumeLayout(false);
            tabPrets.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrets).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEtudRech).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLivresDispo).EndInit();
            tabProfil.ResumeLayout(false);
            tabProfil.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabDashboard, tabEtudiants, tabLivres, tabPrets, tabProfil;

        // Dashboard
        private Label lblDashTitle, lblTotalLivres, lblTotalEtudiants, lblEnAttente, lblLivresEmpruntes;
        private DataGridView dgvTopLivres;
        private Button btnExportStats;

        // Etudiants
        private Label lblRechEtud, lblAddEtud, lblMatEtud, lblNomEtud, lblEmailEtud, lblMdpEtud;
        private TextBox txtRechEtud, txtMatEtud, txtNomEtud, txtEmailEtud, txtMdpEtud;
        private DataGridView dgvEtudiants;
        private Button btnValider, btnRefuser, btnAjouterEtudiant;
        private Button btnRechercherEtudiants;

        // Livres
        private Label lblRechLivre, lblTitreLivre, lblAuteurLivre, lblISBNLivre, lblExemplairesLivre;
        private TextBox txtRechLivre, txtTitreLivre, txtAuteurLivre, txtISBNLivre;
        private NumericUpDown numExemplaires;
        private DataGridView dgvLivres;
        private Button btnRechercherLivres, btnAjouterLivre, btnModifierLivre, btnSupprimerLivre;

        // Prets
        private DataGridView dgvPrets;
        private Button btnMarquerRetour;

        // Zone création prêt (maintenant en bas)
        private Label lblCreerPretTitle, lblMatPret, lblEtudSel, lblLivreSel, lblEtudiantSelectionne, lblLivreSelectionne, lblTitrePret;
        private TextBox txtMatriculePret, txtTitreLivrePret;
        private DataGridView dgvEtudRech, dgvLivresDispo;
        private Button btnCreerPret;

        // Profil
        private Label lblNom, lblEmail, lblMdp;
        private TextBox txtNom, txtEmail, txtMotDePasse;
        private Button btnEnregistrerProfil;
    }
}