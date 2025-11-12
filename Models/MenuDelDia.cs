using System.Text.Json.Serialization; // Para poder usar jsonIgnore y jsonpropertyname para el formateo de fecha

namespace RestauranteAPI.Models
{
    public class MenuDelDia
    {
        public int Id { get; set; }


        //formateamos la fecha para que se vea bien en el json
        [JsonIgnore]
        public DateTime Fecha { get; set; }

        [JsonPropertyName("fecha")]
        public string FechaFormateada => Fecha.ToString("yyyy-MM-dd");

        public PlatoPrincipal PlatoPrincipal { get; set; }
        public Bebida Bebida { get; set; }
        public Postre Postre { get; set; }
        public double PrecioTotal { get; set; }
    }
}