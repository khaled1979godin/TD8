namespace GestionScolarite.ModelLayer
{
    
    public class Professeur
    {
        private int id;
        private string prenom = "";
        private string nom = "";
        private string departement = "";

        public int Id { get => id; set => id = value; }
        public string Prenom { get => prenom; set => prenom = value ?? ""; }
        public string Nom { get => nom; set => nom = value ?? ""; }
        public string Departement { get => departement; set => departement = value ?? ""; }

        public Professeur() { }
    }
}
