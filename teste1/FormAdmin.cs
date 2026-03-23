using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace teste1
{
    public partial class FormAdmin : Form
    {
        private int selectedLivreId = 0;
        private int selectedEtudiantId = 0;

        public FormAdmin()
        {
            InitializeComponent();

            // Onglets en haut
            tabControl1.Alignment = TabAlignment.Top;
            tabControl1.SizeMode = TabSizeMode.Normal;

            // Lecture seule + sélection ligne entière
            dgvEtudiants.ReadOnly = true;
            dgvLivres.ReadOnly = true;
            dgvPrets.ReadOnly = true;
            dgvTopLivres.ReadOnly = true;
            dgvEtudRech.ReadOnly = true;
            dgvLivresDispo.ReadOnly = true;

            dgvEtudiants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEtudRech.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivresDispo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Pas de ligne vide en bas
            dgvEtudiants.AllowUserToAddRows = false;
            dgvLivres.AllowUserToAddRows = false;
            dgvPrets.AllowUserToAddRows = false;
            dgvTopLivres.AllowUserToAddRows = false;
            dgvEtudRech.AllowUserToAddRows = false;
            dgvLivresDispo.AllowUserToAddRows = false;

            // Texte noir visible partout
            var blackStyle = new DataGridViewCellStyle { ForeColor = Color.Black };
            dgvEtudiants.DefaultCellStyle = blackStyle;
            dgvLivres.DefaultCellStyle = blackStyle;
            dgvPrets.DefaultCellStyle = blackStyle;
            dgvTopLivres.DefaultCellStyle = blackStyle;
            dgvEtudRech.DefaultCellStyle = blackStyle;
            dgvLivresDispo.DefaultCellStyle = blackStyle;

            // Masquer colonnes ID
            if (dgvEtudiants.Columns["Id"] != null) dgvEtudiants.Columns["Id"].Visible = false;
            if (dgvLivres.Columns["IdLivre"] != null) dgvLivres.Columns["IdLivre"].Visible = false;
            if (dgvPrets.Columns["IdPret"] != null) dgvPrets.Columns["IdPret"].Visible = false;
            if (dgvEtudRech.Columns["Id"] != null) dgvEtudRech.Columns["Id"].Visible = false;
            if (dgvLivresDispo.Columns["IdLivre"] != null) dgvLivresDispo.Columns["IdLivre"].Visible = false;

            // Événements de sélection
            dgvLivres.SelectionChanged += dgvLivres_SelectionChanged;
            dgvEtudiants.SelectionChanged += dgvEtudiants_SelectionChanged;
            dgvEtudRech.SelectionChanged += dgvEtudRech_SelectionChanged;
            dgvLivresDispo.SelectionChanged += dgvLivresDispo_SelectionChanged;

            // Recherche en temps réel + sélection auto du premier résultat
            txtRechEtud.TextChanged += (s, e) => ChargerEtudiants();

            txtMatriculePret.TextChanged += (s, e) =>
            {
                ChargerEtudiantsPourPret();
                SelectionnerPremierSiExiste(dgvEtudRech, lblEtudiantSelectionne, "Nom");
            };

            txtTitreLivrePret.TextChanged += (s, e) =>
            {
                ChargerLivresDispoPourPret();
                SelectionnerPremierSiExiste(dgvLivresDispo, lblLivreSelectionne, "Titre");
            };

            // Touche Entrée pour valider
            txtMatriculePret.KeyDown += TxtRecherche_KeyDown;
            txtTitreLivrePret.KeyDown += TxtRecherche_KeyDown;

            tabControl1.SelectedTab = tabDashboard;
            ChargerDashboard();
        }

        private void TxtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                var txt = sender as TextBox;
                if (txt == txtMatriculePret && dgvEtudRech.Rows.Count > 0)
                {
                    SelectionnerLigne(dgvEtudRech, lblEtudiantSelectionne, "Nom");
                    btnCreerPret.Focus();
                }
                else if (txt == txtTitreLivrePret && dgvLivresDispo.Rows.Count > 0)
                {
                    SelectionnerLigne(dgvLivresDispo, lblLivreSelectionne, "Titre");
                    btnCreerPret.Focus();
                }
            }
        }

        private void SelectionnerPremierSiExiste(DataGridView dgv, Label lbl, string colonneNom)
        {
            if (dgv.Rows.Count > 0)
            {
                dgv.ClearSelection();
                dgv.Rows[0].Selected = true;
                if (dgv.CurrentRow != null)
                {
                    dgv.CurrentCell = dgv.Rows[0].Cells[0];
                }
                var valeur = dgv.SelectedRows[0].Cells[colonneNom]?.Value?.ToString() ?? "";
                lbl.Text = string.IsNullOrWhiteSpace(valeur) ? "(vide)" : valeur;
            }
            else
            {
                lbl.Text = "(aucun)";
            }
        }

        private void SelectionnerLigne(DataGridView dgv, Label lbl, string colonneNom)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var valeur = dgv.SelectedRows[0].Cells[colonneNom]?.Value?.ToString() ?? "";
                lbl.Text = string.IsNullOrWhiteSpace(valeur) ? "(vide)" : valeur;
            }
            else
            {
                lbl.Text = "(aucun)";
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabDashboard) ChargerDashboard();
            else if (tabControl1.SelectedTab == tabEtudiants) ChargerEtudiants();
            else if (tabControl1.SelectedTab == tabLivres) ChargerLivres();
            else if (tabControl1.SelectedTab == tabPrets) ChargerPrets();
            else if (tabControl1.SelectedTab == tabProfil) ChargerProfil();
        }

        // ──────────────────────────────────────────────
        //                   CHARGEMENT DES DONNÉES
        // ──────────────────────────────────────────────

        private void ChargerDashboard()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("", conn);

            cmd.CommandText = "SELECT COUNT(*) FROM Livres";
            lblTotalLivres.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

            cmd.CommandText = "SELECT COUNT(*) FROM Utilisateurs WHERE Role = 'Etudiant' AND EstValide = 1";
            lblTotalEtudiants.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

            cmd.CommandText = "SELECT COUNT(*) FROM Utilisateurs WHERE Role = 'Etudiant' AND EstValide = 0";
            lblEnAttente.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

            cmd.CommandText = "SELECT COUNT(*) FROM Prets WHERE DateRetourReelle IS NULL";
            lblLivresEmpruntes.Text = cmd.ExecuteScalar()?.ToString() ?? "0";

            var da = new SqlDataAdapter(
                @"SELECT TOP 5 l.Titre, COUNT(p.IdPret) AS Nb 
                  FROM Prets p INNER JOIN Livres l ON p.IdLivre = l.IdLivre 
                  GROUP BY l.IdLivre, l.Titre ORDER BY Nb DESC", conn);
            var dt = new DataTable();
            da.Fill(dt);
            dgvTopLivres.DataSource = dt;
        }

        private void ChargerEtudiants()
        {
            string q = @"SELECT Id, Matricule, Nom, Email, 
                                CASE WHEN EstValide = 1 THEN 'Validé' ELSE 'En attente' END AS Statut
                         FROM Utilisateurs 
                         WHERE Role = 'Etudiant'";

            if (!string.IsNullOrWhiteSpace(txtRechEtud.Text))
                q += " AND (Nom LIKE @s OR Matricule LIKE @s)";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            if (!string.IsNullOrWhiteSpace(txtRechEtud.Text))
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + txtRechEtud.Text.Trim() + "%");

            var dt = new DataTable();
            da.Fill(dt);
            dgvEtudiants.DataSource = dt;

            if (dgvEtudiants.SelectedRows.Count > 0)
            {
                string statut = dgvEtudiants.SelectedRows[0].Cells["Statut"].Value?.ToString() ?? "";
                btnValider.Enabled = (statut == "En attente");
                btnRefuser.Enabled = (statut == "En attente");
            }
            else
            {
                btnValider.Enabled = false;
                btnRefuser.Enabled = false;
            }
        }

        private void ChargerLivres()
        {
            string q = @"SELECT IdLivre, Titre, Auteur, ISBN, Exemplaires, Disponible 
                         FROM Livres";

            if (!string.IsNullOrWhiteSpace(txtRechLivre.Text))
                q += " WHERE Titre LIKE @s OR Auteur LIKE @s OR ISBN LIKE @s";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            if (!string.IsNullOrWhiteSpace(txtRechLivre.Text))
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + txtRechLivre.Text.Trim() + "%");

            var dt = new DataTable();
            da.Fill(dt);
            dgvLivres.DataSource = dt;
        }

        private void ChargerPrets()
        {
            string q = @"
                SELECT p.IdPret, u.Nom AS Etudiant, l.Titre AS Livre, 
                       p.DateEmprunt, p.DateRetourPrevue, 
                       CASE WHEN p.DateRetourReelle IS NULL THEN 'En cours' 
                            ELSE CONVERT(varchar(10), p.DateRetourReelle, 103) END AS Statut
                FROM Prets p
                INNER JOIN Utilisateurs u ON p.IdEtudiant = u.Id
                INNER JOIN Livres l ON p.IdLivre = l.IdLivre
                ORDER BY p.DateEmprunt DESC";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            var dt = new DataTable();
            da.Fill(dt);
            dgvPrets.DataSource = dt;
        }

        private void ChargerProfil()
        {
            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand("SELECT Nom, Email FROM Utilisateurs WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", 1); // ← À remplacer par l'ID réel de l'admin connecté

            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                txtNom.Text = r["Nom"]?.ToString() ?? "";
                txtEmail.Text = r["Email"]?.ToString() ?? "";
            }
        }

        private void ChargerEtudiantsPourPret()
        {
            string filter = txtMatriculePret.Text.Trim();
            string q = "SELECT Id, Matricule, Nom, Email FROM Utilisateurs WHERE Role = 'Etudiant' AND EstValide = 1";

            if (!string.IsNullOrWhiteSpace(filter))
                q += " AND Matricule LIKE @f + '%'";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            if (!string.IsNullOrWhiteSpace(filter))
                da.SelectCommand.Parameters.AddWithValue("@f", filter);

            var dt = new DataTable();
            da.Fill(dt);
            dgvEtudRech.DataSource = dt;

            // Sélection auto + label
            if (dgvEtudRech.Rows.Count > 0)
            {
                dgvEtudRech.ClearSelection();
                dgvEtudRech.Rows[0].Selected = true;
                if (dgvEtudRech.CurrentRow != null)
                {
                    dgvEtudRech.CurrentCell = dgvEtudRech.Rows[0].Cells[0];
                }
                var nom = dgvEtudRech.Rows[0].Cells["Nom"]?.Value?.ToString() ?? "";
                lblEtudiantSelectionne.Text = string.IsNullOrWhiteSpace(nom) ? "(vide)" : nom;
            }
            else
            {
                lblEtudiantSelectionne.Text = "(aucun)";
            }
        }

        private void ChargerLivresDispoPourPret()
        {
            string filter = txtTitreLivrePret.Text.Trim();
            string q = "SELECT IdLivre, Titre, Auteur FROM Livres WHERE Disponible > 0";

            if (!string.IsNullOrWhiteSpace(filter))
                q += " AND Titre LIKE '%' + @f + '%'";

            var da = new SqlDataAdapter(q, Database.GetConnection());
            if (!string.IsNullOrWhiteSpace(filter))
                da.SelectCommand.Parameters.AddWithValue("@f", filter);

            var dt = new DataTable();
            da.Fill(dt);
            dgvLivresDispo.DataSource = dt;

            // Sélection auto + label
            if (dgvLivresDispo.Rows.Count > 0)
            {
                dgvLivresDispo.ClearSelection();
                dgvLivresDispo.Rows[0].Selected = true;
                if (dgvLivresDispo.CurrentRow != null)
                {
                    dgvLivresDispo.CurrentCell = dgvLivresDispo.Rows[0].Cells[0];
                }
                var titre = dgvLivresDispo.Rows[0].Cells["Titre"]?.Value?.ToString() ?? "";
                lblLivreSelectionne.Text = string.IsNullOrWhiteSpace(titre) ? "(vide)" : titre;
            }
            else
            {
                lblLivreSelectionne.Text = "(aucun livre disponible)";
            }
        }

        // ──────────────────────────────────────────────
        //                   ÉVÉNEMENTS SÉLECTION
        // ──────────────────────────────────────────────

        private void dgvLivres_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLivres.SelectedRows.Count > 0)
            {
                var row = dgvLivres.SelectedRows[0];
                selectedLivreId = Convert.ToInt32(row.Cells["IdLivre"].Value ?? 0);
                txtTitreLivre.Text = row.Cells["Titre"].Value?.ToString() ?? "";
                txtAuteurLivre.Text = row.Cells["Auteur"].Value?.ToString() ?? "";
                txtISBNLivre.Text = row.Cells["ISBN"].Value?.ToString() ?? "";
                numExemplaires.Value = Convert.ToInt32(row.Cells["Exemplaires"].Value ?? 1);
            }
            else
            {
                selectedLivreId = 0;
                txtTitreLivre.Clear();
                txtAuteurLivre.Clear();
                txtISBNLivre.Clear();
                numExemplaires.Value = 1;
            }
        }

        private void dgvEtudiants_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEtudiants.SelectedRows.Count > 0)
            {
                selectedEtudiantId = Convert.ToInt32(dgvEtudiants.SelectedRows[0].Cells["Id"].Value ?? 0);
                string statut = dgvEtudiants.SelectedRows[0].Cells["Statut"].Value?.ToString() ?? "";
                btnValider.Enabled = (statut == "En attente");
                btnRefuser.Enabled = (statut == "En attente");
            }
            else
            {
                selectedEtudiantId = 0;
                btnValider.Enabled = false;
                btnRefuser.Enabled = false;
            }
        }

        private void dgvEtudRech_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEtudRech.SelectedRows.Count > 0)
            {
                var nom = dgvEtudRech.SelectedRows[0].Cells["Nom"]?.Value?.ToString() ?? "";
                lblEtudiantSelectionne.Text = string.IsNullOrWhiteSpace(nom) ? "(vide)" : nom;
            }
            else
            {
                lblEtudiantSelectionne.Text = "(aucun)";
            }
        }

        private void dgvLivresDispo_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLivresDispo.SelectedRows.Count > 0)
            {
                var titre = dgvLivresDispo.SelectedRows[0].Cells["Titre"]?.Value?.ToString() ?? "";
                lblLivreSelectionne.Text = string.IsNullOrWhiteSpace(titre) ? "(vide)" : titre;
            }
            else
            {
                lblLivreSelectionne.Text = "(aucun)";
            }
        }

        // ──────────────────────────────────────────────
        //                   ACTIONS LIVRES
        // ──────────────────────────────────────────────

        private void btnAjouterLivre_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitreLivre.Text))
            {
                MessageBox.Show("Le titre est obligatoire.", "Erreur");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                @"INSERT INTO Livres (Titre, Auteur, ISBN, Exemplaires, Disponible) 
                  VALUES (@t, @a, @i, @e, @e)", conn);

            cmd.Parameters.AddWithValue("@t", txtTitreLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtAuteurLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@i", txtISBNLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@e", (int)numExemplaires.Value);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Livre ajouté avec succès.", "Succès");
            ChargerLivres();

            txtTitreLivre.Clear();
            txtAuteurLivre.Clear();
            txtISBNLivre.Clear();
            numExemplaires.Value = 1;
        }

        private void btnModifierLivre_Click(object sender, EventArgs e)
        {
            if (selectedLivreId == 0)
            {
                MessageBox.Show("Sélectionnez un livre à modifier.", "Information");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                @"UPDATE Livres SET Titre=@t, Auteur=@a, ISBN=@i, Exemplaires=@e 
                  WHERE IdLivre=@id", conn);

            cmd.Parameters.AddWithValue("@t", txtTitreLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@a", txtAuteurLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@i", txtISBNLivre.Text.Trim());
            cmd.Parameters.AddWithValue("@e", (int)numExemplaires.Value);
            cmd.Parameters.AddWithValue("@id", selectedLivreId);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Livre modifié avec succès.", "Succès");
            ChargerLivres();
        }

        private void btnSupprimerLivre_Click(object sender, EventArgs e)
{
    if (selectedLivreId == 0)
    {
        MessageBox.Show("Sélectionnez un livre à supprimer.", "Information");
        return;
    }

    using var conn = Database.GetConnection();
    conn.Open();

    // Vérifier s'il y a des prêts associés (en cours OU rendus)
    using var checkCmd = new SqlCommand(
        "SELECT COUNT(*) FROM Prets WHERE IdLivre = @id", conn);
    checkCmd.Parameters.AddWithValue("@id", selectedLivreId);
    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

    if (count > 0)
    {
        MessageBox.Show("Impossible de supprimer ce livre : il est référencé dans un ou plusieurs prêts (même rendus). Retournez d'abord tous les exemplaires ou supprimez les prêts concernés.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
    }

    // Si aucun prêt → on peut supprimer
    if (MessageBox.Show("Voulez-vous vraiment supprimer ce livre ?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes)
        return;

    using var cmd = new SqlCommand("DELETE FROM Livres WHERE IdLivre = @id", conn);
    cmd.Parameters.AddWithValue("@id", selectedLivreId);
    cmd.ExecuteNonQuery();

    MessageBox.Show("Livre supprimé avec succès.", "Succès");
    ChargerLivres();

    selectedLivreId = 0;
    txtTitreLivre.Clear();
    txtAuteurLivre.Clear();
    txtISBNLivre.Clear();
    numExemplaires.Value = 1;
}

        // ──────────────────────────────────────────────
        //                   ACTIONS ÉTUDIANTS
        // ──────────────────────────────────────────────

        private void btnAjouterEtudiant_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatEtud.Text) ||
                string.IsNullOrWhiteSpace(txtNomEtud.Text) ||
                string.IsNullOrWhiteSpace(txtEmailEtud.Text) ||
                string.IsNullOrWhiteSpace(txtMdpEtud.Text))
            {
                MessageBox.Show("Tous les champs sont obligatoires.", "Erreur");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                @"INSERT INTO Utilisateurs (Matricule, Nom, Email, MotDePasse, Role, EstValide) 
                  VALUES (@mat, @nom, @email, @mdp, 'Etudiant', 1)", conn);

            cmd.Parameters.AddWithValue("@mat", txtMatEtud.Text.Trim());
            cmd.Parameters.AddWithValue("@nom", txtNomEtud.Text.Trim());
            cmd.Parameters.AddWithValue("@email", txtEmailEtud.Text.Trim());
            cmd.Parameters.AddWithValue("@mdp", txtMdpEtud.Text);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Étudiant ajouté et validé directement.", "Succès");
                ChargerEtudiants();

                txtMatEtud.Clear();
                txtNomEtud.Clear();
                txtEmailEtud.Clear();
                txtMdpEtud.Clear();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Ce matricule existe déjà.", "Erreur");
                else
                    MessageBox.Show("Erreur lors de l'ajout : " + ex.Message);
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (dgvEtudiants.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgvEtudiants.SelectedRows[0].Cells["Id"].Value);

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("UPDATE Utilisateurs SET EstValide = 1 WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Compte validé avec succès.", "Succès");
            ChargerEtudiants();
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            if (dgvEtudiants.SelectedRows.Count == 0) return;

            if (MessageBox.Show("Voulez-vous supprimer cette demande ?", "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dgvEtudiants.SelectedRows[0].Cells["Id"].Value);

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Utilisateurs WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Demande supprimée.", "Succès");
            ChargerEtudiants();
        }

        // ──────────────────────────────────────────────
        //                   ACTIONS PRÊTS
        // ──────────────────────────────────────────────

        private void btnCreerPret_Click(object sender, EventArgs e)
        {
            if (dgvEtudRech.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un étudiant.", "Erreur");
                return;
            }

            if (dgvLivresDispo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un livre disponible.", "Erreur");
                return;
            }

            int idEtud = Convert.ToInt32(dgvEtudRech.SelectedRows[0].Cells["Id"].Value);
            int idLivre = Convert.ToInt32(dgvLivresDispo.SelectedRows[0].Cells["IdLivre"].Value);

            using var conn = Database.GetConnection();
            conn.Open();

            // Vérifier qu'il reste au moins 1 exemplaire
            using var checkCmd = new SqlCommand("SELECT Disponible FROM Livres WHERE IdLivre = @id", conn);
            checkCmd.Parameters.AddWithValue("@id", idLivre);
            int dispo = Convert.ToInt32(checkCmd.ExecuteScalar() ?? 0);

            if (dispo <= 0)
            {
                MessageBox.Show("Ce livre n'a plus d'exemplaire disponible.", "Erreur");
                return;
            }

            using var tran = conn.BeginTransaction();

            try
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Prets (IdEtudiant, IdLivre, DateEmprunt, DateRetourPrevue, DateRetourReelle)
                      VALUES (@etud, @livre, GETDATE(), DATEADD(DAY, 7, GETDATE()), NULL)", conn, tran);

                cmd.Parameters.AddWithValue("@etud", idEtud);
                cmd.Parameters.AddWithValue("@livre", idLivre);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "UPDATE Livres SET Disponible = Disponible - 1 WHERE IdLivre = @livre";
                cmd.ExecuteNonQuery();

                tran.Commit();
                MessageBox.Show("Prêt créé avec succès (durée : 7 jours)", "Succès");

                ChargerPrets();
                ChargerLivresDispoPourPret();
                ChargerEtudiantsPourPret();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Erreur lors de la création du prêt :\n" + ex.Message, "Erreur");
            }
        }

        private void btnMarquerRetour_Click(object sender, EventArgs e)
        {
            if (dgvPrets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un prêt à marquer comme rendu.", "Information");
                return;
            }

            int pretId = Convert.ToInt32(dgvPrets.SelectedRows[0].Cells["IdPret"].Value);

            using var conn = Database.GetConnection();
            conn.Open();

            using var tran = conn.BeginTransaction();
            try
            {
                using var cmd = new SqlCommand(
                    "UPDATE Prets SET DateRetourReelle = GETDATE() WHERE IdPret = @pid", conn, tran);
                cmd.Parameters.AddWithValue("@pid", pretId);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "UPDATE Livres SET Disponible = Disponible + 1 WHERE IdLivre = (SELECT IdLivre FROM Prets WHERE IdPret = @pid)";
                cmd.ExecuteNonQuery();

                tran.Commit();
                MessageBox.Show("Livre marqué comme rendu.", "Succès");
                ChargerPrets();
            }
            catch (Exception ex)
            {
                tran.Rollback();
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // ──────────────────────────────────────────────
        //                   AUTRES BOUTONS
        // ──────────────────────────────────────────────

        private void btnExportStats_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Fichiers CSV (*.csv)|*.csv",
                FileName = "Statistiques_Top_Livres.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using var sw = new StreamWriter(sfd.FileName);
                sw.WriteLine("Titre,Nombre d'emprunts");

                foreach (DataGridViewRow row in dgvTopLivres.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string titre = row.Cells["Titre"].Value?.ToString()?.Replace("\"", "\"\"") ?? "";
                        string nb = row.Cells["Nb"].Value?.ToString() ?? "0";
                        sw.WriteLine($"\"{titre}\",{nb}");
                    }
                }

                MessageBox.Show("Export terminé !", "Succès");
            }
        }

        private void btnRechercherLivres_Click(object sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void btnRechercherEtudiants_Click(object sender, EventArgs e)
        {
            ChargerEtudiants();
        }

        private void btnEnregistrerProfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Nom et email sont obligatoires.", "Erreur");
                return;
            }

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Utilisateurs SET Nom = @n, Email = @e, MotDePasse = @p WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@n", txtNom.Text.Trim());
            cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtMotDePasse.Text);
            cmd.Parameters.AddWithValue("@id", 1); // ← À remplacer par l'ID réel

            cmd.ExecuteNonQuery();
            MessageBox.Show("Profil mis à jour avec succès.", "Succès");
        }
    }
}