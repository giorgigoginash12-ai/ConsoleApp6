using System.Text;
using ConsoleApp6;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var http = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(30)
};

var translator = new Translator(http);

while (true)
{
    Console.Clear();

    Console.WriteLine("===================================");
    Console.WriteLine("      ConsoleApp6 Translator");
    Console.WriteLine("===================================");
    Console.WriteLine("1. Translate");
    Console.WriteLine("2. Detect Language");
    Console.WriteLine("3. List Languages");
    Console.WriteLine("0. Exit");
    Console.Write("\nChoose: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            {
                Console.Write("Text: ");
                var text = Console.ReadLine() ?? "";

                Console.Write("From (en/ka/ru/es): ");
                var from = Console.ReadLine() ?? "en";

                Console.Write("To (en/ka/ru/es): ");
                var to = Console.ReadLine() ?? "ka";

                var result = await translator.TranslateAsync(
                    new TranslationRequest
                    {
                        Text = text,
                        SourceLanguage = from,
                        TargetLanguage = to
                    });

                Console.WriteLine();

                if (result.Success)
                {
                    Console.WriteLine($"Original:   {result.OriginalText}");
                    Console.WriteLine($"Translated: {result.TranslatedText}");
                }
                else
                {
                    Console.WriteLine($"Error: {result.ErrorMessage}");
                }

                break;
            }

        case "2":
            {
                Console.Write("Text: ");
                var text = Console.ReadLine() ?? "";

                var result = await translator.DetectAsync(
                    new DetectLanguageRequest
                    {
                        Text = text
                    });

                Console.WriteLine();

                if (result.Success)
                {
                    Console.WriteLine(
                        $"Language: {result.DetectedLanguageName} ({result.DetectedLanguageCode})");
                }
                else
                {
                    Console.WriteLine($"Error: {result.ErrorMessage}");
                }

                break;
            }

        case "3":
            {
                Console.WriteLine();

                foreach (var lang in Translator.Languages.Values)
                {
                    Console.WriteLine(
                        $"{lang.Flag} [{lang.Code}] {lang.Name} ({lang.NativeName})");
                }

                break;
            }

        case "0":
            return;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Press Enter...");
    Console.ReadLine();
}