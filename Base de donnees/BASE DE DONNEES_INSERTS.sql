USE BDB56P2AFA
--SELECT * FROM sys.tables
--SELECT * FROM Provinces
--SELECT * FROM TypesEmploye
SELECT * FROM Employes
--SELECT * FROM Services
--SELECT * FROM Terrains
--SELECT * FROM TypesAbonnement
--SELECT * FROM PrixDepensesAbonnements

-- Suppression des données des tables si elles existent --
DELETE FROM PartiesJouees WHERE 1 = 1
DELETE FROM Reabonnements WHERE 1 = 1
DELETE FROM Depenses WHERE 1 = 1
DELETE FROM Dependants WHERE 1 = 1
DELETE FROM Abonnements WHERE 1 = 1
DELETE FROM PrixDepensesAbonnements WHERE 1 = 1
DELETE FROM TypesAbonnement WHERE 1 = 1
DELETE FROM Terrains WHERE 1 = 1
DELETE FROM Services WHERE 1 = 1
DELETE FROM Employes WHERE 1 = 1
DELETE FROM TypesEmploye WHERE 1 = 1
DELETE FROM Provinces WHERE 1 = 1

INSERT INTO Provinces VALUES 
	('AB','Alberta',NULL),
	('BC','Colombie-Britannique', NULL),
	('MB','Manitoba',NULL),
	('NB','Nouveau-Brunswick',NULL),
	('NL','Terre-Neuve et Labrador',NULL),
	('NT','Territoires du Nord-Ouest',NULL),
	('NS','Nouvelle-Écosse',NULL),
	('NU','Nunavut',NULL),
	('ON','Ontario',NULL),
	('PE','île-du-Prince-Édouard',NULL),
	('QC','Québec',NULL),
	('SK','Saskatchewan',NULL),
	('YT','Territoire du Yukon',NULL)

INSERT INTO TypesEmploye VALUES 
	(1,'Administrateur','Il n`y en a qu`un et son numéro est 1'),
	(2,'Direction',NULL),
	(3,'Propriétaire d`un club', NULL),
	(4,'Employé d`un club',NULL),
	(5,'Employé Pro-Shop',NULL),
	(6,'Employé d`un restaurant',NULL),
	(7,'Professeur de golf',NULL)

INSERT INTO Employes (No,Nom,Prenom,Sexe,Age,NoCivique,Rue,Ville,IdProvince,CodePostal,Telephone,Cellulaire,Courriel,SalaireHoraire, NoTypeEmploye, Remarque) VALUES 
	(1, 'Diédhiou','Alain','H',22,125,'Rue Amoureuse','Montréal','QC','H4L0C8','5142526854',NULL,'a.diedhiou@gmail.com',24.25,1,NULL ),
	(2, 'Diop','Fatou','F',20,128,'Rue LaCroix','Montréal','QC','H4Z0Y8','4382226851',NULL,'f.diop@gmail.com',22.25,2,NULL ),
	(3, 'Gabriel','Medina','H',28,2550,'Rue Ballet','Montréal','QC','H2L0C8','4382526854',NULL,'g.medina@gmail.com',18.25,3,NULL ),
	(4, 'Poilievre','Jerson','H',33,1150,'Rue de la Cote Vertueuse','Montréal','QC','H4C1Y5','5142521254',NULL,'j.poilievre@gmail.com',18.25,4,NULL ),
	(5, 'Tissanne','Roxanne','F',21,235,'Rue de l`Ouest','Montréal','QC','P4L0C1','4382522254',NULL,'r.tissane@gmail.com',18.75,4,NULL ),
	(6, 'Sarkar','Camille','F',22,4325,'Rue Perla Negra','Montréal','QC','H1L0C2','4382212824',NULL,'c.sarkar@gmail.com',18.25,5,NULL ),
	(7, 'Vargas','Serge','H',28,125,'Rue Singularité','Montréal','QC','P9L0C8','4382526854',NULL,'s.vargas@gmail.com',18.25,6,NULL ),
	(8, 'Auguste','César','H',22,128,'Rue Amoureuse','Montréal','QC','H1L0C1','4382920854',NULL,'c.auguste@gmail.com',18.25,6,NULL ),
	(9, 'LaPlace','Minerva','F',22,1725,'Rue Justice','Montréal','QC','H2L1C3','4382526050',NULL,'m.laplace@gmail.com',18.25,6,NULL ),
	(10,'Carney','Jessica','F',22,2125,'Rue Cognac','Montréal','QC','H4M0K8','4386566856',NULL,'j.carney@gmail.com',20.25,7,NULL ),
	(11,'Lavigne','Hélène','F',22,1175,'Rue Mirage','Montréal','QC','N2L2J6','5142026804',NULL,'h.lavigne@gmail.com',20.25,7,NULL ),
	(12,'Fiallos','Thomas','H',22,1254,'Rue Palestine','Montréal','QC','J4K0C8','4385556564',NULL,'t.fiallos@gmail.com',20.25,7,NULL )

