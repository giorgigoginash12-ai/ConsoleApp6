namespace ConsoleApp6;

// ── Supported Language ────────────────────────────────────────────────────────

public class SupportedLanguage
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NativeName { get; set; } = string.Empty;
    public string Flag { get; set; } = string.Empty;
}

// ── Translation ───────────────────────────────────────────────────────────────

public class TranslationRequest
{
    public string Text { get; set; } = string.Empty;
    public string SourceLanguage { get; set; } = "en";
    public string TargetLanguage { get; set; } = "ka";
}

public class TranslationResult
{
    public string OriginalText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    public string SourceLanguage { get; set; } = string.Empty;
    public string TargetLanguage { get; set; } = string.Empty;
    public string SourceLanguageName { get; set; } = string.Empty;
    public string TargetLanguageName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

// ── Batch Translation ─────────────────────────────────────────────────────────

public class BatchTranslationRequest
{
    public List<string> Texts { get; set; } = new();
    public string SourceLanguage { get; set; } = "en";
    public string TargetLanguage { get; set; } = "ka";
}

public class BatchTranslationResult
{
    public List<TranslationResult> Results { get; set; } = new();
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
}

// ── Language Detection ────────────────────────────────────────────────────────

public class DetectLanguageRequest
{
    public string Text { get; set; } = string.Empty;
}

public class DetectLanguageResult
{
    public string DetectedLanguageCode { get; set; } = string.Empty;
    public string DetectedLanguageName { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}