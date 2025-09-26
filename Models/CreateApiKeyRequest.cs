namespace SecurityApiKey.Models;

public class CreateApiKeyRequest
{
    public string UserName { get; set; }
    public int SecondsLife { get; set; }
}
