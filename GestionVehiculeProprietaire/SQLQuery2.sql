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