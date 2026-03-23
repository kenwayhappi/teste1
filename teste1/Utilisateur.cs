using System;
using System.Collections.Generic;
using System.Text;

namespace teste1
{
    public class Utilisateur
    {
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string MotDePasse { get; set; }
        public string Role { get; set; } = "Etudiant"; // Par défaut
        public bool EstValide { get; set; } = false;    // En attente
    }
}
