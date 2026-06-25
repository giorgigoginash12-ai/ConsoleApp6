using System.Text.Json;
using System.Text.RegularExpressions;

namespace ConsoleApp6;

public class Translator
{
    // ── Supported Languages ───────────────────────────────────────────────────

    public static readonly Dictionary<string, SupportedLanguage> Languages = new()
    {
        ["en"] = new SupportedLanguage { Code = "en", Name = "English", NativeName = "English", Flag = "🇬🇧" },
        ["ka"] = new SupportedLanguage { Code = "ka", Name = "Georgian", NativeName = "ქართული", Flag = "🇬🇪" },
        ["ru"] = new SupportedLanguage { Code = "ru", Name = "Russian", NativeName = "Русский", Flag = "🇷🇺" },
        ["es"] = new SupportedLanguage { Code = "es", Name = "Spanish", NativeName = "Español", Flag = "🇪🇸" },
    };

    private readonly HttpClient _http;

    public Translator(HttpClient http)
    {
        _http = http;
    }

    // ── Translate Single Text ─────────────────────────────────────────────────

    public async Task<TranslationResult> TranslateAsync(TranslationRequest request)
    {
        var result = new TranslationResult
        {
            OriginalText = request.Text,
            SourceLanguage = request.SourceLanguage,
            TargetLanguage = request.TargetLanguage,
            SourceLanguageName = Languages.TryGetValue(request.SourceLanguage, out var src) ? src.Name : request.SourceLanguage,
            TargetLanguageName = Languages.TryGetValue(request.TargetLanguage, out var tgt) ? tgt.Name : request.TargetLanguage,
        };

        try
        {
            Validate(request);

            // Same language — return as-is
            if (request.SourceLanguage == request.TargetLanguage)
            {
                result.TranslatedText = request.Text;
                result.Success = true;
                return result;
            }

            result.TranslatedText = await CallMyMemoryAsync(request.Text, request.SourceLanguage, request.TargetLanguage);
            result.Success = true;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    private void Validate(TranslationRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request), "Translation request cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(request.Text))
        {
            throw new ArgumentException("Text cannot be null or empty.", nameof(request.Text));
        }

        if (string.IsNullOrWhiteSpace(request.SourceLanguage))
        {
            throw new ArgumentException("Source language cannot be null or empty.", nameof(request.SourceLanguage));
        }

        if (string.IsNullOrWhiteSpace(request.TargetLanguage))
        {
            throw new ArgumentException("Target language cannot be null or empty.", nameof(request.TargetLanguage));
        }
    }

    // ── Translate Batch ───────────────────────────────────────────────────────

    public async Task<BatchTranslationResult> TranslateBatchAsync(BatchTranslationRequest request)
    {
        var results = new List<TranslationResult>();

        foreach (var text in request.Texts)
        {
            var single = new TranslationRequest
            {
                Text = text,
                SourceLanguage = request.SourceLanguage,
                TargetLanguage = request.TargetLanguage,
            };

            results.Add(await TranslateAsync(single));
            await Task.Delay(200); // Respect free API rate limit
        }

        return new BatchTranslationResult
        {
            Results = results,
            TotalCount = results.Count,
            SuccessCount = results.Count(r => r.Success),
        };
    }

    // ── Detect Language ───────────────────────────────────────────────────────

    public async Task<DetectLanguageResult> DetectAsync(DetectLanguageRequest request)
    {
        var result = new DetectLanguageResult();

        try
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                throw new ArgumentException("Text cannot be empty.");

            // Georgian: unique Unicode block U+10D0–U+10FF
            if (Regex.IsMatch(request.Text, @"[\u10D0-\u10FF]"))
            {
                result.DetectedLanguageCode = "ka";
                result.DetectedLanguageName = "Georgian";
                result.Confidence = 0.99;
                result.Success = true;
                return result;
            }

            // Russian: Cyrillic block U+0400–U+04FF
            if (Regex.IsMatch(request.Text, @"[\u0400-\u04FF]"))
            {
                result.DetectedLanguageCode = "ru";
                result.DetectedLanguageName = "Russian";
                result.Confidence = 0.90;
                result.Success = true;
                return result;
            }

            // Fall back to MyMemory API auto-detect
            var code = await DetectViaApiAsync(request.Text);
            Languages.TryGetValue(code, out var lang);

            result.DetectedLanguageCode = code;
            result.DetectedLanguageName = lang?.Name ?? code;
            result.Confidence = 0.80;
            result.Success = true;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    // ── Private Helpers ───────────────────────────────────────────────────────

    private async Task<string> CallMyMemoryAsync(string text, string from, string to)
    {
        var url = $"https://api.mymemory.translated.net/get" +
                  $"?q={Uri.EscapeDataString(text)}&langpair={from}|{to}";

        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var root = doc.RootElement;
        var status = root.GetProperty("responseStatus").GetInt32();

        if (status != 200)
        {
            var msg = root.TryGetProperty("responseDetails", out var d)
                ? d.GetString() ?? "Unknown error"
                : "MyMemory API error.";
            throw new Exception($"API error {status}: {msg}");
        }

        return root
            .GetProperty("responseData")
            .GetProperty("translatedText")
            .GetString() ?? string.Empty;
    }

    private async Task<string> DetectViaApiAsync(string text)
    {
        text = text.ToLower();

        // English
        if (Regex.IsMatch(text, @"^[a-z0-9\s.,!?'"":;()-]+$"))
            return "en";

        // Georgian
        if (Regex.IsMatch(text, @"[\u10D0-\u10FF]"))
            return "ka";

        // Russian
        if (Regex.IsMatch(text, @"[\u0400-\u04FF]"))
            return "ru";

        // Spanish common letters
        if (text.Contains('ñ') || text.Contains('á') ||
            text.Contains('é') || text.Contains('í') ||
            text.Contains('ó') || text.Contains('ú'))
            return "es";

        return "en";
    }
}