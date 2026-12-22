using System.Globalization;
using System.Text;

namespace ProjectLauncher.Core;

/// <summary>Zmiana nazwy katalogu projektu razem z nazwa projektu: propozycja nazwy, walidacja i przeniesienie</summary>
public static class ProjectFolderRename
{
    /// <summary>Proponuje nazwe katalogu z nazwy projektu: male litery, myslniki zamiast spacji, bez polskich znakow</summary>
    public static string ToFolderName(string projectName)
    {
        // Normalizacja FormD rozbija wiekszosc liter z ogonkami na litere i znak diakrytyczny; l z kreska trzeba zamienic recznie.
        var decomposed = projectName.Trim().ToLowerInvariant().Replace('ł', 'l').Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(character) || character is '_' or '.')
                builder.Append(character);
            else if (builder.Length > 0 && builder[^1] != '-')
                builder.Append('-');
        }

        return builder.ToString().Trim('-', '.');
    }

    /// <summary>Sprawdza, czy tekst nadaje sie na nazwe katalogu w Windows; zwraca opis problemu albo null</summary>
    public static string? ValidateFolderName(string folderName)
    {
        if (string.IsNullOrWhiteSpace(folderName))
            return "Nazwa katalogu nie moze byc pusta.";

        if (folderName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || folderName.Contains('/') || folderName.Contains('\\'))
            return "Nazwa katalogu zawiera niedozwolone znaki.";

        if (folderName is "." or ".." || folderName.EndsWith('.') || folderName.EndsWith(' ') || folderName.StartsWith(' '))
            return "Nazwa katalogu nie moze zaczynac sie spacja ani konczyc kropka lub spacja.";

        return null;
    }

    /// <summary>Sprawdza, czy katalog projektu mozna bezpiecznie przeniesc; zwraca opis przeszkody albo null</summary>
    public static string? CheckCanMove(string sourcePath, string targetPath)
    {
        if (!Directory.Exists(sourcePath))
            return $"Katalog projektu nie istnieje:\n{sourcePath}";

        // Zmiana samej wielkosci liter wskazuje w Windows ten sam katalog, wiec "juz istnieje" nie jest wtedy przeszkoda.
        var caseOnly = string.Equals(sourcePath, targetPath, StringComparison.OrdinalIgnoreCase);
        if (!caseOnly && (Directory.Exists(targetPath) || File.Exists(targetPath)))
            return $"Katalog docelowy juz istnieje:\n{targetPath}";

        // Dodatkowe worktree zapisuja bezwzgledna sciezke repozytorium, a worktree zapisuje sciezke do repozytorium glownego;
        // przeniesienie zerwaloby te powiazania.
        var gitPath = Path.Combine(sourcePath, ".git");
        if (File.Exists(gitPath))
            return "Ten katalog jest dodatkowym worktree innego repozytorium, wiec jego przeniesienie zerwaloby powiazanie z repozytorium.";

        var worktreesPath = Path.Combine(gitPath, "worktrees");
        if (Directory.Exists(worktreesPath) && Directory.EnumerateDirectories(worktreesPath).Any())
            return "Repozytorium ma dodatkowe worktree, ktore przestalyby dzialac po przeniesieniu katalogu.\n\nZakoncz je (np. branch finish) albo usun nieaktualne wpisy przez git worktree prune.";

        return null;
    }
}
