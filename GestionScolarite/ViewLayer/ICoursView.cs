using System.Collections.Generic;
using GestionScolarite.ModelLayer;

namespace GestionScolarite.ViewLayer
{
  
    public interface ICoursView
    {
        void AfficherListeCours(List<Cours> cours);
    }
}
