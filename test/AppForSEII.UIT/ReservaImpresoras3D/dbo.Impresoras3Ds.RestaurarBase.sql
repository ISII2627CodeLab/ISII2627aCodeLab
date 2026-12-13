DELETE FROM [dbo].[Impresoras3Ds];

INSERT INTO [dbo].[Impresoras3Ds] ([Nombre], [Modelo], [Tipo], [Descripcion], [PrecioKilovatioHora], [PrecioReserva])
VALUES
    (N'crusa', N'CR-10', 0, N'Impresora 3D de gran formato con una superficie de impresión de 300 x 300 x 400 mm. Ideal para proyectos grandes y detallados.', 0.15, 10.0),
    (N'Elegoo Mars 2 Pro', N'Elegoo Mars 2 Pro', 1, N'Impresora 3D de resina con una resolución de 0.05 mm y una superficie de impresión de 129 x 80 x 160 mm. Ideal para modelos detallados y miniaturas.', 0.20, 12.0),
    (N'Nave Espacial', N'Nave Espacial', 1, N'Impresora 3D de resina con una resolución de 0.05 mm y una superficie de impresión de 129 x 80 x 160 mm. Ideal para modelos detallados y miniaturas.', 30.0, 15.0);