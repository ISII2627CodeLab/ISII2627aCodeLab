namespace AppForSEII.API.DTOs.Pieza3DDTOs
{
    public class Pieza3DSelectDTO
    {
        public Pieza3DSelectDTO()
        {
            Nombre = string.Empty;
            Descripcion = string.Empty;
            MaterialNombre = string.Empty;
        }
        public Pieza3DSelectDTO(int id, string nombre, string descripcion, double pesoGramos, int cantidad, CategoriaPieza categoria, int materialId, string materialNombre, List<MaterialPiezaSelectDTO> materialesCompatibles)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            PesoGramos = pesoGramos;
            Cantidad = cantidad;
            Categoria = categoria;
            MaterialId = materialId; //3-12-26 21:44 y en linea 11 tambien
            MaterialNombre = materialNombre;
            MaterialesCompatibles = materialesCompatibles;
        }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public double PesoGramos { get; set; }
        public int Cantidad { get; set; }
        //3-12-26 21:36
        public int MaterialId { get; set; }
        public CategoriaPieza Categoria { get; set; }
        public string MaterialNombre { get; set; }

        public List<MaterialPiezaSelectDTO> MaterialesCompatibles { get; set; } = new List<MaterialPiezaSelectDTO>();

          public override bool Equals(object? obj){
            if (obj is Pieza3DSelectDTO otro){
                return Id == otro.Id && Nombre == otro.Nombre && Cantidad == otro.Cantidad;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Nombre, Descripcion, PesoGramos, Cantidad, Categoria, MaterialNombre);
        }
    }

    public class MaterialPiezaSelectDTO
    {
        public int MaterialId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioPorGramo { get; set; }
        public decimal StockGramos { get; set; }
    }
}