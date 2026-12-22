USE INSERER_ICI

PRINT  'Création de la base de données des clubs de golfs'
PRINT  'Dernière modification, 22-12-2026.'
PRINT  '- Inspirée du projet final du cours de Bases de Données III au sein du Cégep Gérald Godin'
PRINT  '- Modèle de Physique de Données et instructions fournies par le professeur'

PRINT 'Destruction des tables...';
IF OBJECT_ID('PartiesJouees', 'U') IS NOT NULL DROP TABLE PartiesJouees;
IF OBJECT_ID('Reabonnements', 'U') IS NOT NULL DROP TABLE Reabonnements;
IF OBJECT_ID('Depenses', 'U') IS NOT NULL DROP TABLE Depenses;
IF OBJECT_ID('Dependants', 'U') IS NOT NULL DROP TABLE Dependants;
IF OBJECT_ID('PrixDepensesAbonnements', 'U') IS NOT NULL DROP TABLE PrixDepensesAbonnements;
IF OBJECT_ID('Abonnements', 'U') IS NOT NULL DROP TABLE Abonnements;
IF OBJECT_ID('Services', 'U') IS NOT NULL DROP TABLE Services;
IF OBJECT_ID('Terrains', 'U') IS NOT NULL DROP TABLE Terrains;
IF OBJECT_ID('TypesAbonnement', 'U') IS NOT NULL DROP TABLE TypesAbonnement;
IF OBJECT_ID('Employes', 'U') IS NOT NULL DROP TABLE Employes;
IF OBJECT_ID('TypesEmploye', 'U') IS NOT NULL DROP TABLE TypesEmploye;
IF OBJECT_ID('Provinces', 'U') IS NOT NULL DROP TABLE Provinces;
PRINT 'Toutes les tables ont été supprimées.';

CREATE TABLE Provinces(
	Id CHAR(2) PRIMARY KEY NOT NULL,
	Nom VARCHAR(30) NOT NULL,
	Remarque VARCHAR(100)
);

CREATE TABLE TypesEmploye(
	No INT PRIMARY KEY NOT NULL,
	Description VARCHAR(50) NOT NULL,
	Remarque VARCHAR(100)
);

CREATE TABLE Employes(
	No INT PRIMARY KEY NOT NULL,
	MotDePasse VARCHAR (255) NOT NULL CONSTRAINT DF_Utilisateur_MDP DEFAULT 'INSERER_ICI', --MDP par defaut ('INSERER_ICI')
	Nom VARCHAR(50) NOT NULL,
	Prenom VARCHAR(50) NOT NULL,
	Sexe CHAR(1) NOT NULL,
	Age INT NOT NULL,
	NoCivique INT NOT NULL,
	Rue VARCHAR(30) NOT NULL,
	Ville VARCHAR(20) NOT NULL,
	IdProvince CHAR(2) NOT NULL REFERENCES Provinces(Id),
	CodePostal VARCHAR(6) NOT NULL,
	Telephone VARCHAR(10) NOT NULL,
	Courriel VARCHAR(255) UNIQUE NOT NULL,
	Cellulaire VARCHAR(10) NULL,
	SalaireHoraire MONEY NOT NULL,
	NoTypeEmploye INT NOT NULL REFERENCES TypesEmploye(No),
	Remarque VARCHAR(100)
);


CREATE TABLE Services(
	No INT PRIMARY KEY NOT NULL,
	TypeService  VARCHAR(50) NOT NULL,
	NoEmploye INT REFERENCES Employes(No) NOT NULL,
	Remarque VARCHAR(100)
	);

CREATE TABLE TypesAbonnement (
	No INT NOT NULL PRIMARY KEY,
	Description VARCHAR(100),
	Remarque VARCHAR(100)
)

CREATE TABLE Abonnements (
	Id                   VARCHAR(55) PRIMARY KEY  NOT NULL,
	DateAbonnement       DATE NOT NULL, 
	Nom                  VARCHAR(50) NOT NULL,
	Prenom               VARCHAR(50) NOT NULL,
	Sexe                 VARCHAR(1) NOT NULL,
	DateNaissance        DATE NOT NULL,
	NoCivique            INT NOT NULL,
	Rue                  VARCHAR(30)  NOT NULL,
	Ville                VARCHAR(20)  NOT NULL,
	IdProvince           VARCHAR(2) NOT NULL,
	CodePostal           VARCHAR(6) NOT NULL,
	Telephone            VARCHAR(10) NOT NULL,
	Cellulaire           VARCHAR(10) NULL,
	Courriel             VARCHAR(20) NOT NULL,
	NoTypeAbonnement     INT NOT NULL REFERENCES TypesAbonnement(No),
	Remarque             VARCHAR(100)
)

CREATE TABLE Depenses(
	No INT PRIMARY KEY NOT NULL,
	IdAbonnement VARCHAR(55) REFERENCES Abonnements(Id) NOT NULL,
	DateDepense DATE NOT NULL,
	Montant MONEY NOT NULL,
	NoService INT REFERENCES Services(No) NOT NULL,
	Remarque VARCHAR(100)
	);

CREATE TABLE Dependants(
	Id VARCHAR(20) NOT NULL ,
	Nom VARCHAR(50) NOT NULL,
	Prenom VARCHAR(50) NOT NULL,
	Sexe CHAR(1) NOT NULL,
	DateNaissance DATE NOT NULL,
	IdAbonnement VARCHAR(55) REFERENCES Abonnements(Id) NOT NULL,
	Remarque VARCHAR(100)
);

CREATE TABLE Terrains (
	No INT NOT NULL PRIMARY KEY,
	Nom  VARCHAR(50) NOT NULL,
	NombreTrous INT,
	Description VARCHAR(100),
	Remarque VARCHAR(100)

);

CREATE TABLE PartiesJouees (
	IdAbonnement VARCHAR(55) NOT NULL REFERENCES Abonnements(Id),
	NoTerrain INT NOT NULL REFERENCES Terrains(No),
	DatePartie DATE NOT NULL,
	Pointage INT NOT NULL,
	Remarque VARCHAR(100),
	CONSTRAINT PK_PartiesJouees PRIMARY KEY(IdAbonnement,NoTerrain,DatePartie)
);

CREATE TABLE Reabonnements (
	IdAbonnement VARCHAR(55) NOT NULL REFERENCES Abonnements(Id),
	DateRenouvellement DATE NOT NULL,
	Remarque VARCHAR(100),
	CONSTRAINT PK_Reabonnements PRIMARY KEY(IdAbonnement,DateRenouvellement)
);

CREATE TABLE PrixDepensesAbonnements (
	NoTypeAbonnement INT NOT NULL  REFERENCES TypesAbonnement(No),
	Annee INT NOT NULL,
	Prix MONEY NOT NULL,
	DepensesObligatoires MONEY NOT NULL,
	Remarque VARCHAR(100),
	CONSTRAINT PK_PrixDepensesAbonnements PRIMARY KEY(NoTypeAbonnement,Annee)
);