UPDATE [dbo].[Materiales]
SET [StockGramos] = CASE [Nombre]
    WHEN N'PLA Premium' THEN 5000
    WHEN N'PETG Resistente' THEN 3000
    WHEN N'PETG Negro' THEN 0
    WHEN N'PLA Blanco' THEN 3000
    WHEN N'PLA Gris' THEN 0
    WHEN N'PETG Transparente' THEN 0
    WHEN N'PETG Azul' THEN 3000
    WHEN N'PLA Marfil' THEN 150
END
WHERE [Nombre] IN (
    N'PLA Premium',
    N'PETG Resistente',
    N'PETG Negro',
    N'PLA Blanco',
    N'PLA Gris',
    N'PETG Transparente',
    N'PETG Azul',
    N'PLA Marfil'
);