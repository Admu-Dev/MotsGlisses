using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Collections.Generic;
using MotsGlisses;

namespace TestProject1
{
    [TestClass]
    public class Test1
    {
        private Joueur joueur;
        private Dictionnaire dictionnaire;
        private Plateau plateau;

        private const string FichierDico = "Mots_Français.txt";
        private const string FichierLettres = "Lettres.txt";

        /// <summary>
        /// Cette méthode s'exécute avant CHAQUE test pour remettre les données à zéro
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            if (!File.Exists(FichierDico) || !File.Exists(FichierLettres))
            {
                Assert.Inconclusive("Fichiers .txt introuvables");
            }

            joueur = new Joueur("Testeur");
            dictionnaire = new Dictionnaire(FichierDico);
            plateau = new Plateau(8, 8, FichierLettres);
        }

        /// <summary>
        /// Test 1 : Vérifie que le joueur gagne bien des points
        /// </summary>
        [TestMethod]
        public void Test_Joueur_AjoutScore()
        {
            int scoreDepart = 0;

            joueur.Add_Score(75);
            joueur.Add_Score(5);

            Assert.AreEqual(80, joueur.Score, "Le score devrait être de 80 (75+5).");
        }

        /// <summary>
        /// Test 2 : Vérifie que l'ajout d'un mot fonctionne
        /// </summary>
        [TestMethod]
        public void Test_Joueur_AjoutMot()
        {
            joueur.Add_Mot("TEST");

            Assert.IsTrue(joueur.Contient("TEST"), "Le joueur devrait avoir ducoup le mot 'TEST' dans sa liste.");
            Assert.AreEqual(1, joueur.MotsTrouves.Count, "La liste devrait contenir 1 mot.");
        }

        /// <summary>
        /// Test 3 : Vérifie que le dictionnaire trouve un mot qui existe (Recherche Dichotomique)
        /// </summary>
        [TestMethod]
        public void Test_Dictionnaire_MotExiste()
        {
            
            bool resultat = dictionnaire.RechDichoRecursif("MAISON");

            Assert.IsTrue(resultat, "Le mot 'MAISON' devrait être trouvé dans le dictionnaire.");
        }

        /// <summary>
        /// Test 4 : Vérifie que le dictionnaire rejette un mot qui n'existe pas
        /// </summary>
        [TestMethod]
        public void Test_Dictionnaire_MotInconnu()
        {
            bool resultat = dictionnaire.RechDichoRecursif("AZERTYUIOP");

            Assert.IsFalse(resultat, "Ce mot inventé ne devrait pas exister.");
        }

        /// <summary>
        /// Test 5 : Vérifie qu'un plateau fraîchement généré n'est pas vide
        /// </summary>
        [TestMethod]
        public void Test_Plateau_NonVideAuDepart()
        {
            bool estVide = plateau.EstVide();

            Assert.IsFalse(estVide, "Un nouveau plateau ne doit pas être vide.");
        }

        /// <summary>
        /// Test 6 : Vérifie le calcul du score (Poids + Longueur)
        /// </summary>
        [TestMethod]
        public void Test_Plateau_CalculScore()
        {
            
            string mot = "AA";

            int score = plateau.CalculerScore(mot);

            Assert.IsTrue(score > 0, "Le score doit être positif.");
        }
    }
}