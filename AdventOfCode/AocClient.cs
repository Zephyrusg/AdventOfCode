using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AdventOfCode;

internal enum SubmissionStatus { Correct, Incorrect, TooLow, TooHigh, Cooldown, AlreadySolved, WrongLevel, Unauthorized, Unknown }
internal enum AnswerCheckStatus { Unsolved, AlreadySolved, NewlySolved }
internal record SubmissionResult(SubmissionStatus Status, string Message, TimeSpan? Cooldown = null);
internal class AnswerEntry
{
    public int Year { get; set; }
    public int Day { get; set; }
    public int Part { get; set; }
    public string? Accepted { get; set; }
    public List<string> Rejected { get; set; } = new();
    public SubmissionStatus? Status { get; set; }
}
internal class AnswerCache
{
    public string SessionHash { get; set; } = "";
    public List<AnswerEntry> Answers { get; set; } = new();
    public DateTimeOffset? CooldownUntilUtc { get; set; }
}

internal sealed class AocClient
{
    readonly HttpMessageHandler? messageHandler;
    readonly string root;
    readonly string session;
    readonly AnswerCache cache;
    readonly bool cacheReadable = true;
    string CachePath => Path.Combine(root, "Answers.json");

    public AocClient() : this(FindProjectDirectory()) { }

