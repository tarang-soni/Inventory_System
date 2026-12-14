using System.Resources;
using System.Globalization;

namespace Inventory_System.Helpers
{
    public class LocalizedStrings : ObservableObject
    {
        public static LocalizedStrings Instance { get; } = new LocalizedStrings();

        private readonly ResourceManager resourceManager =
            new ResourceManager("Inventory_System.Resources.Strings", typeof(MainWindow).Assembly);

        private CultureInfo culture = new CultureInfo("en");

        private LocalizedStrings() { }

        public string this[string key]
        {
            get
            {
                string? text = resourceManager.GetString(key, culture);
                return text != null ? text : key;

            }
        }
        public void SetLanguage(string cultureName)
        {
            
            culture = new CultureInfo(cultureName);
            OnPropertyChanged("Item[]");
        }
    }
}
