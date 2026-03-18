CREATE DATABASE GestionVehiculeProprietaire

CREATE TABLE Utilisateurs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NomUtilisateur NVARCHAR(50) NOT NULL UNIQUE,
    MotDePasse NVARCHAR(255) NOT NULL
)
INSERT INTO Utilisateurs (NomUtilisateur, MotDePasse)
VALUES ('Jm_malongi', '1234')

CREATE TABLE Proprietaire (
    IdProprietaire INT PRIMARY KEY,
    Nom NVARCHAR(50) NOT NULL,
    Postnom NVARCHAR(50),
    Prenom NVARCHAR(50),
    Commune NVARCHAR(30),
    Quartier NVARCHAR(30),
    Avenue NVARCHAR(30)
);
CREATE TABLE Vehicule (
    IdVehicule INT PRIMARY KEY,
    NumPlaque NVARCHAR(20) NOT NULL UNIQUE,
    Marque NVARCHAR(50),
    TypeVehicule NVARCHAR(50),
    AnnedeFab NVARCHAR(50),
    DateMisCirc date,
    IdProprietaire INT NOT NULL,

    CONSTRAINT FK_Vehicule_Proprietaire
    FOREIGN KEY (IdProprietaire)
    REFERENCES Proprietaire(IdProprietaire)
    ON DELETE CASCADE
);
CREATE VIEW V_RecuVehicule
AS
SELECT
    V.IdVehicule,
    V.NumPlaque,
    V.Marque,
    V.TypeVehicule,
    V.AnnedeFab,
    V.DateMisCirc,

    P.IdProprietaire,
    P.Nom,
    P.Postnom,
    P.Prenom,
    P.Commune,
    P.Quartier,
    P.Avenue,

    GETDATE() AS DateImpression
FROM Vehicule V
INNER JOIN Proprietaire P
    ON V.IdProprietaire = P.IdProprietaire;

SELECT * FROM V_RecuVehicule
