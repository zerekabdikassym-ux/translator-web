
namespace Translator.Shared.Models
{
    public class TranslationRequestDto
    {
        public string Q { get; set; } = "";
        public string Source { get; set; } = "auto";
        public string Target { get; set; } = "en";
        public string Format { get; set; } = "text";
    }

    public class TranslationResponseDto
    {
        public string TranslatedText { get; set; } = "";
    }
}
