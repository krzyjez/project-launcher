using Xunit;

namespace ProjectLauncher.Core.Tests;

public class ProjectFolderRenameTests
{
    [Theory]
    [InlineData("Przedwojenny Tarnów", "przedwojenny-tarnow")]
    [InlineData("przedwojenny-tarnow", "przedwojenny-tarnow")]
    [InlineData("Żółć, łąka i ŚĆIEŻKA", "zolc-laka-i-sciezka")]
    [InlineData("  Brama   do tarnowa  ", "brama-do-tarnowa")]
    [InlineData("C# / .NET", "c-.net")]
    [InlineData("project_launcher 2", "project_launcher-2")]
    [InlineData("Проект", "")]
    public void ToFolderName_builds_ascii_kebab_case(string projectName, string expected)
    {
        Assert.Equal(expected, ProjectFolderRename.ToFolderName(projectName));
    }

    [Theory]
    [InlineData("przedwojenny-tarnow")]
    [InlineData("Przedwojenny Tarnów")]
    public void ValidateFolderName_accepts_valid_names(string folderName)
    {
        Assert.Null(ProjectFolderRename.ValidateFolderName(folderName));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    [InlineData("a:b")]
    [InlineData("nazwa?")]
    [InlineData("..")]
    [InlineData("koniec.")]
    [InlineData("koniec ")]
    public void ValidateFolderName_rejects_invalid_names(string folderName)
    {
        Assert.NotNull(ProjectFolderRename.ValidateFolderName(folderName));
    }

    [Fact]
    public void CheckCanMove_allows_plain_folder()
    {
        using var root = new TempDirectory();
        var source = root.Create("stary");

        Assert.Null(ProjectFolderRename.CheckCanMove(source, Path.Combine(root.Path, "nowy")));
    }

    [Fact]
    public void CheckCanMove_allows_case_only_change()
    {
        using var root = new TempDirectory();
        var source = root.Create("projekt");

        Assert.Null(ProjectFolderRename.CheckCanMove(source, Path.Combine(root.Path, "Projekt")));
    }

    [Fact]
    public void CheckCanMove_rejects_missing_source_and_existing_target()
    {
        using var root = new TempDirectory();
        var source = root.Create("stary");
        var target = root.Create("nowy");

        Assert.NotNull(ProjectFolderRename.CheckCanMove(Path.Combine(root.Path, "brak"), Path.Combine(root.Path, "inny")));
        Assert.NotNull(ProjectFolderRename.CheckCanMove(source, target));
    }

    [Fact]
    public void CheckCanMove_rejects_target_that_is_a_file()
    {
        using var root = new TempDirectory();
        var source = root.Create("stary");
        var target = Path.Combine(root.Path, "nowy");
        File.WriteAllText(target, "plik");

        Assert.NotNull(ProjectFolderRename.CheckCanMove(source, target));
    }

    // Przeniesienie repozytorium z worktree albo samego worktree zerwaloby powiazania zapisane przez Git.
    [Fact]
    public void CheckCanMove_rejects_repository_with_worktrees_and_worktree_itself()
    {
        using var root = new TempDirectory();
        var repository = root.Create("repo");
        Directory.CreateDirectory(Path.Combine(repository, ".git", "worktrees", "fork"));
        var worktree = root.Create("fork");
        File.WriteAllText(Path.Combine(worktree, ".git"), "gitdir: ../repo/.git/worktrees/fork");

        Assert.NotNull(ProjectFolderRename.CheckCanMove(repository, Path.Combine(root.Path, "repo2")));
        Assert.NotNull(ProjectFolderRename.CheckCanMove(worktree, Path.Combine(root.Path, "fork2")));
    }

    [Fact]
    public void CheckCanMove_allows_repository_without_worktrees()
    {
        using var root = new TempDirectory();
        var repository = root.Create("repo");
        Directory.CreateDirectory(Path.Combine(repository, ".git", "worktrees"));

        Assert.Null(ProjectFolderRename.CheckCanMove(repository, Path.Combine(root.Path, "repo2")));
    }

    // Tymczasowy katalog testu, usuwany po tescie.
    private sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "launcher-rename-" + Guid.NewGuid().ToString("N"));

        public TempDirectory() => Directory.CreateDirectory(Path);

        // Tworzy podkatalog i zwraca jego pelna sciezke.
        public string Create(string name) => Directory.CreateDirectory(System.IO.Path.Combine(Path, name)).FullName;

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
