using System;
using System.Collections.Generic;
using System.IO;

namespace MotsGlisses
{
    /// <summary>
    /// Classe représentant le plateau de jeu
    /// </summary>
    public class Plateau
    {
        char[,] grille;
        int lignes;
        int colonnes;
        Dictionary<char, int> poidsLettres;

        static Random random = new Random();

        public int Lignes
        {
            get { return lignes; }
        }
        public int Colonnes
        {
            get { return colonnes; }
        }
        public char[,] Grille
        {
            get { return grille; }
        }

        public Plateau(int lignes, int colonnes, string fichierLettres)
        {
            this.lignes = lignes;
            this.colonnes = colonnes;
            this.grille = new char[lignes, colonnes];
            this.poidsLettres = new Dictionary<char, int>();
            GenererPlateauAleatoire(fichierLettres);
        }

        public Plateau(string nomFichierPlateau, string fichierLettres)
        {
            this.poidsLettres = new Dictionary<char, int>();
            ChargerPoidsLettres(fichierLettres);
            ToRead(nomFichierPlateau);
        }

        /// <summary>
        /// Methode qui génère un plateau aléatoire en respectant les quantités de lettres définies dans le fichier
        /// </summary>
        /// <param name="fichierLettres"></param>
        private void GenererPlateauAleatoire(string fichierLettres)
        {
            List<char> sacDeLettres = new List<char>();


            StreamReader sr = new StreamReader(fichierLettres);
                
            string ligne;
            while ((ligne = sr.ReadLine()) != null)
            {
                string[] parts = ligne.Split(',');
                if (parts.Length >= 3)
                {
                    char lettre = parts[0][0];
                    int quantite = int.Parse(parts[1]);
                    int poids = int.Parse(parts[2]);

                    if (!poidsLettres.ContainsKey(lettre))
                        poidsLettres.Add(lettre, poids);

                    for (int k = 0; k < quantite; k++)
                        sacDeLettres.Add(lettre);
                }
            }
            sr.Close();

            for (int i = 0; i < lignes; i++)
            {
                for (int j = 0; j < colonnes; j++)
                {
                    if (sacDeLettres.Count > 0)
                    {
                        int index = random.Next(sacDeLettres.Count);
                        grille[i, j] = sacDeLettres[index];
                        sacDeLettres.RemoveAt(index);
                    }
                    else
                    {
                        grille[i, j] = 'A';
                    }
                }
            }
        }

        /// <summary>
        /// Methode qui charge les poids des lettres à partir d'un fichier
        /// </summary>
        /// <param name="fichierLettres"></param>
        private void ChargerPoidsLettres(string fichierLettres)
        {

            StreamReader sr = new StreamReader(fichierLettres);
                
            string ligne;
            while ((ligne = sr.ReadLine()) != null)
            {
                string[] parts = ligne.Split(',');
                if (parts.Length >= 3)
                {
                    char lettre = parts[0][0];
                    int poids = int.Parse(parts[2]);
                    if (!poidsLettres.ContainsKey(lettre))
                        poidsLettres.Add(lettre, poids);
                }
            }

            sr.Close();


        }


        /// <summary>
        /// Methode qui qui sauvegarde l’instance du plateau dans un fichier en respectant la structure précisée ci-dessus
        /// </summary>
        /// <param name="nomFichier"></param>
        public void ToFile(string nomFichier)
        {
            StreamWriter redacteur = new StreamWriter(nomFichier);

            for (int lig = 0; lig < lignes; lig++)
            {
                for (int col = 0; col < colonnes; col++)
                {
                    redacteur.Write(grille[lig, col]);

                    if (col < colonnes - 1) redacteur.Write(",");
                }
                redacteur.WriteLine();
            }

            Console.WriteLine($"Le plateau a été sauvegardé dans le fichier : {nomFichier}");
            redacteur.Close();
        }

