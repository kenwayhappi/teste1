using System;
using System.Collections.Generic;
using System.Text;

public class Livre
{
    public int IdLivre { get; set; }
    public string Titre { get; set; }
    public string Auteur { get; set; }
    public string ISBN { get; set; }
    public int Exemplaires { get; set; }
    public bool Disponible { get; set; }

    public Livre() { }
}

