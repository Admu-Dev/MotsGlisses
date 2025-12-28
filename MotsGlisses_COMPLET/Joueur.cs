using System;
using System.Collections.Generic;

namespace MotsGlisses
{
    /// <summary>
    /// Classe qui représente un joueur
    /// </summary>
    public class Joueur
    {

        string nom;
        int score;
        List<string> motsTrouves;

        /// <summary>
        /// Propriété Nom du joueur
        /// </summary>
        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        /// <summary>
        /// Propriété Score du joueur
        /// </summary>
        public int Score
        {
            get { return score; }
            set { score = value; }
        }

        /// <summary>
        /// Propriété de la List des mots trouvés
        /// </summary>
        public List<string> MotsTrouves
        {
            get { return motsTrouves; }
        }

        /// <summary>
        /// Constructeur de la classe Joueur avec 1 paramètre
        /// </summary>
        public Joueur(string nom)
        {
            if (string.IsNullOrEmpty(nom))
            {
                throw new ArgumentException("Le nom du joueur ne peut pas être vide. Merci de bien vouloir renseigner un nom");
            }
            this.nom = nom;
            this.score = 0;
            this.motsTrouves = new List<string>();
        }

        /// <summary>
        /// Fonction ajoute le mot dans la liste des mots déjà trouvés par le joueur au cours de la partie
        /// </summary>
        public void Add_Mot(string mot)
        {
            if (!string.IsNullOrEmpty(mot))
            {
                motsTrouves.Add(mot.ToUpper());
            }
        }

        /// <summary>
        /// Fonction qui ajoute une valeur au score
        /// </summary>
        public void Add_Score(int val)
        {
            score =  score + val;
        }

        /// <summary>
        /// Fonction qui teste si le mot est déjà dans la liste des mots déja trouvés par le joueur au cours de la partie
        /// </summary>
        public bool Contient(string mot)
        {
            return motsTrouves.Contains(mot.ToUpper());
        }

        /// <summary>
        /// Cela retourne une chaîne de caractères qui décrit un joueur.
        /// </summary>
        /// <returns></returns>
        public string toString()
        {
            string result = $"Joueur: {nom}\nScore: {score}\nMots trouvés ({motsTrouves.Count}): ";
            if (motsTrouves.Count == 0)
            {
                result += "Aucun";
            }
            else
            {
                for (int i = 0; i < motsTrouves.Count; i++)
                {
                    result += motsTrouves[i]; 

                    if (i < motsTrouves.Count - 1)
                    {
                        result = result +  ", ";
                    }
                }
            }
            return result;
        }
    }
}
