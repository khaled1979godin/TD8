using System.Collections.Generic;
using Moq;
using Xunit;
using GestionScolarite.ControlLayer;
using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;

public class ProfesseurControllerTests
{
    [Fact]
    public void ListerProfesseurs_DoitRecupererLaListeDuDAO_EtLaPasserALaVue()
    {
        // Arrange : données fictives
        var profsFictifs = new List<Professeur>
        {
            new Professeur { Id = 1, Prenom = "Sami", Nom = "Ben Ali", Departement = "Informatique" },
            new Professeur { Id = 2, Prenom = "Nadia", Nom = "Khelifi", Departement = "Mathématiques" }
        };

        // Mock d'un DAO inexistant (pas d'accès BD réel)
        var daoMock = new Mock<IProfesseurDAO>();
        daoMock.Setup(d => d.GetAll()).Returns(profsFictifs);

        // Mock de la vue
        var viewMock = new Mock<IProfesseurView>();

        var controller = new ProfesseurController(daoMock.Object, viewMock.Object);

        // Act
        controller.ListerProfesseurs();

        // Assert
        daoMock.Verify(d => d.GetAll(), Times.Once);
        viewMock.Verify(v => v.AfficherListeProfesseurs(profsFictifs), Times.Once);
    }
}
