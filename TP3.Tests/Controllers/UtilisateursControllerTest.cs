using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using TP3.Controllers;
using TP3.Models.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;
using Moq;
using TP3.Models.DataManager;
using TP3.Models.Repository;

namespace TP3.Tests.Controllers
{
    [TestClass]
    public class UtilisateursControllerTest
    {
        private UtilisateursController controller;
        private SeriesDbContext context;
        private IDataRepository<Utilisateur> dataRepository;
        public UtilisateursControllerTest()
        {
            var builder = new DbContextOptionsBuilder<SeriesDbContext>().UseNpgsql("Host=localhost;Database=seriesdb;Username=postgres;Password=postgres");
            context = new SeriesDbContext(builder.Options);
            dataRepository = new UtilisateurManager(context);
            controller = new UtilisateursController(dataRepository);
        }

        [TestMethod]
        public void GetUtilisateurs_ReturnsAll()
        {
            var expected =  context.Utilisateurs.ToList();
            var result = controller.GetUtilisateurs().Result.Value.ToList();
            Assert.AreEqual(expected.Count, result.Count);
            for (int i = 0; i < expected.Count; i++)
                Assert.AreEqual(expected[i].UtilisateurId, result[i].UtilisateurId);
        }

        [TestMethod]
        public void GetUtilisateurById_ExistingId_ReturnsUser()
        {
            var expected =  context.Utilisateurs.FirstOrDefault();
            Assert.IsNotNull(expected, "La base de données doit contenir au moins un utilisateur");
            var result = controller.GetUtilisateurById(expected.UtilisateurId).Result.Value;
            Assert.AreEqual(expected.UtilisateurId, result.UtilisateurId);
        }

