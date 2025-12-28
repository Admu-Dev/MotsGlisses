using System;
using System.IO;

namespace MotsGlisses
{
    /// <summary>
    /// Programme principal du jeu MOTS GLISSES
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string cheminDictionnaire = "Mots_Français.txt";
                string cheminLettres = "Lettres.txt";

                // Vérifier que les fichiers existent
                if (!File.Exists(cheminDictionnaire))
                {
                    Console.WriteLine($"ERREUR : Le fichier {cheminDictionnaire} est introuvable!");
                    Console.WriteLine("Il faut placer le fichier Mots_Français.txt dans le même dossier que le programme pour qu'il soit détecté");
                    Console.ReadKey();
                    return;
                }


                if (!File.Exists(cheminLettres))
                {
                    Console.WriteLine($"ERREUR : Le fichier {cheminLettres} est introuvable!");
                    Console.WriteLine("Il faut placer le fichier Lettres.txt dans le même dossier que le programme pour qu'il soit détecté");
                    Console.ReadKey();
                    return;
                }

                Jeu jeu = new Jeu(cheminDictionnaire, cheminLettres);
                jeu.MenuPrincipal();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n Attention Erreur : {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}
