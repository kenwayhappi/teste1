using System;
using System.Collections.Generic;
using System.Text;

namespace teste1
{
    public class Pret
    {
        public int IdPret { get; set; }
        public int IdEtudiant { get; set; } // Lien vers Utilisateur
        public int IdLivre { get; set; }    // Lien vers Livre
        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourReelle { get; set; } // "?" signifie qu'elle peut être vide (NULL)
        public string Statut { get; set; } // "En cours" ou "Rendu"

        public Pret()
        {
            this.DateEmprunt = DateTime.Now;
            this.DateRetourPrevue = DateTime.Now.AddDays(14); // Par exemple 2 semaines de prêt
            this.Statut = "En cours";
        }
    }
}
