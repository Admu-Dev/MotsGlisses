# 🎮 Mots Glissés (Sliding Words)

![C#](https://img.shields.io/badge/Language-C%23_10.0-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux%20%7C%20macOS-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)
![Tests](https://img.shields.io/badge/Tests-Passing-success?style=for-the-badge)

> **Un jeu de lettres stratégique en console, fusionnant la recherche de mots type "Boggle" avec la mécanique de gravité de "Candy Crush".**

---

## 📑 Table des Matières
1. [Aperçu & Démo](#-aperçu--démo)
2. [Fonctionnalités Clés](#-fonctionnalités-clés)
3. [Architecture & Structure](#-architecture--structure)
4. [Algorithmes Implémentés](#-algorithmes-implémentés)
5. [Installation & Lancement](#-installation-et-lancement)
6. [Règles du Jeu](#-règles-du-jeu)
7. [Tests Unitaires](#-tests-unitaires)
8. [Auteur](#-auteur)

---

## 🔎 Aperçu & Démo

**Mots Glissés** est un jeu en tour par tour où deux joueurs s'affrontent sur une grille dynamique. Contrairement aux jeux de lettres classiques, le plateau est vivant : lorsqu'un mot est validé, les lettres disparaissent et celles du dessus chutent pour combler les vides, renouvelant constamment les possibilités stratégiques.

---

## ✨ Fonctionnalités Clés

* 🎲 **Génération Procédurale** : Création de plateaux aléatoires respectant les fréquences réelles des lettres dans la langue française.
* 🍏 **Gravité Dynamique** : Gestion de la chute des lettres colonne par colonne après validation.
* ⚡ **Performance** : Dictionnaire de +300 000 mots chargé et trié via un algorithme de Tri Rapide (Quick Sort).
* 💾 **Persistance** : Sauvegarde et chargement de parties via fichiers CSV.
* ⏱️ **Gestion du Temps** : Calcul du temps de jeu et des tours en temps réel via `DateTime`.
* 🏆 **Scoring Avancé** : Formule favorisant les mots longs : `Score = (Σ Poids Lettres) × Longueur`.

---

## 🏗 Architecture & Structure

Le projet suit une architecture **Orientée Objet** stricte, respectant le principe de responsabilité unique (SRP).

### Arborescence du projet

```bash
├── MotsGlisses_COMPLET/       # 🎮 Cœur du jeu
│   ├── Jeu.cs                 # Orchestrateur (Boucle de jeu & Temps)
│   ├── Plateau.cs             # Logique de grille & Gravité
│   ├── Dictionnaire.cs        # Tri & Recherche de mots
│   ├── Joueur.cs              # Gestion état joueur
│   ├── Position.cs            # Utilitaire de coordonnées
│   ├── Mots_Français.txt      # Base de données (+300k mots)
│   └── Lettres.txt            # Config poids/fréquence
├── TestProject1/              # 🧪 Tests Unitaires
│   └── Test1.cs               # Tests MSTest
└── MotsGlisses.sln            # Solution Visual Studio
```

---

## 🧠 Algorithmes Implémentés

Ce projet est une démonstration technique implémentant manuellement des algorithmes fondamentaux :

### 1. Tri Rapide (Quick Sort)

* **Utilisation** : Tri alphabétique des listes de mots dans le dictionnaire au démarrage.
* **Logique** : Algorithme récursif utilisant un pivot pour diviser la liste en deux sous-listes (petits et grands) et les trier efficacement (**O(n log n)** en moyenne).

### 2. Recherche Dichotomique (Binary Search)

* **Utilisation** : Vérification de l'existence d'un mot.
* **Performance** : Recherche quasi-instantanée (**O(log n)**) même sur 300 000 entrées, grâce au tri préalable.

### 3. Backtracking (DFS)

* **Utilisation** : Vérification de la présence d'un mot sur la grille.
* **Logique** : Exploration récursive dans 5 directions (Haut, Gauche, Droite, Diagonales) avec retour en arrière si le chemin est bloqué.

---

## 🚀 Installation et Lancement

### Prérequis

* .NET SDK 6.0 ou supérieur.

### Option A : Via Visual Studio (Recommandé)

1. Ouvrez le fichier `MotsGlisses.sln`.
2. Assurez-vous que les fichiers `Mots_Français.txt` et `Lettres.txt` sont bien configurés en *"Copier si plus récent"* dans les propriétés.
3. Appuyez sur `F5`.

### Option B : Via Terminal (CLI)

1. **Cloner le dépôt :**

```bash
git clone https://github.com/Admu-Dev/MotsGlisses.git
cd MotsGlisses

```

2. **Lancer le jeu :**

```bash
dotnet run --project MotsGlisses_COMPLET

```

---

## 🎮 Règles du Jeu

1. **Départ** : Le mot doit obligatoirement commencer par une lettre située sur la **ligne du bas** (la base du plateau).
2. **Chemin** : Le mot peut serpenter vers le haut, la gauche, la droite ou en diagonale vers le haut.
3. **Validation** : Le mot doit exister dans le dictionnaire français et faire au moins 2 lettres.
4. **Stratégie** :

* Visez les mots longs : Un mot de 6 lettres rapporte environ 11x plus qu'un mot de 2 lettres !
* Anticipez la chute des lettres pour le tour suivant.

---

## 🧪 Tests Unitaires

La fiabilité du noyau logique est assurée par une suite de tests MSTest couvrant :

* ✅ Calcul des scores.
* ✅ Recherche dichotomique (cas passants et échecs).
* ✅ Gestion de l'inventaire du joueur.
* ✅ Détection de plateau vide.

**Exécuter les tests :**

```bash
dotnet test

```

---

## 👤 Auteur

**Admu**

* *Étudiant en Ecole d'ingénieur*
* [GitHub](https://github.com/Admu-Dev)

---

*Projet réalisé dans le cadre du module d'Algorithmique Avancée & POO à École supérieure d'ingénieurs Léonard-de-Vinci (ESILV).*
