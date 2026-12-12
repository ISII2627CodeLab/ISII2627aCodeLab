using AppForSEII.API.Models;
using Microsoft.AspNetCore.Identity;

namespace AppForSEII.API.Data;

    public class SeedData{
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger)
        {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try
            {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try
            {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");
            }
            try{
                SeedLicenciasModelo3D(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the LicenciasModelo3D in the Database.");
            }
            try
            {
                SeedModelos3D(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Modelos3D in the Database.");
            }

            try
            {
                SeedMaterialesYPiezas(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding Materials and Piezas3D in the Database.");
            }

            try
            {
                var cliente = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                SeedEncargoImpresion(dbContext, cliente);
                
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding an EncargoImpresion in the Database.");
                
            }
            try
            {
            SeedImpresora3D(dbContext);
            }
            catch (Exception ex)
            {
            logger.LogError(ex, "An error occurred seeding the Impresoras3D in the Database.");
            }
            try
            {
                SeedAccesorios(dbContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding the Accesorios in the Database.");
            }
            try
            {
                var cliente = dbContext.Users.OfType<Cliente>().FirstOrDefault(u => u.UserName == "peter@uclm.es");
                SeedCompraAccesorios(dbContext, cliente);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred seeding a CompraAccesorios in the Database.");
            }
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles)
        {
            foreach (string roleName in roles)
            {
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles) {
            //first, it checks the user does not already exist in the DB
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null) {
                Cliente cliente = new Cliente("1", "Elena", "Navarro Martínez", "elena@uclm.es", "Calle Cervantes 1");
                cliente.EmailConfirmed = true;

                var result = userManager.CreateAsync(cliente, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //administrator role
                    userManager.AddToRoleAsync(cliente, roles[0]).Wait();
                }
            }


            if (userManager.FindByNameAsync("peter@uclm.es").Result == null) {
                //A customer class has been defined because it has different attributes (purchase, rental, etc.)
                Cliente cliente = new Cliente("3", "Peter", "Jackson", "peter@uclm.es", "Calle Dulcinea 2");
                cliente.EmailConfirmed = true;

                var result = userManager.CreateAsync(cliente, "OtherPass12$");

                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    //customer role
                    userManager.AddToRoleAsync(cliente, roles[2]).Wait();

                }
            }
        }
        
        public static void SeedLicenciasModelo3D(ApplicationDbContext dbcontext)
        {
            if (dbcontext.LicenciasModelo3D.FirstOrDefault(l => l.Nombre == "Licencia Estándar") == null)
            {
                LicenciaModelo3D licencia = new LicenciaModelo3D
                (
                    "Licencia Estándar",
                    DateTime.Now.AddYears(1)
                );
                dbcontext.LicenciasModelo3D.Add(licencia);
            }

            //licencia que caduca en menos de un mes (para el FA 7.4)
            LicenciaModelo3D? licenciaTemporal = dbcontext.LicenciasModelo3D.FirstOrDefault(l => l.Nombre == "Licencia Temporal");
            if (licenciaTemporal == null)
            {
                licenciaTemporal = new LicenciaModelo3D
                (
                    "Licencia Temporal",
                    DateTime.Today.AddDays(15)
                );
                dbcontext.LicenciasModelo3D.Add(licenciaTemporal);
            }
            else
            {
                //cada vez que arranca la API se vuelve a poner a hoy + 15 días
                licenciaTemporal.FechaExpiracion = DateTime.Today.AddDays(15);
            }
            dbcontext.SaveChanges();
        }
        public static void SeedModelos3D(ApplicationDbContext dbcontext)
        {
            LicenciaModelo3D? licenciaEstandar = dbcontext.LicenciasModelo3D.FirstOrDefault(l => l.Nombre == "Licencia Estándar");
            LicenciaModelo3D? licenciaTemporal = dbcontext.LicenciasModelo3D.FirstOrDefault(l => l.Nombre == "Licencia Temporal");

            if (licenciaEstandar != null && dbcontext.Modelos3D.FirstOrDefault(m => m.Nombre == "Robot") == null)
            {
                Modelo3D modelo = new Modelo3D("Robot", "Personajes", FormatoModelo3D.OBJ, 15, licenciaEstandar);
                dbcontext.Modelos3D.Add(modelo);
            }
            if (licenciaEstandar != null && dbcontext.Modelos3D.FirstOrDefault(m => m.Nombre == "Dragon de fuego") == null)
            {
                Modelo3D modelo = new Modelo3D("Dragon de fuego", "Personajes", FormatoModelo3D.STL, 10, licenciaEstandar);
                dbcontext.Modelos3D.Add(modelo);
            }
            if (licenciaEstandar != null && dbcontext.Modelos3D.FirstOrDefault(m => m.Nombre == "Jarron moderno") == null)
            {
                Modelo3D modelo = new Modelo3D("Jarron moderno", "Decoración", FormatoModelo3D.TresMF, 25, licenciaEstandar);
                dbcontext.Modelos3D.Add(modelo);
            }
            if (licenciaTemporal != null && dbcontext.Modelos3D.FirstOrDefault(m => m.Nombre == "Llavero") == null)
            {
                Modelo3D modelo = new Modelo3D("Llavero", "Complementos", FormatoModelo3D.STL, 5, licenciaTemporal);
                dbcontext.Modelos3D.Add(modelo);
            }
            dbcontext.SaveChanges();
        }
        public static void SeedMaterialesYPiezas(ApplicationDbContext dbContext)
        {
            // 1. Seed Materiales
            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Premium") == null)
            {
                dbContext.Materiales.Add(new Material("PLA Premium", 0.05m, 5000m));
            }

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Resistente") == null)
            {
                dbContext.Materiales.Add(new Material("PETG Resistente", 0.08m, 3000m));
            }
            //UC1_4 Y 5
            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Negro") == null)
            {
                dbContext.Materiales.Add(new Material("PETG Negro", 0.08m, 0m));
            }

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Blanco") == null)
            {
                dbContext.Materiales.Add(new Material("PLA Blanco", 0.05m, 3000m));
            }

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Gris") == null)
            {
                dbContext.Materiales.Add(new Material("PLA Gris", 0.05m, 0m));
            }

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Transparente") == null)
            {
                dbContext.Materiales.Add(new Material("PETG Transparente", 0.08m, 0m));
            }
            //
            // Materiales para el cambio manual de material

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Azul") == null)
            {
                dbContext.Materiales.Add(new Material("PETG Azul", 0.08m, 3000m));
            }

            if (dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Marfil") == null)
            {
                dbContext.Materiales.Add(new Material("PLA Marfil", 0.05m, 150m));
            }

            dbContext.SaveChanges();

            // 2. Seed Piezas3D
            var pla = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Premium");
            var petg = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Resistente");

            if (dbContext.Piezas3D.FirstOrDefault(p => p.Nombre == "Soporte Auriculares") == null)
            {
                var pieza = new Pieza3D("Soporte Auriculares", "Soporte para auriculares", 150.0, 15, CategoriaPieza.HerramientasYAccesorios);
                dbContext.Piezas3D.Add(pieza);
        
                // Cambiado esto por cambio en el Cu. En vez de pieza.Material = pla, usamos PiezaMaterial
                if (pla != null)
                {
                    PiezaMaterial piezaMaterial = new PiezaMaterial(
                        pieza,
                        pla
                    );
                    dbContext.PiezaMaterials.Add(piezaMaterial);
                }
            }

            if (dbContext.Piezas3D.FirstOrDefault(p => p.Nombre == "Figura Dragon") == null)
            {
                var pieza = new Pieza3D("Figura Dragon", "Figura decorativa de dragón", 80.0, 10, CategoriaPieza.Decoracion);
                dbContext.Piezas3D.Add(pieza);
                
                //aqui tamb cambio
                if (petg != null)
                {
                    var piezaMaterial = new PiezaMaterial { Pieza3D = pieza, Material = petg };
                    dbContext.PiezaMaterials.Add(piezaMaterial);
                }
            }

                //añadido para UC1_4 y UC1_5 hasta linea 335
                var soporteMovil = dbContext.Piezas3D
                    .FirstOrDefault(p => p.Nombre == "Soporte para móvil");

                if (soporteMovil == null)
                {
                    soporteMovil = new Pieza3D(
                        "Soporte para móvil",
                        "Soporte de sobremesa para colocar dispositivos móviles",
                        80.0,
                        10,
                        CategoriaPieza.HerramientasYAccesorios
                    );

                    dbContext.Piezas3D.Add(soporteMovil);
                }

                var organizadorCables = dbContext.Piezas3D
                    .FirstOrDefault(p => p.Nombre == "Organizador de cables");

                if (organizadorCables == null)
                {
                    organizadorCables = new Pieza3D(
                        "Organizador de cables",
                        "Organizador para mantener ordenados los cables",
                        80.0,
                        10,
                        CategoriaPieza.HerramientasYAccesorios
                    );

                    dbContext.Piezas3D.Add(organizadorCables);
                }

                dbContext.SaveChanges();

                //recuperar los materiales
                var petgNegro = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Negro");
                var plaBlanco = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Blanco");

                var plaGris = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PLA Gris");
                var petgTransparente = dbContext.Materiales.FirstOrDefault(m => m.Nombre == "PETG Transparente");

                // Soporte para movil: PETG Negro (sin stock) y PLA Blanco (disponible)
                if (petgNegro != null &&
                    !dbContext.PiezaMaterials.Any(pm =>
                        pm.Pieza3DId == soporteMovil.Id && pm.MaterialId == petgNegro.Id))
                {
                    dbContext.PiezaMaterials.Add(new PiezaMaterial(soporteMovil, petgNegro));
                }

                if (plaBlanco != null &&
                    !dbContext.PiezaMaterials.Any(pm =>
                        pm.Pieza3DId == soporteMovil.Id && pm.MaterialId == plaBlanco.Id))
                {
                    dbContext.PiezaMaterials.Add(new PiezaMaterial(soporteMovil, plaBlanco));
                }

                // Organizador de cables: ambos materiales sin stock
                if (plaGris != null &&
                    !dbContext.PiezaMaterials.Any(pm =>
                        pm.Pieza3DId == organizadorCables.Id && pm.MaterialId == plaGris.Id))
                {
                    dbContext.PiezaMaterials.Add(new PiezaMaterial(organizadorCables, plaGris));
                }

                if (petgTransparente != null &&
                    !dbContext.PiezaMaterials.Any(pm =>
                        pm.Pieza3DId == organizadorCables.Id && pm.MaterialId == petgTransparente.Id))
                {
                    dbContext.PiezaMaterials.Add(new PiezaMaterial(organizadorCables, petgTransparente));
                }
                // fin añadido para UC1_4 y UC1_5
                //añadido para UC1_18 Y 19
            // Pieza para probar el cambio manual de material
            var portalapices = dbContext.Piezas3D
                .FirstOrDefault(p => p.Nombre == "Portalápices");

            if (portalapices == null)
            {
                portalapices = new Pieza3D(
                    "Portalápices",
                    "Portalápices compacto para escritorio",
                    80.0,
                    10,
                    CategoriaPieza.HerramientasYAccesorios
                );

                dbContext.Piezas3D.Add(portalapices);
            }

            dbContext.SaveChanges();

            var petgAzul = dbContext.Materiales
                .FirstOrDefault(m => m.Nombre == "PETG Azul");

            var plaMarfil = dbContext.Materiales
                .FirstOrDefault(m => m.Nombre == "PLA Marfil");

            if (plaMarfil != null) //para test 19
            {
                plaMarfil.StockGramos = 150m;
            }

            // PETG Azul será el material por defecto
            if (petgAzul != null &&
                !dbContext.PiezaMaterials.Any(pm =>
                    pm.Pieza3DId == portalapices.Id && pm.MaterialId == petgAzul.Id))
            {
                dbContext.PiezaMaterials.Add(new PiezaMaterial(portalapices, petgAzul));
            }

            // PLA Marfil será el material alternativo
            if (plaMarfil != null &&
                !dbContext.PiezaMaterials.Any(pm =>
                    pm.Pieza3DId == portalapices.Id && pm.MaterialId == plaMarfil.Id))
            {
                dbContext.PiezaMaterials.Add(new PiezaMaterial(portalapices, plaMarfil));
            }

            dbContext.SaveChanges();
            var soporteAuriculares = dbContext.Piezas3D
                .FirstOrDefault(p => p.Nombre == "Soporte Auriculares");

            var figuraDragon = dbContext.Piezas3D
                .FirstOrDefault(p => p.Nombre == "Figura Dragon");

            if (soporteAuriculares != null)
                soporteAuriculares.Cantidad = 15;

            if (figuraDragon != null)
                figuraDragon.Cantidad = 10;

            if (soporteAuriculares != null && //para test 19 que sea compatible con PLA Marfil
                plaMarfil != null &&
                !dbContext.PiezaMaterials.Any(pm =>
                    pm.Pieza3DId == soporteAuriculares.Id &&
                    pm.MaterialId == plaMarfil.Id))
            {
                dbContext.PiezaMaterials.Add(
                    new PiezaMaterial(soporteAuriculares, plaMarfil));
            }

            dbContext.SaveChanges();
        }

        public static void SeedEncargoImpresion(ApplicationDbContext dbContext, Cliente? cliente)
        {
            if (!dbContext.EncargosImpresion.Any())
            {
                var pieza = dbContext.Piezas3D.OrderBy(p => p.Id).FirstOrDefault();
                var material = dbContext.Materiales.OrderBy(m => m.Id).FirstOrDefault();

                if (pieza == null || material == null) return;

                var encargo = new EncargoImpresion
                {
                    FechaEncargo = DateTime.Now,
                    NombreCliente = cliente?.Name ?? "Peter",
                    ApellidosCliente = cliente?.Surname ?? "Jackson",
                    DireccionEnvio = "Avda. España s/n, Albacete",
                    NumeroTelefono = "600123456",
                    Descripcion = "Encargo de prueba inicial",
                    PrecioTotal = 15.0m,
                    MetodoPago = MetodoPago.Bizum
                };

                var linea = new LineaEncargo
                {
                    Cantidad = 1,
                    PrecioUnidad = 15.0m,
                    Subtotal = 15.0m,
                    Pieza = pieza,
                    MaterialSeleccionado = material,
                    EncargoImpresion = encargo
                };

                if (encargo.LineasEncargo != null)
                {
                    encargo.LineasEncargo.Add(linea);
                }

                dbContext.EncargosImpresion.Add(encargo);
            }

            dbContext.SaveChanges();
        }
        public static void SeedImpresora3D(ApplicationDbContext dbContext)
        {
            if (dbContext.Impresoras3Ds.FirstOrDefault(m => m.Nombre == "Robot") == null)
            {
                var impresora = new Impresora3D
                (   
                 "crusa",
            "CR-10",
            TipoImpresora.Filamento,
            "Impresora 3D de gran formato con una superficie de impresión de 300 x 300 x 400 mm. Ideal para proyectos grandes y detallados.",
            0.15m,
            10.0m
                );
                dbContext.Impresoras3Ds.Add(impresora);
            }

            if (dbContext.Impresoras3Ds.FirstOrDefault(m => m.Nombre == "Castillo") == null)
            {
                var impresora = new Impresora3D
                (
                   "Elegoo Mars 2 Pro",
                "Elegoo Mars 2 Pro",
                TipoImpresora.Resina,
                "Impresora 3D de resina con una resolución de 0.05 mm y una superficie de impresión de 129 x 80 x 160 mm. Ideal para modelos detallados y miniaturas.",
                0.20m,
                12.0m
                );
                dbContext.Impresoras3Ds.Add(impresora);
            }

            if (dbContext.Impresoras3Ds.FirstOrDefault(m => m.Nombre == "Nave Espacial") == null)
            {
                var impresora = new Impresora3D
                (
                    "Nave Espacial",
             "Nave Espacial",
                TipoImpresora.Resina,
                "Impresora 3D de resina con una resolución de 0.05 mm y una superficie de impresión de 129 x 80 x 160 mm. Ideal para modelos detallados y miniaturas.",
                30.0m,
                15.0m 
                );
                dbContext.Impresoras3Ds.Add(impresora);
            }

            dbContext.SaveChanges();
  
        }

        public static void SeedAccesorios(ApplicationDbContext dbContext)
        {
            if (dbContext.Accesorios.FirstOrDefault(a => a.Nombre == "Boquilla Latón 0.4mm") == null)
            {
                dbContext.Accesorios.Add(new Accesorio("Boquilla Latón 0.4mm", CategoriaAccesorio.BOQUILLAS, "Ender 3 / Prusa MK3", 20, 5.99m));
            }

            if (dbContext.Accesorios.FirstOrDefault(a => a.Nombre == "Base Vidrio Templado") == null)
            {
                dbContext.Accesorios.Add(new Accesorio("Base Vidrio Templado", CategoriaAccesorio.BASES_IMPRESION, "Universal 220x220mm", 10, 20.00m));
            }

            if (dbContext.Accesorios.FirstOrDefault(a => a.Nombre == "Kit Limpieza Boquillas") == null)
            {
                dbContext.Accesorios.Add(new Accesorio("Kit Limpieza Boquillas", CategoriaAccesorio.KITS_LIMPIEZA, "Universal", 15, 12.50m));
            }

            if (dbContext.Accesorios.FirstOrDefault(a => a.Nombre == "Espátula Metálica") == null)
            {
                dbContext.Accesorios.Add(new Accesorio("Espátula Metálica", CategoriaAccesorio.HERRAMIENTAS, "Universal", 25, 7.50m));
            }

            if (dbContext.Accesorios.FirstOrDefault(a => a.Nombre == "Tubo PTFE Capricorn") == null)
            {
                dbContext.Accesorios.Add(new Accesorio("Tubo PTFE Capricorn", CategoriaAccesorio.REPUESTOS, "Bowden 1.75mm", 8, 14.99m));
            }

            dbContext.SaveChanges();
        }

        public static void SeedCompraAccesorios(ApplicationDbContext dbContext, Cliente? cliente)
        {
            if (!dbContext.ComprasAccesorios.Any())
            {
                var accesorio = dbContext.Accesorios.OrderBy(a => a.Id).FirstOrDefault();

                if (accesorio == null) return;

                var compra = new CompraAccesorios(
                    DateTime.Now,
                    cliente?.Name ?? "Peter",
                    cliente?.Surname ?? "Jackson",
                    cliente?.DireccionFacturacion ?? "Calle Dulcinea 2",
                    "600123456",
                    accesorio.Precio * 2,
                    MetodoPago.TarjetaCredito,
                    cliente
                );

                var linea = new LineaCompraAccesorio(
                    2,
                    accesorio.Precio,
                    accesorio.Precio * 2,
                    accesorio,
                    compra
                );

                compra.LineasCompra.Add(linea);
                dbContext.ComprasAccesorios.Add(compra);
            }

            dbContext.SaveChanges();
        }
    

}