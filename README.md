# 2048 Game

<!-- 
  Ce fichier README décrit le projet 2048 Game
  Un jeu WPF (Windows Presentation Foundation) implémentant le célèbre jeu 2048
-->

## Description
<!-- Explication générale du projet -->
Une implémentation du jeu 2048 en C# utilisant WPF (Windows Presentation Foundation).
Le but est de combiner des tuiles pour atteindre le nombre 2048.

## Prérequis
<!-- Configuration système et dépendances nécessaires -->
- .NET Framework
- Windows pour exécuter l'application WPF

## Installation
<!-- Instructions pour installer et exécuter le jeu -->
1. Télécharger ou cloner le repository
2. Ouvrir `Game2048.sln` avec Visual Studio
3. Compiler la solution
4. Exécuter l'application

## Fonctionnalités
<!-- Caractéristiques principales du jeu -->
- Interface graphique WPF
- Mécanique de jeu classique du 2048
- Félicitations à 2048, puis objectifs doublés pour continuer la partie
- Gestion des scores et des mouvements
- Saisie du nom du joueur et sauvegarde des 10 meilleurs scores dans `2028-HighScores.txt` à la fermeture
- Chargement du meilleur score enregistré et affichage de son détenteur au lancement
- Sauvegarde et restauration de la taille, de la position et de l'état maximisé de la fenêtre

## Fichiers Principaux
<!-- Description des fichiers clés du projet -->
- `MainWindow.xaml` - Interface utilisateur principale
- `MainWindow.xaml.cs` - Logique de la fenêtre principale
- `App.xaml` - Configuration de l'application
- `Game2048.csproj` - Fichier de projet C#

## Licence
<!-- Information sur la licence du projet -->
Voir le fichier [LICENSE.txt](LICENSE.txt) pour plus de détails

---

# 2048 Game (English)

## Description

An implementation of the 2048 game in C# using WPF (Windows Presentation Foundation).
The goal is to combine tiles to reach 2048.

## Requirements

- .NET Framework
- Windows to run the WPF application

## Installation

1. Download or clone the repository
2. Open `Game2048.sln` in Visual Studio
3. Build the solution
4. Run the application

## Features

- WPF graphical interface
- Classic 2048 game mechanics
- Congratulations at 2048, followed by doubled goals to continue playing
- Score and move management
- Player name entry and top 10 score saving to `2028-HighScores.txt` when the application closes
- The highest saved score and its player's name are displayed when the application starts
- Window size, position, and maximized state are saved and restored between launches

## Main Files

- `MainWindow.xaml` - Main user interface
- `MainWindow.xaml.cs` - Main window logic
- `App.xaml` - Application configuration
- `Game2048.csproj` - C# project file

The high scores file is created next to the application executable.

## License

See [LICENSE.txt](LICENSE.txt) for more details.
