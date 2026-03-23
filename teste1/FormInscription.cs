using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace teste1
{
    public partial class FormInscription : Form
    {
        public FormInscription()
        {
            InitializeComponent();
        }

        private void btnSInscrire_Click(object sender, EventArgs e)
{
    // 1. VERIFICATION : Est-ce que les champs sont vides ?
    if (string.IsNullOrWhiteSpace(txtMatricule.Text) || 
        string.IsNullOrWhiteSpace(txtNom.Text) || 
        string.IsNullOrWhiteSpace(txtEmail.Text) || 
        string.IsNullOrWhiteSpace(txtPassword.Text))
    {
        MessageBox.Show("Erreur : Tous les champs sont obligatoires !");
        return; // On arrête tout ici, le code ne va pas vers la BD
    }

    Utilisateur nouveau = new Utilisateur();
    nouveau.Matricule = txtMatricule.Text.Trim();
    nouveau.Nom = txtNom.Text.Trim();
    nouveau.Email = txtEmail.Text.Trim();
    nouveau.MotDePasse = txtPassword.Text.Trim();
    nouveau.Role = "Etudiant";
    nouveau.EstValide = false;

    using (SqlConnection conn = Database.GetConnection())
    {
        try
        {
            conn.Open();
            string query = "INSERT INTO Utilisateurs (Matricule, Nom, Email, MotDePasse, Role, EstValide) " +
                           "VALUES (@mat, @nom, @email, @pass, @role, @val)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@mat", nouveau.Matricule);
            cmd.Parameters.AddWithValue("@nom", nouveau.Nom);
            cmd.Parameters.AddWithValue("@email", nouveau.Email);
            cmd.Parameters.AddWithValue("@pass", nouveau.MotDePasse);
            cmd.Parameters.AddWithValue("@role", nouveau.Role);
            cmd.Parameters.AddWithValue("@val", nouveau.EstValide);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Votre demande d'inscription a été envoyée !");
            this.Close();
        }
        catch (SqlException ex)
        {
            // 2. UNICITÉ : Si SQL renvoie une erreur de doublon (Violation de clé unique)
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Erreur : Ce Matricule ou cet Email est déjà utilisé.");
            }
            else
            {
                MessageBox.Show("Erreur SQL : " + ex.Message);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erreur : " + ex.Message);
        }
    }
}

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
