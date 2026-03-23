using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace teste1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMatricule.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            using (SqlConnection conn = Database.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT Id, Role, EstValide 
                        FROM Utilisateurs 
                        WHERE Matricule = @mat AND MotDePasse = @pass";

                    using SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mat", txtMatricule.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    using SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = Convert.ToInt32(reader["Id"]);
                        string role = reader["Role"].ToString();
                        bool estValide = Convert.ToBoolean(reader["EstValide"]);

                        if (!estValide)
                        {
                            MessageBox.Show("Votre compte est en attente de validation par l'administration.");
                            return;
                        }

                        MessageBox.Show($"Connexion réussie ! Bienvenue {role}");

                        this.Hide();

                        if (role == "Admin")
                        {
                            FormAdmin fAdmin = new FormAdmin();
                            fAdmin.Show();
                        }
                        else
                        {
                            FormEtudiant fEtud = new FormEtudiant(userId);
                            fEtud.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Matricule ou mot de passe incorrect.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur technique : " + ex.Message);
                }
            }
        }

        private void lnkInscription_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormInscription f = new FormInscription();
            f.ShowDialog();
        }

        private void linkLInscription_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormInscription fInscription = new FormInscription();
            fInscription.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}