using Xunit;

namespace ProjectLauncher.Core.Tests;

public class ClaudeProjectStateTests
{
    // Przyklady wziete z istniejacych katalogow w %USERPROFILE%\.claude\projects.
    [Theory]
    [InlineData(@"p:\project-launcher", "p--project-launcher")]
    [InlineData(@"P:\daydesk\.nogit", "P--daydesk--nogit")]
    [InlineData(@"G:\Mój dysk\Exocortex", "G--M-j-dysk-Exocortex")]
    [InlineData(@"P:\przedwojenny-tarnow\", "P--przedwojenny-tarnow")]
    public void ToStateFolderName_replaces_non_alphanumeric_characters(string projectPath, string expected)
    {
        Assert.Equal(expected, ClaudeProjectState.ToStateFolderName(projectPath));
    }

    [Fact]
    public void Move_renames_state_folder_when_target_is_missing()
    {
        using var root = new TempDirectory();
        var source = Directory.CreateDirectory(Path.Combine(root.Path, "P--stary", "memory")).Parent!.FullName;
        File.WriteAllText(Path.Combine(source, "memory", "MEMORY.md"), "pamiec");

        var leftovers = ClaudeProjectState.Move(@"P:\stary", @"P:\nowy", root.Path);

        Assert.Empty(leftovers);
        Assert.False(Directory.Exists(source));
        Assert.Equal("pamiec", File.ReadAllText(Path.Combine(root.Path, "P--nowy", "memory", "MEMORY.md")));
    }

    // Gdy nowa sciezka ma juz stan, jej pliki wygrywaja, a konfliktowe pliki starego stanu zostaja na miejscu.
    [Fact]
    public void Move_merges_without_overwriting_existing_target_files()
    {
        using var root = new TempDirectory();
        var source = Directory.CreateDirectory(Path.Combine(root.Path, "P--stary", "memory")).Parent!.FullName;
        File.WriteAllText(Path.Combine(source, "sesja-a.jsonl"), "a");
        File.WriteAllText(Path.Combine(source, "memory", "MEMORY.md"), "stara");
        File.WriteAllText(Path.Combine(source, "memory", "tylko-stara.md"), "x");
        var target = Directory.CreateDirectory(Path.Combine(root.Path, "P--nowy", "memory")).Parent!.FullName;
        File.WriteAllText(Path.Combine(target, "memory", "MEMORY.md"), "nowa");

        var leftovers = ClaudeProjectState.Move(@"P:\stary", @"P:\nowy", root.Path);

        Assert.Equal([Path.Combine(source, "memory", "MEMORY.md")], leftovers);
        Assert.Equal("a", File.ReadAllText(Path.Combine(target, "sesja-a.jsonl")));
        Assert.Equal("x", File.ReadAllText(Path.Combine(target, "memory", "tylko-stara.md")));
        Assert.Equal("nowa", File.ReadAllText(Path.Combine(target, "memory", "MEMORY.md")));
        Assert.False(File.Exists(Path.Combine(source, "sesja-a.jsonl")));
    }

    [Fact]
    public void Move_does_nothing_without_old_state()
    {
        using var root = new TempDirectory();

        Assert.Empty(ClaudeProjectState.Move(@"P:\stary", @"P:\nowy", root.Path));
        Assert.False(Directory.Exists(Path.Combine(root.Path, "P--nowy")));
    }

    // Tymczasowy katalog testu, usuwany po tescie.
    private sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "launcher-claude-" + Guid.NewGuid().ToString("N"));

        public TempDirectory() => Directory.CreateDirectory(Path);

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
