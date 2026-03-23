using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace teste1
{
    public partial class FormEtudiant : Form
    {
        private int currentUserId; // À passer via le login (par ex. depuis FormLogin)

        public FormEtudiant(int userId)
        {
            InitializeComponent();
            currentUserId = userId;

            // Configuration générale
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.SizeMode = TabSizeMode.Normal;

            dgvLivresDispo.ReadOnly = true;
            dgvMesPrets.ReadOnly = true;

            dgvLivresDispo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMesPrets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvLivresDispo.AllowUserToAddRows = false;
            dgvMesPrets.AllowUserToAddRows = false;

            var blackStyle = new DataGridViewCellStyle { ForeColor = Color.Black };
            dgvLivresDispo.DefaultCellStyle = blackStyle;
            dgvMesPrets.DefaultCellStyle = blackStyle;

            if (dgvLivresDispo.Columns["IdLivre"] != null) dgvLivresDispo.Columns["IdLivre"].Visible = false;
            if (dgvMesPrets.Columns["IdPret"] != null) dgvMesPrets.Columns["IdPret"].Visible = false;

            // Événements
            txtRechLivre.TextChanged += (s, e) => ChargerLivresDispo();
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;

            // Charger au démarrage
            ChargerDashboard();
            ChargerProfil();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabDashboard) ChargerDashboard();
            else if (tabControl1.SelectedTab == tabRechercheLivres) ChargerLivresDispo();
            else if (tabControl1.SelectedTab == tabMesPrets) ChargerMesPrets();
            else if (tabControl1.SelectedTab == tabProfil) ChargerProfil();
        }

        // ──────────────────────────────────────────────
        //                   DASHBOARD
        // ──────────────────────────────────────────────

        private void ChargerDashboard()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            // Nombre de prêts en cours
            using var cmdPrets = new SqlCommand(
                "SELECT COUNT(*) FROM Prets WHERE IdEtudiant = @id AND DateRetourReelle IS NULL", conn);
            cmdPrets.Parameters.AddWithValue("@id", currentUserId);
            int pretsEnCours = Convert.ToInt32(cmdPrets.ExecuteScalar());
            lblPretsEnCours.Text = pretsEnCours.ToString();

            // Notification si prêt à rendre dans moins de 2 jours
            string alerte = "";
            using var cmdAlerte = new SqlCommand(
                @"SELECT l.Titre, p.DateRetourPrevue 
                  FROM Prets p 
                  INNER JOIN Livres l ON p.IdLivre = l.IdLivre 
                  WHERE p.IdEtudiant = @id 
                    AND p.DateRetourReelle IS NULL 
                    AND p.DateRetourPrevue <= DATEADD(DAY, 2, GETDATE())", conn);
            cmdAlerte.Parameters.AddWithValue("@id", currentUserId);

            using var reader = cmdAlerte.ExecuteReader();
            while (reader.Read())
            {
                DateTime retour = Convert.ToDateTime(reader["DateRetourPrevue"]);
                int joursRestants = (retour - DateTime.Today).Days;
                alerte += $" - \"{reader["Titre"]}\" à rendre dans {joursRestants} jour(s) !\n";
            }

            lblAlerte.Text = string.IsNullOrEmpty(alerte) 
                ? "Aucun prêt urgent." 
                : "Attention ! Prêts à rendre bientôt :\n" + alerte;

            lblAlerte.ForeColor = string.IsNullOrEmpty(alerte) ? Color.Green : Color.Red;
        }

        // ──────────────────────────────────────────────
        //                   RECHERCHE LIVRES
        // ──────────────────────────────────────────────

        private void ChargerLivresDispo()
        {
            string filter = txtRechLivre.Text.Trim();
            string q = @"SELECT IdLivre, Titre, Auteur, Exemplaires, Disponible 
                         FROM Livres 
                         WHERE Disponible > 0";

            if (!string.IsNullOrWhiteSpace(filter))
                q += " AND (Titre LIKE @f OR Auteur LIKE @f)";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            if (!string.IsNullOrWhiteSpace(filter))
                da.SelectCommand.Parameters.AddWithValue("@f", "%" + filter + "%");

            var dt = new DataTable();
            da.Fill(dt);
            dgvLivresDispo.DataSource = dt;
        }

        // ──────────────────────────────────────────────
        //                   MES PRÊTS
        // ──────────────────────────────────────────────

        private void ChargerMesPrets()
        {
            string q = @"
                SELECT p.IdPret, l.Titre AS Livre, 
                       p.DateEmprunt, p.DateRetourPrevue, 
                       CASE WHEN p.DateRetourReelle IS NULL THEN 'En cours' 
                            ELSE CONVERT(varchar(10), p.DateRetourReelle, 103) END AS Statut,
                       DATEDIFF(DAY, GETDATE(), p.DateRetourPrevue) AS JoursRestants
                FROM Prets p
                INNER JOIN Livres l ON p.IdLivre = l.IdLivre
                WHERE p.IdEtudiant = @id
                ORDER BY p.DateEmprunt DESC";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            da.SelectCommand.Parameters.AddWithValue("@id", currentUserId);

            var dt = new DataTable();
            da.Fill(dt);
            dgvMesPrets.DataSource = dt;
        }

        // ──────────────────────────────────────────────
        //                   PROFIL
        // ──────────────────────────────────────────────

        private void ChargerProfil()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT Nom, Email FROM Utilisateurs WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", currentUserId);

            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                txtNomProfil.Text = r["Nom"]?.ToString() ?? "";
                txtEmailProfil.Text = r["Email"]?.ToString() ?? "";
            }
        }

        private void btnEnregistrerProfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomProfil.Text) || 
                string.IsNullOrWhiteSpace(txtEmailProfil.Text))
            {
                MessageBox.Show("Nom et email sont obligatoires.", "Erreur");
                return;
            }

            string nouveauMdp = txtNouveauMdp.Text.Trim();
            if (!string.IsNullOrEmpty(nouveauMdp) && nouveauMdp.Length < 6)
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Erreur");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "UPDATE Utilisateurs SET Nom = @n, Email = @e" + 
                (string.IsNullOrEmpty(nouveauMdp) ? "" : ", MotDePasse = @p") + 
                " WHERE Id = @id", conn);

            cmd.Parameters.AddWithValue("@n", txtNomProfil.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtEmailProfil.Text.Trim());
            if (!string.IsNullOrEmpty(nouveauMdp))
                cmd.Parameters.AddWithValue("@p", nouveauMdp);
            cmd.Parameters.AddWithValue("@id", currentUserId);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Profil mis à jour avec succès.", "Succès");

            txtNouveauMdp.Clear();
        }

        // Bouton déconnexion (optionnel)
        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vraiment vous déconnecter ?", "Déconnexion", 
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}