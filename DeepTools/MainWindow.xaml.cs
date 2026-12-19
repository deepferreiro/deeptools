using System.Windows;
using System.Windows.Controls;

namespace DeepTools;

public partial class MainWindow : Window
{
    private sealed record DemoPlayer(int Id, string Nickname, int Level, string Faction, string Status);

    private readonly List<DemoPlayer> _demoPlayers =
    [
        new(1, "Demo_Player", 5, "Полиция", "Тестовая запись"),
        new(25, "Example_Admin", 12, "Администрация", "Тестовая запись"),
        new(104, "Test_User", 3, "Без фракции", "Тестовая запись")
    ];

    public MainWindow() => InitializeComponent();

    private void ShowPage(UIElement page)
    {
        HomePage.Visibility = Visibility.Collapsed;
        ReconPage.Visibility = Visibility.Collapsed;
        PlaceholderPage.Visibility = Visibility.Collapsed;
        page.Visibility = Visibility.Visible;
    }

    private void Home_Click(object sender, RoutedEventArgs e) => ShowPage(HomePage);
    private void Recon_Click(object sender, RoutedEventArgs e) => ShowPage(ReconPage);

    private void OpenPlaceholder(string title)
    {
        PlaceholderTitle.Text = title;
        ShowPage(PlaceholderPage);
    }

    private void Players_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Чекер игроков");
    private void Admins_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Чекер администрации");
    private void Binder_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Биндер");
    private void Teleport_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Телепорты");
    private void Reference_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Справочник");
    private void Forms_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Формы");
    private void Settings_Click(object sender, RoutedEventArgs e) => OpenPlaceholder("Настройки");

    private void SearchPlayer_Click(object sender, RoutedEventArgs e)
    {
        var query = PlayerSearchBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            SearchStatusText.Text = "Введите ID или никнейм для поиска.";
            return;
        }

        DemoPlayer? player = int.TryParse(query, out var id)
            ? _demoPlayers.FirstOrDefault(p => p.Id == id)
            : _demoPlayers.FirstOrDefault(p => p.Nickname.Equals(query, StringComparison.OrdinalIgnoreCase));

        if (player is null)
        {
            PlayerNameText.Text = "Игрок не найден";
            PlayerIdText.Text = PlayerLevelText.Text = PlayerFactionText.Text = PlayerStatusText.Text = "—";
            SearchStatusText.Text = "В тестовой базе совпадений нет. Данные реального сервера пока не подключены.";
            return;
        }

        PlayerNameText.Text = player.Nickname;
        PlayerIdText.Text = player.Id.ToString();
        PlayerLevelText.Text = player.Level.ToString();
        PlayerFactionText.Text = player.Faction;
        PlayerStatusText.Text = player.Status;
        SearchStatusText.Text = "Найдена демонстрационная запись. Это не данные реального игрока Radmir RP.";
    }
}
