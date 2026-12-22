using System.Text.RegularExpressions;

namespace ProjectLauncher.Core;

/// <summary>Katalog stanu Claude Code dla projektu (pamiec i sesje w %USERPROFILE%\.claude\projects) i jego przenoszenie po zmianie katalogu projektu</summary>
public static class ClaudeProjectState
{
    /// <summary>Domyslny katalog stanow projektow Claude Code; CLAUDE_CONFIG_DIR zastepuje %USERPROFILE%\.claude</summary>
    public static string GetProjectsRoot()
    {
        var configDir = Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR");
        if (string.IsNullOrWhiteSpace(configDir))
            configDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");

        return Path.Combine(configDir, "projects");
    }

    /// <summary>Nazwa katalogu stanu, ktora Claude Code tworzy ze sciezki projektu: kazdy znak poza litera i cyfra ASCII zamienia na myslnik</summary>
    public static string ToStateFolderName(string projectPath)
    {
        var trimmed = projectPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return Regex.Replace(trimmed, "[^A-Za-z0-9]", "-");
    }

    /// <summary>Przenosi stan Claude Code ze starej sciezki projektu na nowa; zwraca pliki, ktore zostaly w starym katalogu, bo nowy ma ich odpowiedniki</summary>
    public static IReadOnlyList<string> Move(string oldProjectPath, string newProjectPath, string projectsRoot)
    {
        var source = Path.Combine(projectsRoot, ToStateFolderName(oldProjectPath));
        var target = Path.Combine(projectsRoot, ToStateFolderName(newProjectPath));
        if (!Directory.Exists(source) || string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
            return [];

        if (!Directory.Exists(target))
        {
            Directory.Move(source, target);
            return [];
        }

        // Sesja w nowym katalogu mogla juz utworzyc stan; scalamy, nie nadpisujac jej plikow.
        var leftovers = new List<string>();
        _MergeInto(source, target, leftovers);
        return leftovers;
    }

    /// <summary>Czy dla sciezki projektu istnieje stan Claude Code</summary>
    public static bool Exists(string projectPath, string projectsRoot)
    {
        return Directory.Exists(Path.Combine(projectsRoot, ToStateFolderName(projectPath)));
    }

    // Przenosi pliki brakujace w celu, a konfliktowe zostawia w zrodle; puste katalogi zrodla usuwa.
    private static void _MergeInto(string source, string target, List<string> leftovers)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
        {
            var targetFile = Path.Combine(target, Path.GetFileName(file));
            if (File.Exists(targetFile) || Directory.Exists(targetFile))
                leftovers.Add(file);
            else
                File.Move(file, targetFile);
        }

        foreach (var directory in Directory.GetDirectories(source))
            _MergeInto(directory, Path.Combine(target, Path.GetFileName(directory)), leftovers);

        if (!Directory.EnumerateFileSystemEntries(source).Any())
            Directory.Delete(source);
    }
}