        /// <summary>
        /// Methode qui instancie un plateau à partir d’un fichier
        /// </summary>
        /// <param name="nomFichier"></param>
        public void ToRead(string nomFichier)
        {
   
            List<string> lignesLues = new List<string>();
            StreamReader sr = new StreamReader(nomFichier);
                
            string ligne;
            while ((ligne = sr.ReadLine()) != null)
            {
                if (!string.IsNullOrWhiteSpace(ligne)) lignesLues.Add(ligne);
            }
            sr.Close();

            this.lignes = lignesLues.Count;

            if (this.lignes > 0)
            {
                this.colonnes = lignesLues[0].Split(',').Length;
                this.grille = new char[lignes, colonnes];

                for (int i = 0; i < lignes; i++)
                {
                    string[] cases = lignesLues[i].Split(',');
                    for (int j = 0; j < colonnes; j++)
                    {
                        if (j < cases.Length)
                        {
                            string s = cases[j].Trim();
                            grille[i, j] = string.IsNullOrEmpty(s) ? ' ' : s[0];
                        }
                        else
                        {
                            grille[i, j] = ' ';
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool EstVide()
        {
            for (int i = 0; i < lignes; i++)
            {
                for (int j = 0; j < colonnes; j++)
                {
                    if (grille[i, j] != ' ') return false;
                }
            }
            return true;
        }


        /// <summary>
        /// Methode qui teste si le mot passé en paramètre est un mot éligible sur le plateau.
        /// </summary>
        public List<Position> Recherche_Mot(string mot)
        {
            if (string.IsNullOrEmpty(mot)) return null;
            mot = mot.ToUpper();

            for (int j = 0; j < colonnes; j++)
            {
                if (grille[lignes - 1, j] == mot[0])
                {
                    bool[,] visite = new bool[lignes, colonnes];
                    List<Position> chemin = new List<Position>();

                    if (TrouverCheminRecursif(mot, 0, lignes - 1, j, visite, chemin))
                    {
                        return chemin;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Methode récursive pour trouver le chemin du mot
        /// </summary>
        /// <param name="mot"></param>
        /// <param name="indexLettre"></param>
        /// <param name="lig"></param>
        /// <param name="col"></param>
        /// <param name="visite"></param>
        /// <param name="chemin"></param>
        /// <returns></returns>
        private bool TrouverCheminRecursif(string mot, int indexLettre, int lig, int col, bool[,] visite, List<Position> chemin)
        {
            if (lig < 0 || lig >= lignes || col < 0 || col >= colonnes)
                return false;

            if (visite[lig, col] == true || grille[lig, col] != mot[indexLettre])
                return false;

            visite[lig, col] = true;
            chemin.Add(new Position(lig, col));

            if (indexLettre == mot.Length - 1)
                return true;

            // Test vers le haut
            if (TrouverCheminRecursif(mot, indexLettre + 1, lig - 1, col, visite, chemin))
                return true;

            // Test vers la gauche
            if (TrouverCheminRecursif(mot, indexLettre + 1, lig, col - 1, visite, chemin))
                return true;

            // Test vers la droite
            if (TrouverCheminRecursif(mot, indexLettre + 1, lig, col + 1, visite, chemin))
                return true;

            // Test diagonale haut gauche
            if (TrouverCheminRecursif(mot, indexLettre + 1, lig - 1, col - 1, visite, chemin))
                return true;

            // Test diagonale haut droite
            if (TrouverCheminRecursif(mot, indexLettre + 1, lig - 1, col + 1, visite, chemin))
                return true;


            visite[lig, col] = false;
            chemin.RemoveAt(chemin.Count - 1);

            return false;
        }

        /// <summary>
        /// Methode qui qui permet de mettre à jour la matrice en fonction du mot au préalable trouvé
        /// </summary>
        /// <param name="positionsMotTrouve"></param>
        public void Maj_Plateau(List<Position> positionsMotTrouve)
        {
            if (positionsMotTrouve == null) return;

            foreach (var pos in positionsMotTrouve)
            {
                grille[pos.Ligne, pos.Colonne] = ' ';
            }

            for (int col = 0; col < colonnes; col++)
            {
                // On utilise une Pile pour stocker temporairement les lettres qui restent
                Stack<char> pile = new Stack<char>();

                for (int lig = 0; lig < lignes; lig++)
                {
                    if (grille[lig, col] != ' ')
                    {
                        pile.Push(grille[lig, col]);
                    }
                }

                // Maintenant on vide la pile pour remettre les lettres en bas de la colonne
                for (int lig = lignes - 1; lig >= 0; lig--)
                {
                    if (pile.Count > 0)
                    {
                        grille[lig, col] = pile.Pop();
                    }
                    else
                    {
                        grille[lig, col] = ' ';
                    }
                }
            }
        }

        /// <summary>
        /// Methode pour le calcul du score du mot trouvé
        /// </summary>
        /// <param name="mot"></param>
        /// <returns></returns>

        // pour le calcul du score nous avons décidé de multiplier la somme des poids des lettres par la longueur du mot
        public int CalculerScore(string mot)
        {
            int score = 0;
            foreach (char c in mot)
            {
                score = score + poidsLettres[c];
            }
            return score * mot.Length;
        }

        /// <summary>
        /// Methode toString() qui retourne une chaîne de caractères qui décrit le plateau.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            string resultat = "\n     ";

            // Boucle pour le num des lignes
            for (int col = 0; col < colonnes; col++)
            {
                resultat += col + " ";
            }
            resultat += "\n";

            // boucle pour la barre du haut
            resultat += "    +";
            for (int k = 0; k < colonnes * 2 - 1; k++)
            {
                resultat += "-";
            }
            resultat += "+\n";

            // boucle pour la grille
            for (int lig = 0; lig < lignes; lig++)
            {
                resultat += "  " + lig + " |";
                for (int col = 0; col < colonnes; col++)
                {
                    resultat += grille[lig, col];
                    if (col < colonnes - 1) resultat += " "; 
                }
                resultat += "|\n";
            }

            // boucle pour la barre du bas
            resultat += "    +";
            for (int k = 0; k < colonnes * 2 - 1; k++)
            {
                resultat += "-";
            }
            resultat += "+\n";

            return resultat;
        }
    }
}