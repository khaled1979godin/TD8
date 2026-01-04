namespace GestionScolarite.ViewLayer
{
    public class InscriptionView
    {
        public int AfficherMenuInscription()
        {
            Console.WriteLine("\n--- GESTION DES INSCRIPTIONS ---");
            Console.WriteLine("1. Lister les inscriptions d'un étudiant");
            Console.WriteLine("2. Lister les inscriptions d'un cours");
            Console.WriteLine("3. Inscrire un étudiant à un cours");
            Console.WriteLine("4. Désinscrire un étudiant d'un cours");
            Console.WriteLine("0. Retour au menu principal");
            Console.Write("Choix : ");
            int.TryParse(Console.ReadLine(), out int choix);
            return choix;
        }

        public int DemanderIdEtudiant()
        {
            Console.Write("ID de l’étudiant : ");
            int.TryParse(Console.ReadLine(), out int id);
            return id;
        }

        public int DemanderIdCours()
        {
            Console.Write("ID du cours : ");
            int.TryParse(Console.ReadLine(), out int id);
            return id;
        }

        public string DemanderSession()
        {
            Console.Write("Session (ex: H2026, E2026...) : ");
            return (Console.ReadLine() ?? "").Trim();
        }

        public int? DemanderNoteOptionnelle()
        {
            Console.Write("Note (laisser vide si aucune) : ");
            var saisie = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(saisie)) return null;
            return int.TryParse(saisie, out int note) ? note : null;
        }

        public void AfficherListe(List<(int etudiantId, string etudiantNom, int coursId, string coursTitre, string session, int? note)> inscriptions)
        {
            Console.WriteLine("\nInscriptions :");
            if (inscriptions.Count == 0)
            {
                Console.WriteLine("(Aucune inscription)");
                return;
            }

            foreach (var i in inscriptions)
            {
                string noteTxt = i.note.HasValue ? i.note.Value.ToString() : "-";
                Console.WriteLine($"E[{i.etudiantId}] {i.etudiantNom}  |  C[{i.coursId}] {i.coursTitre}  |  {i.session}  |  Note: {noteTxt}");
            }
        }

        public void AfficherMessage(string message) => Console.WriteLine(message);
    }
}
