namespace IChingApp.ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public string AppName => "І Цзін — Книга Змін";
        public string Version => "Версія 1.0.0";
        public string Description => "Цифровий оракул на основі стародавньої китайської «Книги Змін». Програма імітує класичний ритуал ворожіння на монетах: шість кидків формують гексаграму — один із 64 символів, кожен з яких несе філософське тлумачення поточної ситуації.";
        public string HowToUse => "1. Перейдіть на сторінку «Оракул».\n2. Сформулюйте своє запитання у полі введення.\n3. Натисніть «Кинути монети».\n4. Програма визначить гексаграму та надасть тлумачення.\n5. Всі ворожіння зберігаються в розділі «Історія».";
        public string TechInfo => "Технологія: WPF (.NET 8), C#, XAML\nАрхітектура: MVVM\nПатерни: Command, INotifyPropertyChanged, RelayCommand";
    }
}