namespace SmartQueue.API.Configuration;

public class JwtSettings
{
    public string Secret { get; set; } = "";
    public long ExpirationMs { get; set; }
}