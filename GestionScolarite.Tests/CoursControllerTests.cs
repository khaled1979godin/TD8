using System.Collections.Generic;
using Moq;
using Xunit;
using GestionScolarite.ControlLayer;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;
using GestionScolarite.DataAccessLayer.DAO.Interfaces;

public class CoursControllerTests
{
    [Fact]
    public void ListerCours_DoitRecupererLesCoursDuDAO_EtLesEnvoyerALaVue()
    {
        
        var coursFictifs = new List<Cours>
        {
            new Cours { Id = 1, Titre = "Programmation 1", Code = "INF101" },
            new Cours { Id = 2, Titre = "Base de données", Code = "INF201" }
        };

        var daoMock = new Mock<ICoursDAO>();
        daoMock.Setup(d => d.GetAll()).Returns(coursFictifs);

        var viewMock = new Mock<ICoursView>();

        var controller = new CoursController(daoMock.Object, viewMock.Object);

        // Act
        controller.ListerCours();

        // Assert
        daoMock.Verify(d => d.GetAll(), Times.Once);
        viewMock.Verify(v => v.AfficherListeCours(coursFictifs), Times.Once);
    }
}
