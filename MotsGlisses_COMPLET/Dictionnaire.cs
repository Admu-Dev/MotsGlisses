using System;
using System.Collections.Generic;
using System.IO;

namespace MotsGlisses
{
    /// <summary>
    /// Classe Dictionnaire
    /// </summary>
    public class Dictionnaire
    {
        string langue;
        List<string>[] motsParLettre;

        /// <summary>
        /// Propriété pour la Langue
        /// </summary>
        public string Langue
        {
            get { return langue; }
        }

        /// <summary>
        /// Constructeur 
        /// </summary>
        /// <param name="nomFichier"></param>
        public Dictionnaire(string nomFichier)
        {
            this.langue = "Français";
            this.motsParLettre = new List<string>[26];
            for (int i = 0; i < 26; i++)
            {
                motsParLettre[i] = new List<string>();
            }
            ChargerDictionnaire(nomFichier);
        }

        /// <summary>
        /// Charge le dictionnaire avec StreamReader
        /// </summary>
        /// <param name="nomFichier"></param>
        private void ChargerDictionnaire(string nomFichier)
        {
            StreamReader sr = new StreamReader(nomFichier);

            string ligne;
            // On regarde ligne par ligne jusqu'à la fin du fichier
            while ((ligne = sr.ReadLine()) != null)
            {
                string[] mots = ligne.Split(' ');

                foreach (string m in mots)
                {
                    string mot = m.Trim().ToUpper();

                    if (mot.Length > 1 && char.IsLetter(mot[0]))
                    {
                        // ici on utilise le code ASCII car en chaque lettre correspond à un nombre precis
                        // En soustrayant A on trouve la position de la lettre dans l'alphabet A=0 B=1 etc 
                        int index = mot[0] - 'A';
                        if (index >= 0 && index < 26)
                        {
                            motsParLettre[index].Add(mot);
                        }
                    }
                }
            }

            sr.Close();

            quick_sort();
        }

        /// <summary>
        /// Cette methode lance le quick_sort pour chaque lettre
        /// </summary>
        public void quick_sort()
        {
            for (int i = 0; i < 26; i++)
            {
                motsParLettre[i] = quick_sort_recursif(motsParLettre[i]);
            }
        }

        /// <summary>
        /// Methode quick_sort recursif
        /// </summary>
        /// <param name="liste"></param>
        /// <returns></returns>
        private List<string> quick_sort_recursif(List<string> liste)
        {
            if (liste.Count <= 1) return liste;

            string pivot = liste[0];

            List<string> petits = new List<string>();
            List<string> grands = new List<string>();


            for (int i = 1; i < liste.Count; i++)
            {
                if (string.Compare(liste[i], pivot) < 0)
                {
                    petits.Add(liste[i]);
                }
                else
                {
                    grands.Add(liste[i]);
                }
            }

            List<string> petitsTries = quick_sort_recursif(petits);
            List<string> grandsTries = quick_sort_recursif(grands);

            List<string> resultat = new List<string>();

            foreach (string s in petitsTries)
            {
                resultat.Add(s);
            }

            resultat.Add(pivot);

            foreach (string s in grandsTries)
            {
                resultat.Add(s);
            }
            return resultat;
        }

        /// <summary>
        /// Méthode RechDichoRecursif(string mot) qui teste si le mot appartient bien au dictionnaire.
        /// </summary>
        /// <param name="mot"></param>
        /// <returns></returns>
        public bool RechDichoRecursif(string mot)
        {
            if (mot == null || mot.Length < 2) return false;

            mot = mot.ToUpper();
            int index = mot[0] - 'A';

            if (index < 0 || index >= 26) return false;

            // ici on récupère la liste spécifique à la lettre 
            List<string> listeConcernee = motsParLettre[index];

            // On lance la récursivité sur cette liste du début 0 à la fin Count-1
            return RechDicho(listeConcernee, mot, 0, motsParLettre[index].Count - 1);
        }

        /// <summary>
        /// Recursivité de la recherche dichotomique
        /// </summary>
        /// <param name="liste"></param>
        /// <param name="mot"></param>
        /// <param name="debut"></param>
        /// <param name="fin"></param>
        /// <returns></returns>
        private bool RechDicho(List<string> liste, string mot, int debut, int fin)
        {
            if (debut > fin) return false;

            int milieu = (debut + fin) / 2;

            // On compare le mot du milieu avec celui qu'on cherche en comparant les lettres en sachant que A cest la premiere lettre et Z la derniere
            // Compare renvoie : 0 si c'est egal, >0 si ducoup le mot du milieu est après, <0 le mot du milieu est avant
            int comparaison = string.Compare(liste[milieu], mot);

            if (comparaison == 0)
            {
                return true;
            }
            else if (comparaison > 0)
            {
                return RechDicho(liste, mot, debut, milieu - 1);
            }
            else
            {
                return RechDicho(liste, mot, milieu + 1, fin);
            }
        }


        /// <summary>
        /// Méthode toString() qui retourne une chaîne de caractères qui décrit le dictionnaire à savoir ici le nombre de mots par lettre et la langue
        /// </summary>
        /// <returns></returns>
        public string toString()
        {
            string description = "Ce dictionnaire est en langue : " + this.langue + ".\n";
            description += "Le détail du nombre de mots par lettre :\n";

            for (int i = 0; i < 26; i++)
            {
                int nombreDeMots = motsParLettre[i].Count;

                if (nombreDeMots > 0)
                {
                    char lettreActuelle = (char)('A' + i);

                    description += " - La lettre " + lettreActuelle + " contient " + nombreDeMots + " mots.\n";
                }
            }
            return description;
        }
    }
}