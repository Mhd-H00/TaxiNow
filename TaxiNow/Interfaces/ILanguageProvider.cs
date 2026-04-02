using TaxiNow.Enums;

namespace TaxiNow.Interfaces
{
    public interface ILanguageProvider
    {
        string GetText(string key);
        void SetLanguage (Language language);
        Language CurrentLanguage { get; }
    }
}