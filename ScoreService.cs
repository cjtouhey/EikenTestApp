using System.Net.Http.Headers;
using System.Net.Http.Json;

public sealed class ScoreService(HttpClient http, FirebaseAuthService auth)
{
    private const string ProjectId = "l4ulogin-d764c";

    public async Task SaveScoreAsync(string testName, int score, int maxScore)
    {
        if (!auth.IsSignedIn || auth.LocalId is null)
            throw new InvalidOperationException("Sign in first.");

        var url = $"https://firestore.googleapis.com/v1/projects/{ProjectId}/databases/(default)/documents/scores";

        var body = new
        {
            fields = new
            {
                userId = new { stringValue = auth.LocalId },
                testName = new { stringValue = testName },
                score = new { integerValue = score.ToString() },
                maxScore = new { integerValue = maxScore.ToString() }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.IdToken);
        request.Content = JsonContent.Create(body);

        var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}