using System;

namespace MotsGlisses
{
    /// <summary>
    /// Classe représentant la position ligne colonne sur le plateau
    /// </summary>
    public class Position
    {
        private int ligne;
        private int colonne;

        public int Ligne
        {
            get { return ligne; }
            set
            {
                if (value < 0)
                {
                    ligne = 0;
                }
                else
                {
                    ligne = value;
                }
            }
        }

        public int Colonne
        {
            get { return colonne; }
            set
            {
                if (value < 0)
                {
                    colonne = 0;
                }
                else
                {
                    colonne = value;
                }
            }
        }

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Position()
        {
            this.Ligne = 0;
            this.Colonne = 0;
        }

        /// <summary>
        /// Constructeur paramétré
        /// </summary>
        /// <param name="ligne"></param>
        /// <param name="colonne"></param>
        public Position(int ligne, int colonne)
        {
            if (ligne < 0)
            {
                this.Ligne = 0;
            }
            else
            {
                this.Ligne = ligne;
            }

            if (colonne < 0)
            {
                this.Colonne = 0;
            }
            else
            {
                this.Colonne = colonne;
            }
        }
    }
}