    internal AocClient(string projectDirectory, HttpMessageHandler? handler = null)
    {
        root = projectDirectory;
        messageHandler = handler;
        session = File.Exists(Path.Combine(root, "Cookie.txt")) ? File.ReadAllText(Path.Combine(root, "Cookie.txt")).Trim() : "";
        var sessionField = Regex.Match(session, @"(?:^|[;\s])session=([^;\s]+)", RegexOptions.IgnoreCase);
        if (sessionField.Success) session = sessionField.Groups[1].Value;
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(session)));
        cache = new AnswerCache { SessionHash = hash };
        if (File.Exists(CachePath))
        {
            try
            {
                var saved = JsonSerializer.Deserialize<AnswerCache>(File.ReadAllText(CachePath));
                if (saved == null || saved.Answers == null) throw new JsonException();
                if (saved.SessionHash == hash) cache = saved;
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                cacheReadable = false;
                Write("Answers.json could not be read. Submissions are disabled until it is repaired or removed.", ConsoleColor.Yellow);
            }
        }
    }

    static string FindProjectDirectory()
    {
        foreach (string start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
            for (var directory = new DirectoryInfo(start); directory != null; directory = directory.Parent)
                if (File.Exists(Path.Combine(directory.FullName, "AdventOfCode.csproj"))) return directory.FullName;
        throw new IOException("Cannot locate the source project directory (AdventOfCode.csproj).");
    }

    HttpClient CreateHttpClient()
    {
        if (string.IsNullOrWhiteSpace(session)) throw new InvalidOperationException("Cookie.txt is missing or empty. Add a valid session cookie to use online features.");
        var cookies = new CookieContainer();
        try { cookies.Add(new Uri("https://adventofcode.com"), new Cookie("session", session)); }
        catch (CookieException) { throw new InvalidOperationException("Cookie.txt must contain only the session cookie value."); }
        var client = new HttpClient(messageHandler ?? new HttpClientHandler { CookieContainer = cookies, AllowAutoRedirect = false })
        { BaseAddress = new Uri("https://adventofcode.com/"), Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AdventOfCodeRunner/1.0 (+https://github.com/Zephyrusg/AdventOfCode)");
        return client;
    }

    static void Validate(HttpResponseMessage response, string body)
    {
        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ||
            (int)response.StatusCode is >= 300 and < 400 || body.Contains("Please log in", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Authentication failed. Update Cookie.txt with a valid session.");
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException($"Advent of Code returned HTTP {(int)response.StatusCode}.");
    }

    public async Task DownloadInputAsync(int year, int day)
    {
        string path = Path.Combine(root, year.ToString(), "Input", $"inputDay{day}.txt");
        using var client = CreateHttpClient();
        using var response = await client.GetAsync($"{year}/day/{day}/input");
        string body = await response.Content.ReadAsStringAsync();
        Validate(response, body);
        if (response.Content.Headers.ContentType?.MediaType != "text/plain" || string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException("The server did not return valid puzzle input.");
        // AoC ends every input with a newline; drop just that one so files match the hand-saved inputs.
        if (body.EndsWith('\n')) body = body.EndsWith("\r\n") ? body[..^2] : body[..^1];
        string directory = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(directory);
        string temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
        try
        {
            using (var file = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write))
                await file.WriteAsync(Encoding.UTF8.GetBytes(body));
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
        Write($"Input saved to {path}", ConsoleColor.Green);
    }

    AnswerEntry Entry(int year, int day, int part)
    {
        var entry = cache.Answers.Find(a => a.Year == year && a.Day == day && a.Part == part);
        if (entry == null) { entry = new AnswerEntry { Year = year, Day = day, Part = part }; cache.Answers.Add(entry); }
        return entry;
    }
    void Save()
    {
        if (!cacheReadable) throw new InvalidOperationException("Cannot safely update the answer cache.");
        File.WriteAllText(CachePath + ".tmp", JsonSerializer.Serialize(cache, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(CachePath + ".tmp", CachePath, true);
    }
    public void CheckLocal(int year, int day, string[] answers, int? selectedPart = null)
    {
        for (int part = selectedPart ?? 1; part <= (selectedPart ?? 2); part++)
        {
            string? accepted = Entry(year, day, part).Accepted;
            if (accepted != null) Compare(part, answers[part - 1], accepted, "Local cache");
        }
    }
    static void Compare(int part, string answer, string accepted, string source) =>
        Write($"Part {part}: {source} - answer {(answer == accepted ? "matches" : "does not match") }.", answer == accepted ? ConsoleColor.Green : ConsoleColor.Red);

    async Task<Dictionary<int, string>> GetAnswers(HttpClient client, int year, int day)
    {
        using var response = await client.GetAsync($"{year}/day/{day}");
        string html = await response.Content.ReadAsStringAsync();
        Validate(response, html);
        if (!html.Contains("/auth/logout") || !html.Contains("<article"))
            throw new InvalidOperationException("The authenticated puzzle status could not be verified.");
        var answers = ParseAnswers(html);
        foreach (var answer in answers) { var entry = Entry(year, day, answer.Key); entry.Accepted = answer.Value; entry.Status = SubmissionStatus.Correct; }
        Save();
        return answers;
    }
    internal static Dictionary<int, string> ParseAnswers(string html)
    {
        var result = new Dictionary<int, string>();
        foreach (Match match in Regex.Matches(html, @"Your puzzle answer was\s*<code>(.*?)</code>", RegexOptions.Singleline))
            result[result.Count + 1] = PlainText(match.Groups[1].Value);
        // Day 25 awards its final star without a second submitted answer.
        if (html.Contains("Both parts of this puzzle are complete") && result.Count < 2) result[2] = "";
        return result;
    }

    public async Task<AnswerCheckStatus> CheckAnswersAsync(int year, int day, string[] answers, int? selectedPart = null)
    {
        var solved = cache.Answers
            .Where(a => a.Year == year && a.Day == day && a.Part >= 1 && a.Part <= 2 && a.Accepted != null)
            .ToDictionary(a => a.Part, a => a.Accepted!);
        var cachedParts = solved.Keys.ToHashSet();
        CheckLocal(year, day, answers, selectedPart);
        if (selectedPart.HasValue ? solved.ContainsKey(selectedPart.Value) : solved.Count == 2) return AnswerCheckStatus.AlreadySolved;

        using var client = CreateHttpClient();
        foreach (var answer in await GetAnswers(client, year, day)) solved[answer.Key] = answer.Value;
        for (int part = selectedPart ?? 1; part <= (selectedPart ?? 2); part++)
        {
            var entry = Entry(year, day, part);
            if (solved.TryGetValue(part, out string? accepted))
            {
                if (!cachedParts.Contains(part)) Compare(part, answers[part - 1], accepted, "Already solved");
                continue;
            }
            Write($"Part {part}: Not yet solved.", ConsoleColor.Cyan);
            if (part == 2 && !solved.ContainsKey(1)) { Write("Part 1 must be accepted before submitting Part 2.", ConsoleColor.Yellow); break; }
            if (!cacheReadable) return AnswerCheckStatus.Unsolved;
            if (entry.Rejected.Contains(answers[part - 1])) { Write("This answer was previously rejected; submission blocked.", ConsoleColor.Yellow); continue; }
            if (entry.Accepted != null) { Write("This part is already accepted in the local cache; submission blocked.", ConsoleColor.Yellow); continue; }
            if (cache.CooldownUntilUtc == DateTimeOffset.MaxValue) { Write("A previous request has an unknown outcome or wait duration. Verify the puzzle status and repair the cooldown in Answers.json before submitting again.", ConsoleColor.Yellow); return AnswerCheckStatus.Unsolved; }
            if (cache.CooldownUntilUtc > DateTimeOffset.UtcNow) { Write($"Submissions blocked until {cache.CooldownUntilUtc:u} (UTC).", ConsoleColor.Yellow); return AnswerCheckStatus.Unsolved; }
            if (string.IsNullOrWhiteSpace(answers[part - 1])) continue;
            if (!Confirm($"Submit Part {part} answer ({answers[part - 1]})? [y/N]: ")) continue;
            // Persist an indefinite guard before sending: an interrupted/ambiguous request must not be retried accidentally.
            cache.CooldownUntilUtc = DateTimeOffset.MaxValue;
            Save();
            using var response = await client.PostAsync($"{year}/day/{day}/answer", new FormUrlEncodedContent(new Dictionary<string, string> { ["level"] = part.ToString(), ["answer"] = answers[part - 1] }));
            string html = await response.Content.ReadAsStringAsync();
            var result = ParseSubmission(html);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden || (int)response.StatusCode is >= 300 and < 400)
                result = new SubmissionResult(SubmissionStatus.Unauthorized, PlainText(html).Length > 0 ? PlainText(html) : "Authentication failed. Update Cookie.txt.");
            else if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.TooManyRequests)
                result = new SubmissionResult(SubmissionStatus.Unknown, result.Message);
            entry.Status = result.Status;
            if (result.Status == SubmissionStatus.Correct) entry.Accepted = answers[part - 1];
            if (result.Status is SubmissionStatus.Incorrect or SubmissionStatus.TooLow or SubmissionStatus.TooHigh) entry.Rejected.Add(answers[part - 1]);
            cache.CooldownUntilUtc = result.Cooldown.HasValue ? DateTimeOffset.UtcNow + result.Cooldown.Value :
                result.Status is SubmissionStatus.Cooldown or SubmissionStatus.Unknown ? DateTimeOffset.MaxValue : null;
            Save();
            Write(result.Message, result.Status == SubmissionStatus.Correct ? ConsoleColor.Green : result.Status is SubmissionStatus.Incorrect or SubmissionStatus.TooLow or SubmissionStatus.TooHigh ? ConsoleColor.Red : ConsoleColor.Yellow);
            if (result.Status == SubmissionStatus.Correct)
            {
                solved[part] = answers[part - 1];
                if (selectedPart == part) return AnswerCheckStatus.NewlySolved;
                if (part == 1) solved = await GetAnswers(client, year, day);
            }
            else if (result.Status == SubmissionStatus.AlreadySolved)
                solved = await GetAnswers(client, year, day);
            else return AnswerCheckStatus.Unsolved;
        }
        return (selectedPart.HasValue ? solved.ContainsKey(selectedPart.Value) : solved.Count == 2)
            ? AnswerCheckStatus.AlreadySolved : AnswerCheckStatus.Unsolved;
    }

    internal static string PlainText(string html) => WebUtility.HtmlDecode(Regex.Replace(Regex.Replace(html, @"</p>|<br\s*/?>", "\n", RegexOptions.IgnoreCase), "<[^>]+>", "")).Trim();
    internal static SubmissionResult ParseSubmission(string html)
    {
        var article = Regex.Match(html, @"<article\b[^>]*>(.*?)</article>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        string message = PlainText(article.Success ? article.Groups[1].Value : html);
        string text = message.ToLowerInvariant();
        SubmissionStatus status = text.Contains("please log in") || text.Contains("log in to") ? SubmissionStatus.Unauthorized :
            text.Contains("that's the right answer") ? SubmissionStatus.Correct :
            text.Contains("too low") ? SubmissionStatus.TooLow : text.Contains("too high") ? SubmissionStatus.TooHigh :
            text.Contains("that's not the right answer") ? SubmissionStatus.Incorrect :
            text.Contains("too recently") || text.Contains("left to wait") ? SubmissionStatus.Cooldown :
            text.Contains("already complete") || text.Contains("already solved") ? SubmissionStatus.AlreadySolved :
            text.Contains("right level") ? SubmissionStatus.WrongLevel : SubmissionStatus.Unknown;
        TimeSpan? cooldown = null;
        var duration = Regex.Match(text, @"(?:(\d+)h\s*)?(?:(\d+)m\s*)?(\d+)s\b");
        if (duration.Success) cooldown = TimeSpan.FromSeconds(Number(duration.Groups[1]) * 3600 + Number(duration.Groups[2]) * 60 + Number(duration.Groups[3]));
        else
        {
            var words = Regex.Match(text, @"(?:wait|have)\s+(?:(\d+)|one|a)\s+(second|minute|hour)");
            if (words.Success) cooldown = TimeSpan.FromSeconds((words.Groups[1].Success ? int.Parse(words.Groups[1].Value) : 1) * (words.Groups[2].Value == "hour" ? 3600 : words.Groups[2].Value == "minute" ? 60 : 1));
        }
        return new SubmissionResult(status, message, cooldown);
    }
    static int Number(Group group) => group.Success ? int.Parse(group.Value) : 0;
    internal static bool Confirm(string prompt) { Console.Write(prompt); return string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase); }
    internal static void Write(string message, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        try { Console.ForegroundColor = color; Console.WriteLine(message); }
        finally { Console.ForegroundColor = previous; }
    }
}