        [TestMethod]
        public void GetUtilisateurById_NonExistingId_ReturnsNotFound()
        {
            var result = controller.GetUtilisateurById(-1).Result.Result;
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void GetUtilisateurByEmail_ExistingEmail_ReturnsUser()
        {
            var expected = context.Utilisateurs.FirstOrDefault();
            Assert.IsNotNull(expected, "La base de données doit contenir au moins un utilisateur");
            var actionResult = controller.GetUtilisateurByEmail(expected.Mail).Result;
            var result = actionResult.Value;
            Assert.IsNotNull(result);
            Assert.AreEqual(expected.Mail, result.Mail);
        }


        [TestMethod]
        public void GetUtilisateurByEmail_NonExistingEmail_ReturnsNotFound()
        {
            var result = controller.GetUtilisateurByEmail("notfound@email.com").Result;

            Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void PostUtilisateur_ModelValidated_CreationOK()
        {

            int chiffre = 1201;
            Utilisateur userAtester = new Utilisateur()
            {
                Nom = "MACHIN",
                Prenom = "Luc",
                Mobile = "0606070809",
                Mail = "machin" + chiffre + "@gmail.com",
                Pwd = "Toto1234!",
                Rue = "Chemin de Bellevue",
                CodePostal = "74940",
                Ville = "Annecy-le-Vieux",
                Pays = "France",
                Latitude = null,
                Longitude = null
            };
            var result = controller.PostUtilisateur(userAtester).Result;
            Utilisateur? userRecupere =  context.Utilisateurs.Where(u => u.Mail.ToUpper() == userAtester.Mail.ToUpper()).FirstOrDefault();
            userAtester.UtilisateurId = userRecupere.UtilisateurId;
            Assert.AreEqual(userRecupere, userAtester, "Utilisateurs pas identiques");
        }

  [TestMethod]
        public void PostUtilisateur_ModelValidated_CreationOK_AvecMoq()
        {
            // Arrange
            var mockRepository = new Mock<IDataRepository<Utilisateur>>();
            var userController = new UtilisateursController(mockRepository.Object);

            Utilisateur user = new Utilisateur
            {
                Nom = "POISSON",
                Prenom = "Pascal",
                Mobile = "0102030405",
                Mail = "poisson@gmail.com",
                Pwd = "Toto12345678!",
                Rue = "Chemin de Bellevue",
                CodePostal = "74940",
                Ville = "Annecy-le-Vieux",
                Pays = "France"
            };

            // Act
            var actionResult = userController.PostUtilisateur(user).Result;

            // Assert
            Assert.IsInstanceOfType(actionResult, typeof(ActionResult<Utilisateur>));
            Assert.IsInstanceOfType(actionResult.Result, typeof(CreatedAtActionResult));
            var result = actionResult.Result as CreatedAtActionResult;
            Assert.IsInstanceOfType(result.Value, typeof(Utilisateur));
            user.UtilisateurId = ((Utilisateur)result.Value).UtilisateurId;
            Assert.AreEqual(user, (Utilisateur)result.Value);
        }

        [TestMethod]
        public void GetUtilisateurById_ExistingId_ReturnsUser_AvecMoq()
        {
            // Arrange
            Utilisateur user = new Utilisateur
            {
                UtilisateurId = 1,
                Nom = "Calida",
                Prenom = "Lilley",
                Mail = "clilleymd@last.fm",
                Pwd = "Toto12345678!"
            };

            var mockRepository = new Mock<IDataRepository<Utilisateur>>();
            mockRepository.Setup(x => x.GetById(1)).Returns(user); // tu adaptes selon ta signature

            var controller = new UtilisateursController(mockRepository.Object);

            // Act
            var actionResult = controller.GetUtilisateurById(1).Result;

            // Assert
            Assert.IsNotNull(actionResult.Value);
            Assert.AreEqual(user, actionResult.Value);
        }

        [TestMethod]
        public void GetUtilisateurById_UnknownId_ReturnsNotFound_AvecMoq()
        {
            var mockRepository = new Mock<IDataRepository<Utilisateur>>();
            var controller = new UtilisateursController(mockRepository.Object);

            // Act
            var actionResult = controller.GetUtilisateurById(0).Result;

            // Assert
            Assert.IsInstanceOfType(actionResult.Result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void DeleteUtilisateurTest_AvecMoq()
        {
            // Arrange
            Utilisateur user = new Utilisateur
            {
                UtilisateurId = 1,
                Nom = "Test",
                Prenom = "Delete"
            };

            var mockRepository = new Mock<IDataRepository<Utilisateur>>();
            mockRepository.Setup(x => x.GetById(1)).Returns(user);

            var controller = new UtilisateursController(mockRepository.Object);

            // Act
            var actionResult = controller.DeleteUtilisateur(1).Result;

            // Assert
            Assert.IsInstanceOfType(actionResult, typeof(NoContentResult));
        }

        [TestMethod]
        public void PutUtilisateur_Success_AvecMoq()
        {
            // Arrange
            var original = new Utilisateur
            {
                UtilisateurId = 42,
                Nom = "Ancien",
                Prenom = "Utilisateur",
                Mail = "ancien@mail.com",
                Pwd = "Toto12345678!"
            };
            var modified = new Utilisateur
            {
                UtilisateurId = 42,
                Nom = "Nouveau",
                Prenom = "Utilisateur",
                Mail = "nouveau@mail.com",
                Pwd = "Toto12345678!"
            };

            var mockRepository = new Moq.Mock<IDataRepository<Utilisateur>>();
            mockRepository.Setup(r => r.GetById(42)).Returns(original);
            mockRepository.Setup(r => r.Update(original, modified))
                          .Callback<Utilisateur, Utilisateur>((o, m) =>
                          {
                              // Simule l'effet de Update sur l'objet original
                              o.Nom = m.Nom;
                              o.Mail = m.Mail;
                          });

            var localController = new UtilisateursController(mockRepository.Object);

            // Act
            var actionResult = localController.PutUtilisateur(42, modified).Result;

            // Assert
            Assert.IsInstanceOfType(actionResult, typeof(NoContentResult));
            mockRepository.Verify(r => r.GetById(42), Times.Once);
            mockRepository.Verify(r => r.Update(original, modified), Times.Once);
            Assert.AreEqual("Nouveau", original.Nom, "Le nom devrait être mis à jour");
            Assert.AreEqual("nouveau@mail.com", original.Mail, "Le mail devrait être mis à jour");
        }

        [TestMethod]
        public void GetUtilisateursDto_ReturnsListOfDto()
        {
            // Act
            var actionResult = controller.GetUtilisateursDto().Result;

            // Assert
            Assert.IsNotNull(actionResult);
            Assert.IsInstanceOfType(actionResult.Result, typeof(OkObjectResult));
            var okResult = actionResult.Result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOfType(okResult.Value, typeof(IEnumerable<TP3.Models.DTO.UtilisateurDTO>));
        }

        [TestMethod]
        public void GetNotationsDto_ReturnsListOfNotationDto()
        {
            // Act
            var actionResult = controller.GetNotationsDto().Result;

            // Assert
            Assert.IsNotNull(actionResult);
            Assert.IsInstanceOfType(actionResult.Result, typeof(OkObjectResult));
            var okResult = actionResult.Result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.IsInstanceOfType(okResult.Value, typeof(IEnumerable<TP3.Models.DTO.NotationDTO>));
        }

        [TestMethod]
        public void GetUtilisateursDto_VerifyDtoStructure()
        {
            // Act
            var actionResult = controller.GetUtilisateursDto().Result;
            var okResult = actionResult.Result as OkObjectResult;
            var dtos = okResult?.Value as IEnumerable<TP3.Models.DTO.UtilisateurDTO>;

            // Assert
            Assert.IsNotNull(dtos);
            var dtoList = dtos.ToList();
            if (dtoList.Count > 0)
            {
                var firstDto = dtoList.First();
                Assert.IsNotNull(firstDto.Nom);
                Assert.IsTrue(firstDto.NoteMoyenne >= 0.0);
            }
        }

        [TestMethod]
        public void GetNotationsDto_VerifyDtoStructure()
        {
            // Act
            var actionResult = controller.GetNotationsDto().Result;
            var okResult = actionResult.Result as OkObjectResult;
            var dtos = okResult?.Value as IEnumerable<TP3.Models.DTO.NotationDTO>;

            // Assert
            Assert.IsNotNull(dtos);
            var dtoList = dtos.ToList();
            if (dtoList.Count > 0)
            {
                var firstDto = dtoList.First();
                Assert.IsNotNull(firstDto.NomUtilisateur);
                Assert.IsNotNull(firstDto.TitreSerie);
                Assert.IsTrue(firstDto.Note >= 0 && firstDto.Note <= 5);
            }
        }
    }
}
