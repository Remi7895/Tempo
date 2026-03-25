using System;
using System.Collections.Generic;

namespace Tempo
{

    

    class Poste
    {
        // Attributs
        private int numPoste;
        private int numTravee;
        private int numRangee;
        private List<Poste> lesPostesVisibles; // Collection des postes vus par le poste courant

        // Propriétés (font office d'accesseurs)
        public int NumPoste
        {
            get
            { return this.numPoste; }
            set
            { this.numPoste = value; }
        }
        public int NumTravee
        {
            get
            { return this.numTravee; }
            set
            { this.numTravee = value; }
        }
        public int NumRangee
        {
            get
            { return this.numRangee; }
            set
            { this.numRangee = value; }
        }
        public List<Poste> LesPostesVisibles
        {
            get
            { return this.lesPostesVisibles; }
            set
            { this.lesPostesVisibles = value; }
        }

        // Constructeur (+ surcharge)
        public Poste(int unNumero, int uneTravee, int uneRangee, List<Poste> desPostesVisibles)
        {
            this.numPoste = unNumero;
            this.numTravee = uneTravee;
            this.numRangee = uneRangee;

            // Solution avec partage de références entre les collections
            this.lesPostesVisibles = desPostesVisibles;
        }

        public Poste(int unNumero, int uneTravee, int uneRangee)
        {
            this.numPoste = unNumero;
            this.numTravee = uneTravee;
            this.numRangee = uneRangee;
            this.lesPostesVisibles = new List<Poste>();
        }
    }
}
