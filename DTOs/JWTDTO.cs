namespace WebAPI.DTOs
{
    public class JWTDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ValidTo { get; set; }
    }
}
