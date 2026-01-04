using System.Collections.Generic;
using GestionScolarite.ModelLayer;

namespace GestionScolarite.ViewLayer
{
    public interface IProfesseurView
    {
        void AfficherListeProfesseurs(List<Professeur> professeurs);
    }
}
