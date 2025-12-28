using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace MotsGlisses
{
    public class Jeu
    {
        private Dictionnaire dictionnaire;
        private Plateau plateauCourant;
        private List<Joueur> joueurs;
        private int tempsTotalPartie;
        private int tempsParTour;
        private string cheminLettres;
        private string cheminDictionnaire;

        public Jeu(string cheminDictionnaire, string cheminLettres, int tempsTotalPartie = 120, int tempsParTour = 30)
        {
            this.cheminDictionnaire = cheminDictionnaire;
            this.cheminLettres = cheminLettres;
            this.dictionnaire = new Dictionnaire(cheminDictionnaire);
            this.joueurs = new List<Joueur>();
            this.tempsTotalPartie = tempsTotalPartie;
            this.tempsParTour = tempsParTour;
        }

        public void AfficherEcranTitre()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            string titre = @"
 /$$      /$$             /$$                     /$$$$$$  /$$ /$$                                       
| $$$    /$$$            | $$                    /$$__  $$| $$|__/                                       
| $$$$  /$$$$  /$$$$$$  /$$$$$$   /$$$$$$$      | $$  \__/| $$ /$$  /$$$$$$$ /$$$$$$$  /$$$$$$   /$$$$$$$
| $$ $$/$$ $$ /$$__  $$|_  $$_/  /$$_____/      | $$ /$$$$| $$| $$ /$$_____//$$_____/ /$$__  $$ /$$_____/
| $$  $$$| $$| $$  \ $$  | $$   |  $$$$$$       | $$|_  $$| $$| $$|  $$$$$$|  $$$$$$ | $$$$$$$$|  $$$$$$ 
| $$\  $ | $$| $$  | $$  | $$ /$$\____  $$      | $$  \ $$| $$| $$ \____  $$\____  $$| $$_____/ \____  $$
| $$ \/  | $$|  $$$$$$/  |  $$$$//$$$$$$$/      |  $$$$$$/| $$| $$ /$$$$$$$//$$$$$$$/|  $$$$$$$ /$$$$$$$/
|__/     |__/ \______/    \___/ |_______/        \______/ |__/|__/|_______/|_______/  \_______/|_______/ 
                                                                                                         
                                                                                                         
                                                                                                         
";
            Console.WriteLine(titre);
            Console.ResetColor();
            Console.WriteLine("\n" + new string('-', 60));
            Console.WriteLine(" Bienvenue dans le jeu des Mots Glissés !");
            Console.WriteLine(new string('-', 60));
            Console.WriteLine("\nAppuyez sur une touche pour voir les règles...");
            Console.ReadKey(true);
        }

        public void AfficherRegles()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                          LES RÈGLES DU JEU                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("VOTRE MISSION : ");
            Console.ResetColor();
            Console.WriteLine("Exploser le score avant la fin du chrono !");
            Console.WriteLine("\tTrouvez des mots valides dans le dictionnaire français.");
            Console.WriteLine("\tPlus le mot est long, plus ça rapporte gros.");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("L'ASCENSION : ");
            Console.ResetColor();
            Console.WriteLine("C'est un jeu qui se joue vers le HAUT.");
            Console.WriteLine("\t1. Départ obligatoire sur la ligne du BAS (socle).");
            Console.WriteLine("\t2. Grimpez de case en case (Haut, Gauche, Droite, Diagonale).");
            Console.WriteLine("\t3. Interdiction de redescendre !");


            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("TETRIS-STYLE : ");
            Console.ResetColor();
            Console.WriteLine("Quand un mot est trouvé, ses lettres disparaissent.");
            Console.WriteLine("\tLes lettres du dessus tombent pour combler les trous.");
            Console.WriteLine("\tLe plateau change à chaque tour, soyez stratège !");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("TIC TAC : ");
            Console.ResetColor();
            Console.WriteLine("Chaque joueur a un temps limité pour jouer son tour.");
            Console.WriteLine("\tSi vous êtes trop lent, vous passez votre tour !");

            Console.WriteLine("\n" + new string('-', 66));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Appuyez sur une touche quand vous êtes prêt à en découdre !");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public void InitialiserJoueurs()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[  INITIALISATION DES JOUEURS  ]");
            Console.ResetColor();
            joueurs = new List<Joueur>();
            for (int i = 1; i <= 2; i++)
            {
                Console.Write($"> Identité du Joueur {i} : ");
                string nom = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(nom))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Erreur : Il faut un nom. Réessaie : ");
                    Console.ResetColor();
                    nom = Console.ReadLine();
                }
                joueurs.Add(new Joueur(nom));
            }
            Console.WriteLine($"\n>> {joueurs.Count} joueurs créés!");
        }

        /// <summary>
        /// Demande un entier à l'utilisateur et boucle tant que la saisie est incorrecte.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="valeurDefaut"></param>
        /// <returns></returns>
        private int DemanderEntier(string message, int min, int max, int valeurDefaut)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    return valeurDefaut;
                }

                if (int.TryParse(input, out int resultat))
                {
                    if (resultat >= min && resultat <= max)
                    {
                        return resultat;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"! Erreur : Le nombre doit être entre {min} et {max}.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("! Erreur : Ce n'est pas un nombre valide.");
                    Console.ResetColor();
                }
            }
        }

        public void ConfigurerTemps()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n[ CHRONOMÈTRE ]");
            Console.ResetColor();

            tempsTotalPartie = DemanderEntier($"> Durée de la partie en secondes (défaut {tempsTotalPartie}, min 30s) : ", 30, 3600, tempsTotalPartie);
            tempsParTour = DemanderEntier($"> Durée d'un tour en secondes (défaut {tempsParTour}, min 10s) : ", 10, 600, tempsParTour);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n>> Paramètres validés : {tempsTotalPartie}s pour la partie, {tempsParTour}s par tour");
            Console.ResetColor();
        }

        public void JouerAvecFichier(string cheminFichier)
        {
            try
            {
                plateauCourant = new Plateau(cheminFichier, cheminLettres);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n> Plateau chargé avec succès!");
                Console.ResetColor();
                JouerPartie();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erreur lors du chargement du plateau: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void JouerAleatoire()
        {
            int lignes = 8;
            int colonnes = 8;

            Console.WriteLine("\n[ GÉNÉRATION DU PLATEAU ]");
            Console.WriteLine($"> Création d'un plateau standard {lignes}x{colonnes}");

            plateauCourant = new Plateau(lignes, colonnes, cheminLettres);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n>> Plateau généré aléatoirement !");
            Console.ResetColor();

            Console.Write("\nVoulez-vous sauvegarder ce plateau ? (OUI/NON) : ");
            if (Console.ReadLine()?.ToUpper() == "OUI")
            {
                Console.Write("Nom du fichier (ex: MonPlateau.csv) : ");
                string nomFichier = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nomFichier))
                {
                    plateauCourant.ToFile(nomFichier);
                    Console.WriteLine($"Sauvegardé dans {nomFichier}");
                }
            }
            // Petite pause pour laisser le temps au joueur de lire le message de confirmation
            Thread.Sleep(1000);
            JouerPartie();
        }


        private void JouerPartie()
        {
            
            Console.Clear();
            if (joueurs.Count == 0) { Console.WriteLine("Aucun joueur n'a été créé !"); return; }

            // Pour éviter que le curseur clignote partout on le cache
            Console.CursorVisible = false;

            DateTime debutPartie = DateTime.Now;

            int indexJoueur = 0;
            bool partieEnCours = true;

            // Boucle des tours de jeu
            while (partieEnCours)
            {
                Joueur joueurActif = joueurs[indexJoueur];
                DateTime debutTour = DateTime.Now;
                Console.Clear();

                // Affichage des infos du joueur
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[ JOUEUR : {joueurActif.Nom.ToUpper()} ]   [ SCORE : {joueurActif.Score} ]");
                Console.ResetColor();
                Console.WriteLine();

                // Affichage du plateau
                Console.WriteLine(plateauCourant.ToString());
                Console.WriteLine(new string('-', 40));

                // On sauvegarde la position du curseur juste sous le plateau pour savoir où écrire
                int ligneDebutInput = Console.CursorTop;

                string motEnCours = "";
                string messageFeedback = "";
                ConsoleColor couleurFeedback = ConsoleColor.Gray;
                bool tourFini = false;
                /* * Au départ, on avait mis un simple Console.ReadLine() pour demander le mot.
                * Problème : Cette méthode "bloque" complètement le programme tant que le joueur ne valide pas.
                * Donc en gros, le chronomètre s'arrêtait et ne défilait plus à l'écran. Impossible de respecter la consigne de temps du coup.
                * * En recherchant sur internet, nous avons trouvé une solution : une des fonctions non bloquantes de la console, Console.KeyAvailable.
                * L'idée est de faire une boucle while qui tourne en permanence.
                * * Cela nous permet de faire deux choses en même temps :
                * 1. Recalculer et afficher le temps restant à chaque instant (pour que le chrono bouge).
                * 2. Vérifier si une touche est appuyée sans bloquer le reste. On construit alors le mot lettre par lettre manuellement.
                * * Enfin, on a ajouté une petite pause technique avec Thread.Sleep(25).
                * Sans cette pause, la boucle tournerait des millions de fois par seconde (à la vitesse max du processeur).
                * Ça ferait surchauffer l'ordinateur pour rien (utilisation CPU à 100%).
                * Avec 25ms de pause, on a un affichage fluide (40 images/seconde) et l'ordinateur reste calme.
                  */

                while (!tourFini)
                {
                    // Calcul des temps restants
                    TimeSpan dureeEcouleePartie = DateTime.Now - debutPartie;
                    TimeSpan dureeEcouleeTour = DateTime.Now - debutTour;

                    double tempsRestantPartie = tempsTotalPartie - dureeEcouleePartie.TotalSeconds;
                    double tempsRestantTour = tempsParTour - dureeEcouleeTour.TotalSeconds;

                    // Verif du temps
                    if (tempsRestantPartie <= 0)
                    {
                        messageFeedback = "FINI ! Le temps global est écoulé.";
                        couleurFeedback = ConsoleColor.Red;
                        partieEnCours = false;
                        tourFini = true;
                    }
                    else if (tempsRestantTour <= 0)
                    {
                        messageFeedback = "Trop lent ! Tour suivant.";
                        couleurFeedback = ConsoleColor.Red;
                        tourFini = true;
                    }

                    /*
                    Plutôt que d'effacer tout l'écran avec Console.Clear() à chaque boucle ce qui ferait scintiller l'écran,
                    on utilise SetCursorPosition pour réécrire uniquement les zones qui changent (Chrono, Mot en cours).
                    Le reste du plateau reste fixe, ce qui offre un rendu fluide et stable.
                    */

                    // Le Chrono Toujours à la ligne 1, colonne 0
                    Console.SetCursorPosition(0, 1);
                    Console.Write($"CHRONO TOUR : {Math.Max(0, (int)tempsRestantTour)}s  |  GLOBAL : {(int)tempsRestantPartie}s     ");

                    // La Zone de saisie Toujours sous le plateau
                    Console.SetCursorPosition(0, ligneDebutInput);
                    Console.Write("TON MOT > " + motEnCours + "        ");

                    // Mise à jour du Feedback (Une ligne en dessous)
                    Console.SetCursorPosition(0, ligneDebutInput + 2);
                    if (!string.IsNullOrEmpty(messageFeedback))
                    {
                        Console.ForegroundColor = couleurFeedback;
                        Console.Write(messageFeedback + new string(' ', 20));
                        Console.ResetColor();

                        // Petite pause pour laisser le temps au joueur de lire le message
                        if (tourFini) Thread.Sleep(1500);
                    }

                    if (tourFini) break;

                    
                    // Remplacement du readline
                    // Console.KeyAvailable est une propriété qui répond "Vrai" seulement si une touche est pressée.
                    // Si le joueur ne fait rien on passe à la suite et le chrono continue de tourner
                    if (Console.KeyAvailable)
                    {
                        // On capture la touche avec ReadKey(true)
                        // L'argument 'true' est important : il empêche la console d'écrire la lettre automatiquement
                        // Comme ça on garde le contrôle total pour l'afficher nous-mêmes proprement

                        ConsoleKeyInfo touche = Console.ReadKey(true);

                        // Ensuite, on regarde quelle touche c'est (Entrée ? Effacer ? Une lettre ?)
                        if (touche.Key == ConsoleKey.Enter)
                        {
                            if (string.IsNullOrWhiteSpace(motEnCours)) continue;

                                if (motEnCours.Length < 2)
                                {
                                    messageFeedback = "Trop court ! (2 lettres min)";
                                    couleurFeedback = ConsoleColor.Red;
                                }
                                else if (joueurActif.Contient(motEnCours))
                                {
                                messageFeedback = "Vous avez déjà trouvé ce mot !";
                                couleurFeedback = ConsoleColor.DarkYellow;
                                }
                                else if (!dictionnaire.RechDichoRecursif(motEnCours))
                                {
                                    messageFeedback = "Ce mot n'est pas dans le dictionnaire.";
                                    couleurFeedback = ConsoleColor.Red;
                                }
                                else
                                {
                                    var positions = plateauCourant.Recherche_Mot(motEnCours);
                                    if (positions == null)
                                    {
                                        messageFeedback = "Impossible à faire sur le plateau.";
                                        couleurFeedback = ConsoleColor.Red;
                                    }
                                    else
                                    {
                                        int score = plateauCourant.CalculerScore(motEnCours);
                                        joueurActif.Add_Mot(motEnCours);
                                        joueurActif.Add_Score(score);
                                        plateauCourant.Maj_Plateau(positions);

                                        if (plateauCourant.EstVide())
                                        {
                                            messageFeedback = $"Bien joué ! +{score} pts - Plateau vide, fin de partie !";
                                            couleurFeedback = ConsoleColor.Magenta;
                                            partieEnCours = false;
                                            tourFini = true;
                                        }
                                        else
                                        {
                                            messageFeedback = $"Bien joué ! +{score} pts";
                                            couleurFeedback = ConsoleColor.Green;
                                            tourFini = true;
                                        }

                                        Console.SetCursorPosition(0, ligneDebutInput + 2);
                                        Console.ForegroundColor = couleurFeedback;
                                        Console.Write(messageFeedback + new string(' ', 20));
                                        Console.ResetColor();
                                    // Petite pause pour laisser le temps au joueur de lire le message de confirmation
                                    Thread.Sleep(1500);
                                    }
                                }
                            

                            if (!tourFini)
                            {
                                motEnCours = "";
                                
                                Console.SetCursorPosition(0, ligneDebutInput + 2);
                                Console.ForegroundColor = couleurFeedback;
                                Console.Write(messageFeedback + new string(' ', 20));
                                Console.ResetColor();
                            }
                        }
                        else if (touche.Key == ConsoleKey.Backspace)
                        {
                            if (motEnCours.Length > 0)
                                motEnCours = motEnCours.Substring(0, motEnCours.Length - 1);
                        }
                        else if (char.IsLetter(touche.KeyChar))
                        {
                            motEnCours += char.ToUpper(touche.KeyChar);
                        }
                    }

                    /*
                    Une pause de 25ms est important ici car sinon sans elle la boucle while tournerait
                    des millions de fois par seconde surchargeant le processeur
                    25ms donne une réactivité de 40 images/seconde ce qui est suffisant pour l'œil humain.
                    */
                    Thread.Sleep(25);
                }

                if (partieEnCours)
                {
                    indexJoueur = (indexJoueur + 1) % joueurs.Count;
                }
            }

            Console.CursorVisible = true;
            AfficherResultats();
        }

        private void AfficherResultats()
        {
            Console.Clear();
            Console.WriteLine("[  TABLEAU DES SCORES  ]");

            joueurs.Sort((j1, j2) => j2.Score.CompareTo(j1.Score));

            for (int i = 0; i < joueurs.Count; i++)
            {
                Console.WriteLine($"\n{i + 1}. {joueurs[i].toString()}");
            }

            if (joueurs.Count > 0)
            {
                int meilleurScore = joueurs[0].Score;
                List<string> nomsGagnants = new List<string>();

                foreach (var j in joueurs)
                {
                    if (j.Score == meilleurScore) nomsGagnants.Add(j.Nom);
                    else break;
                }

                Console.WriteLine("\n" + new string('-', 50));
                Console.ForegroundColor = ConsoleColor.Yellow;

                if (nomsGagnants.Count == 1)
                    Console.WriteLine($"CHAMPION : {nomsGagnants[0]} avec {meilleurScore} points !");
                else
                    Console.WriteLine($"ÉGALITÉ : {string.Join(" et ", nomsGagnants)} avec {meilleurScore} points !");

                Console.ResetColor();
            }
            
            Console.WriteLine("[ Appuie sur une touche pour fermer ]");
            Console.ReadKey();
        }

        public void MenuPrincipal()
        {
            AfficherEcranTitre();
            AfficherRegles();
            InitialiserJoueurs();
            ConfigurerTemps();

            bool continuer = true;
            while (continuer)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n[ MENU PRINCIPAL ]");
                Console.ResetColor();
                Console.WriteLine(" 1. Charger un plateau existant (Fichier)");
                Console.WriteLine(" 2. Générer une partie aléatoire");
                Console.WriteLine(" 3. Sortie");
                Console.Write("\n> Ton choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        Console.Write("> Chemin du fichier (CSV) : ");
                        string chemin = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(chemin)) JouerAvecFichier(chemin);
                        break;

                    case "2":
                        JouerAleatoire();
                        break;

                    case "3":
                        Console.WriteLine("\nMerci d'avoir joué ! À bientôt.");
                        continuer = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("! Choix invalide.");
                        Console.ResetColor();
                        break;
                }

                if (continuer && (choix == "1" || choix == "2"))
                {
                    Console.Write("\nRejouer ? (OUI/NON): ");
                    if (Console.ReadLine()?.ToUpper() != "OUI")
                    {
                        continuer = false;
                        Console.WriteLine("À bientôt !");
                    }
                    else
                    {
                        Console.Write("Reset scores ? (OUI/NON): ");
                        if (Console.ReadLine()?.ToUpper() == "OUI") InitialiserJoueurs();
                    }
                }
            }
        }
    }
}