INSERT INTO Services VALUES 
	(1,'Magasin Pro-Shop',6,NULL),
	(2,'Restaurant',7,NULL),
	(3,'Restaurant',8,NULL),
	(4,'Leçon de golf',10,NULL),
	(5,'Leçon de golf',11,NULL),
	(6,'Leçon de golf',12,NULL)

INSERT INTO Terrains VALUES
	(1,'Terrain de Golf Magog',18,NULL,NULL),
	(2,'Terrain de Golf Gaspésie',18,NULL,NULL),
	(3,'Terrain de Golf Goldmember',18,NULL,NULL),
	(4,'Terrain de Golf Bengala',9,NULL,NULL),
	(5,'Terrain de Golf Mousquetaire',9,NULL,NULL),
	(6,'Terrain de Golf Nostradamus',9,NULL,NULL)

INSERT INTO TypesAbonnement VALUES 
	(1,'Personne seule',NULL),
	(2,'Âge d’or',NULL),
	(3,'Couple',NULL),
	(4,'Famille (couple + 1 enfant)',NULL),
	(5,'Famille (couple + 2 enfants)',NULL),
	(6,'Famille (couple + 3 enfants ou plus)',NULL)

INSERT INTO PrixDepensesAbonnements VALUES 
	(1, 2026, 900, 450,NULL),
	(2, 2026, 550, 450, NULL),
	(3, 2026, 1300, 750, NULL),
	(4, 2026, 1800, 750,NULL),
	(5, 2026, 2000, 750, NULL),
	(6, 2026, 2200, 750, NULL)

INSERT INTO Abonnements VALUES
	('Gervais1P','2026-01-10','Gervais','Louis','H','1975-03-12',845,'Rue Sherbrooke','Montréal','QC','H3A1B2','5142361122','5148891122','lgervais@mail.ca',3,NULL),
	('Tremblay2P','2026-02-03','Tremblay','Sophie','F','1990-08-21',210,'Av du Parc','Longueuil','QC','J4K1A1','4502241188',NULL,'stremblay@mail.ca',1,NULL),
	('Roy3P','2025-05-20','Roy','Jean-Guy','H','1958-04-14',33,'Rue Principale','Saint-Lambert','QC','J4P2K9','4505551234',NULL,'jgroy@mail.ca',2,NULL),
	('Lavoie4P','2026-03-15','Lavoie','Mathieu','H','1982-11-30',1560,'Boul Taschereau','Brossard','QC','J4W1M5','4505558899','4385559900','mlavoie@mail.ca',4,NULL),
	('Bouchard5P','2025-04-01','Bouchard','Éric','H','1979-07-07',18,'Rue des Érables','Laval','QC','H7N2P9','4505556677',NULL,'ebouchard@mail.ca',5,NULL),
	('Nguyen6P','2026-06-01','Nguyen','Thanh','H','1976-12-05',905,'Ch de la Côte','Québec','QC','G1R2B3','4185557788',NULL,'tnguyen@mail.ca',6,NULL),
	('Cote7P','2026-07-14','Côté','Patrick','H','1985-09-09',77,'Rue Saint-Denis','Montréal','QC','H2X3K1','5143336677','5147778899','pcote@mail.ca',3,NULL),
	('Simard8P','2025-06-01','Simard','Karine','F','1999-02-27',600,'Rue Jarry','Montréal','QC','H2P2G6','5147771122',NULL,'ksimard@mail.ca',1,'Non renouvelé en 2026')

