# Gestion de clubs de golf

Application de bureau Windows Forms pour gérer un réseau de six terrains de golf : abonnements annuels, parties jouées, dépenses et employés.

## Description

Le système gère :

- six types d'abonnement annuels, chacun avec un abonné principal et, selon le type, un conjoint et des enfants ;
- les réabonnements, une fois par année ;
- la mise à jour des abonnés et de leurs dépendants ;
- les tarifs et les dépenses obligatoires, modifiables une fois par année ;
- l'inscription des parties jouées sur les terrains ;
- l'inscription des dépenses, par les employés des services ;
- la gestion des employés, selon sept types ;
- six rapports et six statistiques, avec totaux et sous-totaux.

L'accès aux fonctions dépend du type d'employé.

## Technologies

- C#
- .NET : version à préciser
- Windows Forms (DataGridView, DatePicker, NumericUpDown, ComboBox, MaskedTextBox)
- LINQ to SQL
- Report Viewer pour les rapports
- SQL Server : version à préciser

## Installation

1. Cloner le dépôt :

   ```
   git clone https://github.com/gabsmedinat/gestion-clubs-golf.git
   ```

2. Créer la base de données sur votre instance SQL Server. Les tables et des données initiales sont dans `/Base de données`

3. Ouvrir `App.config` et remplacer `INSERER_ICI` par la chaîne de connexion de votre instance :

   ```xml
   <add name="clubs_golfs.Properties.Settings.BDB56P2AFAConnectionString"
       connectionString="INSERER_ICI"
       providerName="System.Data.SqlClient" />
   ```

   Dans le dossier `Base de données`, ouvrir `BASE DE DONNEES_TABLES.sql` et remplacer `INSERER_ICI` par le nom de la base de données de votre projet :

   ```sql
   USE [INSERER_ICI];
   -- ...
   MotDePasse VARCHAR(255) NOT NULL CONSTRAINT DF_Utilisateur_MDP DEFAULT 'INSERER_ICI', -- mot de passe par défaut
   ```

4. Ouvrir la solution dans Visual Studio et lancer l'application.

> Ce dépôt est une adaptation du projet réalisé en équipe. Il reprend la base du projet original, et la mise en forme des formulaires travaillés par les autres membres de l'équipe a été harmonisée pour garder une présentation cohérente.

## Structure du projet

```
gestion-clubs-golf/
├── Base de données/                 Scripts SQL : tables et données initiales
├── clubs-golfs/                     Projet Windows Forms
│   ├── frm*.cs                      Formulaires (authentification, menu, abonnements, rapports, statistiques…)
│   ├── DataClasses1.dbml            Modèle de données LINQ to SQL
│   ├── rptDepParAbonnement.rdlc     Rapport Report Viewer
│   ├── AbonnementHelper.cs          Logique liée aux abonnements
│   ├── Utilitaires.cs               Fonctions partagées
│   ├── Models/                      Classes d'affichage
│   ├── Properties/                  Paramètres et ressources
│   ├── Resources/                   Icônes
│   └── Images/                      Images des terrains
└── clubs-golfs.slnx                 Solution Visual Studio
```

## Utilisation

Connexion avec le numéro d'employé et le mot de passe. Le compte administrateur est l'employé numéro 1.

## Équipe

Projet réalisé en équipe de trois personnes.

- **Gabriel Medina** ([gabsmedinat](https://github.com/gabsmedinat)) : conception et validation de la base de données, insertion des données, cas d'utilisation « Inscription d'une partie jouée », « Inscription d'une dépense » et « Statistiques », et harmonisation de la mise en forme des formulaires.
- Deux autres membres ont travaillé sur le reste du projet.

## Crédits et attributions des icônes

Les icônes utilisées dans l'application ont été obtenues à partir des ressources suivantes :

### 1. Flaticon

- **Source :** [Flaticon – Icônes de golf](https://www.flaticon.com/fr/icones-gratuites/le-golf)
- **Utilisation :** Icônes relatives au golf et à l'identité visuelle de l'application.
- **Attribution :** Les auteurs respectifs des icônes sont crédités conformément aux conditions de licence de Flaticon.

### 2. Lucide Icons

- **Source :** [Lucide Icons](https://lucide.dev/icons/)
- **Utilisation :** Icônes d'interface pour les boutons et les rapports.
- **Projet :** [Lucide sur GitHub](https://github.com/lucide-icons/lucide)

### 3. Images des terrains
- **Source :** Génération d'images à l'aide de Google Gemini (Nano Banana)

Ces ressources graphiques appartiennent à leurs auteurs respectifs. Elles sont utilisées dans le cadre du développement de l'application de gestion du club de golf.

## Licence

Ce projet n'est pas sous licence ouverte. Tous droits réservés à son auteur.