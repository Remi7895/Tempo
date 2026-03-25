using System;
using System.Collections.Generic;

/*
La société MERTZEL, intervient dans le conseil et la formation en langues étrangères. 
Elle s’adresse principalement aux entreprises de la région qui ont impérativement besoin d’employés 
pratiquant plusieurs langues. 

À cette fin, la société MERTZEL propose à ses sociétés clientes différents tests de positionnement lors 
de l’embauche ou à l’occasion de bilans de compétences de leurs employés. Actuellement l’essentiel des 
activités est réalisé manuellement et les formateurs passent beaucoup de temps à éditer puis à corriger 
les tests. En raison d’une demande croissante, le gérant de la société MERTZEL a décidé d'informatiser 
ce domaine d’activité.

Placement des candidats
-----------------------
Les tests ont lieu chaque jour sur des postes informatiques situés dans des salles de la société MERTZEL 
affectées à cet usage. Pour être adaptées aux tests, ces salles subissent des modifications fréquentes par 
l’ajout ou la suppression de postes. 

Le même jour et à la même heure, des tests différents (niveau, langue) peuvent être passés par des employés 
de diverses organisations. Selon la disposition des postes, qui n’est pas forcément linéaire, un candidat peut 
voir l’écran d’autres postes. 

L’écran du poste qu’il occupe peut également être vu par d’autres candidats.

Besoins exprimés
----------------
    • Le responsable des tests de la société MERTZEL désire placer les candidats de façon à ce qu’ils ne soient 
      pas tentés par la lecture des réponses sur des écrans voisins. 
    • Les renseignements concernant la visibilité entre postes sont déterminés en faisant des essais dans la salle. Le poste 7 par exemple ne voit pas le poste 3 parce qu’il en est trop éloigné. 
    • Pour placer les employés effectuant leurs tests, on envisage de développer une application informatique à 
      l’aide d’un langage à objets. Deux classes METIER ont été mises en oeuvre : POSTE & SALLE.

Travail à faire
---------------
A ECRIRE les méthodes suivantes de la classe SALLE : ajouterPoste() & retirerPoste()
*/
namespace Tempo
{
    class Program
    {
        // Méthode d'affichage de la composition d'une salle
        // Cette méthode sera utilisée dans la fonction Main()
        public static void Afficher_Salle(Salle s)
        {
            foreach (Poste p in s.LesPostes)
            {
                Console.WriteLine("POSTE {0}, travée {1}, rangée {2}", p.NumPoste, p.NumTravee, p.NumRangee);
                if (p.LesPostesVisibles.Count == 0)
                    Console.WriteLine("\tNe voit aucun poste");
                else
                {
                    foreach (Poste pv in p.LesPostesVisibles)
                        Console.WriteLine("\tVoit le poste {0}, travée {1}, rangée {2}", pv.NumPoste, pv.NumTravee, pv.NumRangee);
                }

                Console.WriteLine();
            }
        }
        
        static void Main(string[] args)
        {
            /*
                TRAVEE 1   TRAVEE 2   TRAVEE 3
              ___________I__________I__________
                 [P1]    I          I  [P5]     // RANGEE 1
                         I          I      
               XXXXXXXXX I          I           
                 [P2]    I   [P3]   I           // RANGEE 2
                         I          I
                         I          I  [P6]     // RANGEE 3
                         I          I           
                         I   [P4]   I           // RANGEE 4
                         I          I       
                         I          I  [P7]     // RANGEE 5

                 P1 et P2 et P5 ne voient aucun poste
                 P3 voit P1 et P5
                 P4 voit P2, P3 et P6
                 P6 voit P3 et P5
                 P7 voit P4 et P6
             */

            // Les POSTES
            // Rappel : new Poste
            //              ( numéro de poste,
            //                numéro de travée,
            //                numéro de rangée
            //              ) 
            Poste p1 = new Poste(1, 1, 1); 
            Poste p2 = new Poste(2, 1, 2); 
            Poste p3 = new Poste(3, 2, 2);
            Poste p4 = new Poste(4, 2, 4);  
            Poste p5 = new Poste(5, 3, 1);
            Poste p6 = new Poste(6, 3, 3); 
            Poste p7 = new Poste(7, 3, 5);  

            // La SALLE
            Salle a210 = new Salle("A210");
            /*
                P1 et P2 et P5 ne voient aucun poste
                P3 voit P1 et P5
                P4 voit P2, P3 et P6
                P6 voit P3 et P5
                P7 voit P4 et P6
            */
            a210.ajouterPoste(p1, new List<Poste> { p3 });      // P1 vu par P3 
            a210.ajouterPoste(p2, new List<Poste> { p4 });      // P2 vu par P4
            a210.ajouterPoste(p3, new List<Poste> { p4, p6 });  // P3 vu par P4 & P6
            a210.ajouterPoste(p4, new List<Poste> { p7 });      // P4 vu par P7
            a210.ajouterPoste(p5, new List<Poste> { p3, p6 });  // P5 vu par P3 & P6
            a210.ajouterPoste(p6, new List<Poste> { p4, p7 });  // P6 vu par P4 & P7
            a210.ajouterPoste(p7, new List<Poste>());           // P7 vu par AUCUN

            // RECAPITULATIF
            Program.Afficher_Salle(a210);

            Console.ReadKey();
            Console.Clear();

            // RETIRER UN POSTE (P3 visible par P4 & P6)
            a210.retirerPoste(p3);
            Program.Afficher_Salle(a210);

            Console.ReadKey();
        }
    }
}
