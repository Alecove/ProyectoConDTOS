namespace RestauranteAPI.Dtos
{
    
    public class ComboCreateDto
    {
        
        public int PlatoPrincipalId { get; set; }
        public int EntranteId { get; set; }
        public int BebidaId { get; set; }
        public int PostreId { get; set; }
        
        public string Nombre { get; set; } 
    }
}