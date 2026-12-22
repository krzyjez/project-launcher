using System.Windows;
using System.Windows.Media;
using ProjectLauncher.Core;

namespace ProjectLauncher.Wpf;

public partial class EditDescriptionWindow : Window
{
    private string selectedColor = "#FF6B1A";

    // Pole katalogu podaza za nazwa tylko wtedy, gdy byly dotad zgodne; inaczej zmiana nazwy nie rusza katalogu.
    private bool _folderFollowsName;

    public EditDescriptionWindow(ProjectItem project)
        : this(project, isNewProject: false)
    {
    }

    public EditDescriptionWindow(ProjectItem project, bool isNewProject)
    {
        InitializeComponent();
        Title = isNewProject ? "Dodaj projekt" : "Edytuj projekt";
        NameBox.Text = project.Name;
        selectedColor = NormalizeExistingColor(project.Color);
        AgentNamesBox.Text = string.Join(", ", project.AgentNames);
        TagsBox.Text = string.Join(", ", project.Tags);
        DescriptionBox.Text = project.Description;
        UpdateColorPreview();
        _InitFolder(project, isNewProject);

        if (isNewProject)
        {
            NameBox.Focus();
            NameBox.SelectAll();
        }
        else
        {
            DescriptionBox.Focus();
            DescriptionBox.CaretIndex = DescriptionBox.Text.Length;
        }
    }

    public string ProjectName => NameBox.Text.Trim();

    public string ProjectColor => selectedColor;

    public List<string> AgentNames => AgentNamesBox.Text
        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    public List<string> Tags => TagsBox.Text
        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    public string DescriptionText => DescriptionBox.Text.Trim();

    /// <summary>Nowa nazwa katalogu projektu; null, gdy katalogu nie mozna tu zmieniac (nowy projekt albo katalog nie istnieje)</summary>
    public string? FolderName => FolderPanel.Visibility == Visibility.Visible && FolderBox.IsEnabled ? FolderBox.Text.Trim() : null;

    // Pokazuje pole katalogu tylko przy edycji istniejacego katalogu; przy dodawaniu katalog wybiera sie osobno.
    private void _InitFolder(ProjectItem project, bool isNewProject)
    {
        if (isNewProject)
        {
            FolderPanel.Visibility = Visibility.Collapsed;
            return;
        }

        var path = project.Path.TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar);
        var parent = System.IO.Path.GetDirectoryName(path);
        FolderBox.Text = System.IO.Path.GetFileName(path);

        if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(FolderBox.Text) || !System.IO.Directory.Exists(path))
        {
            FolderBox.IsEnabled = false;
            FolderHint.Text = "Katalog nie istnieje, wiec nie mozna zmienic jego nazwy.";
            return;
        }

        FolderHint.Text = $"W katalogu {parent}. Zmiana nazwy przeniesie katalog po potwierdzeniu.";
    }

    private void _NameBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        // Nazwa bez liter i cyfr ASCII (np. sama cyrylica) daje pusty katalog; wtedy pole zostaje bez zmian.
        if (_folderFollowsName && FolderBox.IsEnabled && ProjectFolderRename.ToFolderName(ProjectName) is { Length: > 0 } folderName)
            FolderBox.Text = folderName;
    }

    // Reczna zmiana katalogu na niezgodny z nazwa wylacza podazanie; powrot do zgodnego je przywraca.
    private void _FolderBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        _folderFollowsName = FolderBox.Text.Trim() == ProjectFolderRename.ToFolderName(ProjectName);
    }

    private void ColorPickerButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new ColorPickerWindow(ProjectColor)
        {
            Owner = this
        };

        if (picker.ShowDialog() == true)
        {
            selectedColor = picker.SelectedColor;
            UpdateColorPreview();
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ProjectName))
        {
            MessageBox.Show(this, "Nazwa projektu nie moze byc pusta.", "Projekty", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!IsValidColor(ProjectColor))
        {
            MessageBox.Show(this, "Kolor musi miec format #RRGGBB.", "Projekty", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (FolderName is { } folderName && ProjectFolderRename.ValidateFolderName(folderName) is { } folderError)
        {
            MessageBox.Show(this, folderError, "Projekty", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void UpdateColorPreview()
    {
        ColorPreview.Background = IsValidColor(ProjectColor)
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString(ProjectColor))
            : new SolidColorBrush(Color.FromRgb(60, 62, 72));
    }

    private static bool IsValidColor(string value)
    {
        try
        {
            _ = (Color)ColorConverter.ConvertFromString(value);
            return value.Length == 7 && value.StartsWith('#');
        }
        catch
        {
            return false;
        }
    }

    private static string NormalizeColor(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "#FF6B1A";
        }

        return value.StartsWith('#') ? value.ToUpperInvariant() : $"#{value.ToUpperInvariant()}";
    }

    private static string NormalizeExistingColor(string value)
    {
        var normalized = NormalizeColor(value);
        return IsValidColor(normalized) ? normalized : "#FF6B1A";
    }
}
