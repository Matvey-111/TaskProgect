namespace UserService.Servises
{
    public class JwtOptions
    {
        public string SecretKey { get; set; }
        public int ExpiryHours { get; set; } 
        public string Audience { get; set; }
        public string Issure { get; set; }
    }
}