using System;
using System.Collections.Generic;
using GestionScolarite.ModelLayer;

namespace GestionScolarite.ViewLayer
{
    public class CoursView : ICoursView
    {
        

        public int AfficherMenuCours()
        {
            Console.WriteLine("\n--- GESTION DES COURS ---");
            Console.WriteLine("1. Lister les cours");
            Console.WriteLine("2. Ajouter un cours");
            Console.WriteLine("3. Modifier un cours");
            Console.WriteLine("4. Supprimer un cours");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Choix : ");
            int.TryParse(Console.ReadLine(), out int choix);
            return choix;
        }

        public (string titre, string code) SaisirInfosCours()
        {
            Console.Write("Titre : ");
            string titre = Console.ReadLine() ?? "";
            Console.Write("Code : ");
            string code = Console.ReadLine() ?? "";
            return (titre, code);
        }

        public int DemanderIdCours()
        {
            Console.Write("ID du cours : ");
            int.TryParse(Console.ReadLine(), out int id);
            return id;
        }

        public void AfficherListe(List<(int id, string titre, string code)> cours)
        {
            Console.WriteLine("\nListe des cours :");
            foreach (var c in cours)
            {
                Console.WriteLine($"[{c.id}] {c.titre} - {c.code}");
            }
        }

        // Permet aux contrôleurs (et aux tests unitaires via Moq) de passer directement des objets Cours.
        public void AfficherListeCours(List<Cours> cours)
        {
            var liste = new List<(int id, string titre, string code)>();
            foreach (var c in cours)
            {
                liste.Add((c.Id, c.Titre, c.Code));
            }
            AfficherListe(liste);
        }



        public void AfficherMessage(string message) => Console.WriteLine(message);
    }
}
