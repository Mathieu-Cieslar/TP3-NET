using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using TP3.Controllers;
using TP3.Models.EntityFramework;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace TP3.Tests.Controllers
{
    [TestClass]
    public class UtilisateursControllerTest
    {
        private SeriesDbContext _context;
        private UtilisateursController _controller;

        public UtilisateursControllerTest()
        {
            var builder = new DbContextOptionsBuilder<SeriesDbContext>()
                .UseNpgsql("Host=localhost;Database=seriesdb;Username=postgres;Password=postgres"); // Adapter la chaîne
            _context = new SeriesDbContext(builder.Options);
            _controller = new UtilisateursController(_context);
        }

        [TestMethod]
        public void GetUtilisateurs_ReturnsAll()
        {
            var expected = _context.Utilisateurs.ToList();
            var result = _controller.GetUtilisateurs().Result.Value.ToList();
            Assert.AreEqual(expected.Count, result.Count);
            for (int i = 0; i < expected.Count; i++)
                Assert.AreEqual(expected[i].UtilisateurId, result[i].UtilisateurId);
        }

        [TestMethod]
        public void GetUtilisateurById_ExistingId_ReturnsUser()
        {
            var expected = _context.Utilisateurs.FirstOrDefault();
            var result = _controller.GetUtilisateurById(expected.UtilisateurId).Result.Value;
            Assert.AreEqual(expected.UtilisateurId, result.UtilisateurId);
        }

        [TestMethod]
        public void GetUtilisateurById_NonExistingId_ReturnsNotFound()
        {
            var result = _controller.GetUtilisateurById(-1).Result.Result;
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public void GetUtilisateurByEmail_ExistingEmail_ReturnsUser()
        {
            var expected = _context.Utilisateurs.FirstOrDefault();
            var result = (_controller.GetUtilisateurByEmail(expected.Mail).Result as OkObjectResult).Value as Utilisateur;
            Assert.AreEqual(expected.Mail, result.Mail);
        }

        [TestMethod]
        public void GetUtilisateurByEmail_NonExistingEmail_ReturnsNotFound()
        {
            var result = _controller.GetUtilisateurByEmail("notfound@email.com").Result;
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
            var result = _controller.PostUtilisateur(userAtester).Result;
            Utilisateur? userRecupere = _context.Utilisateurs.Where(u => u.Mail.ToUpper() == userAtester.Mail.ToUpper()).FirstOrDefault();
            userAtester.UtilisateurId = userRecupere.UtilisateurId;
            Assert.AreEqual(userRecupere, userAtester, "Utilisateurs pas identiques");
        }
    }
}
