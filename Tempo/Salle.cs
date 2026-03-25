using System;
using System.Collections.Generic;

namespace Tempo
{
    class Salle
    {
        // Attributs
        private string nom;
        private List<Poste> lesPostes;

        // Propriétés
        public string Nom
        {
            get
            { return this.nom; }
            set
            { this.nom = value; }
        }
        public List<Poste> LesPostes
        {
            get
            { return this.lesPostes; }
            set
            { this.lesPostes = value; }
        }

        // Constructeur
        public Salle(string nom)
        {
            this.nom = nom;
            this.lesPostes = new List<Poste>();
        }

        /* 
        Ajoute un poste dans la salle et met à jour les postes qui voient ce nouveau poste
        REMARQUE : les tests d'appartenance d'un poste se feront suivant sa référence
        et nom pas la valeur de l'attribut "numPoste".
        PARAMETRES : 
            - Référence Poste à ajouter à la salle
            - Une collection de Poste correspondant à tous ceux qui voient le
              Poste passé en paramètre (rappel : tout "objet" est en réalité
              une "référence - adresse mémoire" vers un objet. En conséquence,
              tout "objet" est toujours passé par référence à une fonction.
        */
        public void ajouterPoste(Poste unPoste, List<Poste> desPostesQuiVoient)
        {
            // ...
        }

        // Retire un poste de la salle et met à jour les postes qui voient ce poste
        public void retirerPoste(Poste unPoste)
        {
            // ...
        }

        /*
    A ECRIRE :
        ajouterPoste()
        retirerPoste()
    */
    }
}
