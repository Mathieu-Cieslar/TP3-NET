using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using TP3.Controllers;
using TP3.Models.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;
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
            var actionResult = controller.GetUtilisateurByEmail(expected.Mail).Result;
            var okResult = actionResult.Result as OkObjectResult;
            var result = okResult.Value as Utilisateur;
            Assert.AreEqual(expected.Mail, result.Mail);
        }


        [TestMethod]
        public void GetUtilisateurByEmail_NonExistingEmail_ReturnsNotFound()
        {
            var result = controller.GetUtilisateurByEmail("notfound@email.com").Result;
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void PostUtilisateur_ModelValidated_CreationOK()
        {

            int chiffre = 1200;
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
    }
}