INSERT INTO Dependants VALUES
	('Gervais1F0','Gervais','Julie','F','1977-06-02','Gervais1P',NULL),
	('Lavoie4F0','Lavoie','Catherine','F','1984-02-09','Lavoie4P',NULL),
	('Lavoie4E1','Lavoie','Léa','F','2017-09-14','Lavoie4P',NULL),
	('Bouchard5F0','Bouchard','Nadia','F','1981-01-25','Bouchard5P',NULL),
	('Bouchard5E1','Bouchard','Zoé','F','2012-05-18','Bouchard5P',NULL),
	('Bouchard5E2','Bouchard','Liam','H','2015-10-02','Bouchard5P',NULL),
	('Nguyen6F0','Nguyen','Mai','F','1978-03-22','Nguyen6P',NULL),
	('Nguyen6E1','Nguyen','Anh','H','2010-06-11','Nguyen6P',NULL),
	('Nguyen6E2','Nguyen','Minh','H','2013-08-30','Nguyen6P',NULL),
	('Nguyen6E3','Nguyen','Linh','F','2019-01-17','Nguyen6P',NULL),
	('Cote7F0','Côté','Anne-Sophie','F','1986-04-04','Cote7P',NULL)

INSERT INTO Reabonnements VALUES
	('Roy3P','2026-05-20','Renouvelé en ligne'),
	('Bouchard5P','2026-04-01',NULL)

INSERT INTO PartiesJouees VALUES
	('Gervais1P',1,'2026-06-13',92,NULL),
	('Gervais1P',4,'2026-06-20',48,'Vent fort'),
	('Tremblay2P',2,'2026-07-04',85,NULL),
	('Roy3P',4,'2026-06-02',52,NULL),
	('Roy3P',5,'2026-08-15',49,NULL),
	('Lavoie4P',3,'2026-07-25',101,NULL),
	('Bouchard5P',1,'2026-05-10',88,NULL),
	('Bouchard5P',6,'2026-09-05',44,'Pluie'),
	('Nguyen6P',6,'2026-06-27',46,NULL),
	('Cote7P',2,'2026-09-19',90,NULL),
	('Simard8P',5,'2025-08-23',53,NULL)

INSERT INTO Depenses VALUES
	(1,'Gervais1P','2026-01-15',84.50,2,'Dîner du club'),
	(2,'Gervais1P','2026-06-20',129.99,1,'Balles et gants'),
	(3,'Tremblay2P','2026-02-10',60.00,1,NULL),
	(4,'Tremblay2P','2026-07-08',75.00,4,'Leçon de golf 1 h'),
	(5,'Roy3P','2026-06-02',35.00,3,NULL),
	(6,'Roy3P','2026-06-10',110.00,5,'Deux leçons'),
	(7,'Lavoie4P','2026-03-20',250.00,1,'Équipement pour Léa'),
	(8,'Lavoie4P','2026-07-25',95.00,6,NULL),
	(9,'Bouchard5P','2026-05-12',42.25,2,NULL),
	(10,'Nguyen6P','2026-06-30',320.00,4,'Leçons pour les enfants'),
	(11,'Cote7P','2026-09-22',18.75,3,NULL),
	(12,'Cote7P','2026-10-05',610.00,1,'Ensemble de bâtons')

