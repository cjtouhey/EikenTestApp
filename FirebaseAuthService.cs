using System.Net.Http.Json;
using System.Text.Json.Serialization;

public sealed class FirebaseAuthService(HttpClient http)
{
    private const string ApiKey = "AIzaSyAa9J3mYchiRjaEzLgTil9qxTiskcABtEg";

    public string? IdToken { get; private set; }
    public string? LocalId { get; private set; } // Firebase uid
    public bool IsSignedIn => !string.IsNullOrEmpty(IdToken);

    public async Task SignInAsync(string email, string password)
    {
        var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={ApiKey}";
        var payload = new { email, password, returnSecureToken = true };

        var response = await http.PostAsJsonAsync(url, payload);
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<SignInResponse>()
                   ?? throw new InvalidOperationException("Empty auth response.");

        IdToken = auth.IdToken;
        LocalId = auth.LocalId;
    }

    public void SignOut()
    {
        IdToken = null;
        LocalId = null;
    }

    private sealed record SignInResponse(
        [property: JsonPropertyName("idToken")] string IdToken,
        [property: JsonPropertyName("localId")] string LocalId
    );
}