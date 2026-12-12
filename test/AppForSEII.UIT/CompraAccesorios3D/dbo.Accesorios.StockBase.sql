UPDATE [dbo].[Accesorios]
SET [CantidadDisponible] = CASE [Nombre]
    WHEN N'Boquilla Latón 0.4mm' THEN 20
    WHEN N'Base Vidrio Templado' THEN 10
    WHEN N'Kit Limpieza Boquillas' THEN 15
    WHEN N'Espátula Metálica' THEN 25
    WHEN N'Tubo PTFE Capricorn' THEN 8
END
WHERE [Nombre] IN (
    N'Boquilla Latón 0.4mm',
    N'Base Vidrio Templado',
    N'Kit Limpieza Boquillas',
    N'Espátula Metálica',
    N'Tubo PTFE Capricorn'
);
