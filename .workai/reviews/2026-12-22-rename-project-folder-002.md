---
ReviewType: branch-review
FormatVersion: 2
Id: 2d68e7b3ca1b432d9b6d78184537c664
WorkflowId: 50253282282e44bbb4600b1e3fd31c50
BranchName: rename-project-folder
BaseBranch: main
HeadCommit: d766f21987d05ec802c6c7f69c204eab832f70a3
BaseCommit: 23a6eb4e43bb0620ac875efe3a5a930dfc6f9e99
MergeBaseCommit: 23a6eb4e43bb0620ac875efe3a5a930dfc6f9e99
ReportPath: .workai/reviews/2026-12-22-rename-project-folder-002.md
CreatedAt: 2026-12-22T14:42:31.0364815+01:00
Result: issues
Reviewer: pr-review-toolkit:code-reviewer, pr-review-toolkit:pr-test-analyzer, pr-review-toolkit:silent-failure-hunter
Remote: origin
GitHubRepository: krzyjez/project-launcher
PullRequestNumber: 3
PullRequestUrl: https://github.com/krzyjez/project-launcher/pull/3
---

# Review: rename-project-folder

<!-- review-body -->
**Wynik: issues** — uwagi z pierwszego review są rozwiązane i nic nie blokuje scalenia; zostały drobne uwagi: jedna do decyzji użytkownika (stan Claude Code w `~/.claude.json`), reszta to luki w testach scalania i doprecyzowanie komunikatów.

**Cel:** Ponowny przegląd całej gałęzi po poprawkach: pole Katalog, blokady przeniesienia, wycofanie z ponownym wczytaniem rejestru, przenoszenie i scalanie stanu `.claude\projects`; osobno obsługa błędów i adekwatność testów.

## Problemy

1. **Ważne · techniczne — test scalania nie sprawdza, że plik w konflikcie zostaje w starym katalogu.**
   [ClaudeProjectStateTests.cs](ProjectLauncher.Core.Tests/ClaudeProjectStateTests.cs#L46) sprawdza listę `leftovers` i zawartość celu, ale nie to, że stary `memory/MEMORY.md` nadal leży w źródle; regresja zamieniająca sprzątanie w [ClaudeProjectState.cs](ProjectLauncher.Core/ClaudeProjectState.cs#L67) na bezwarunkowe `Directory.Delete(source, recursive: true)` skasowałaby dane, a testy by przeszły. Brak też przypadku „scalanie bez konfliktów usuwa źródło”. Wniosek z asercji (mutacja tego wariantu nie zmieściła się w limicie). Naprawa: dodać asercję zawartości pliku w źródle i osobny przypadek bez konfliktów.

2. **Drobne · strategiczne — ustawienia projektu w `~/.claude.json` zostają pod starą ścieżką.**
   Claude Code trzyma w `%USERPROFILE%\.claude.json` wpisy `projects["P:/..."]` (zaufanie do katalogu, `allowedTools`, zatwierdzenia serwerów `.mcp.json`). Kod przenosi tylko `.claude\projects\<ścieżka>`, więc po zmianie katalogu pierwsza sesja ponownie pyta o zaufanie, a ewentualne `allowedTools` znikają. Bez utraty danych. Do decyzji: (a) zaakceptować i dopisać zdanie w readme i potwierdzeniu, (b) przenosić też ten wpis — z ryzykiem kolizji z bieżącym zapisem pliku przez Claude Code.

3. **Drobne · techniczne — brak testu, gdy stara i nowa ścieżka dają ten sam katalog stanu.**
   Strażnik `source == target` w [ClaudeProjectState.cs](ProjectLauncher.Core/ClaudeProjectState.cs#L30) (np. `P:\Stary Projekt` → `P:\stary-projekt`) nie ma testu; mutacja go usuwająca przeżyła. Bez strażnika danych to nie niszczy, ale użytkownik zobaczyłby fałszywą listę „pozostawionych” plików. Naprawa: dodać przypadek testowy.

4. **Drobne · techniczne — brak testu konfliktu plik–katalog przy scalaniu.**
   Mutacja usuwająca `|| Directory.Exists(targetFile)` w [ClaudeProjectState.cs](ProjectLauncher.Core/ClaudeProjectState.cs#L58) przeżyła; regresja kończy się `IOException` w trakcie scalania i ostrzeżeniem, bez utraty danych. Naprawa: przypadek z plikiem w źródle i katalogiem o tej samej nazwie w celu.

5. **Drobne · techniczne — po podwójnej awarii (zapis i ponowne wczytanie rejestru) karta ma nową ścieżkę.**
   Gdy po wycofaniu także `_TryReloadProjects()` ([MainWindow.xaml.cs](ProjectLauncher.Wpf/MainWindow.xaml.cs#L1041)) się nie uda, obiekt projektu zostaje z `newPath`; do rejestru nic złego nie trafi (`_registryLoadFailed` blokuje zapis), ale kliknięcie karty pokaże „Nie znaleziono projektu” do następnego udanego wczytania. Naprawa: przed ponownym wczytaniem przywrócić `updated.Path = oldPath`.

6. **Drobne · techniczne — ostrzeżenie po częściowym scaleniu stanu Claude Code nie wskazuje podkatalogów.**
   Gdy `_MergeInto` rzuci wyjątek w trakcie (np. plik sesji otwarty), komunikat w [MainWindow.xaml.cs](ProjectLauncher.Wpf/MainWindow.xaml.cs#L1058) podaje tylko katalog `projects`. Naprawa: podać pełne ścieżki starego i nowego katalogu stanu z dopiskiem, że pliki mogą być w obu.

## Sprawdzenia i ograniczenia

1. Uwagi z review 001 rozwiązane: wycofanie wczytuje rejestr od nowa, a przy niepowodzeniu `_registryLoadFailed` blokuje zapis; stan `.claude\projects` jest przenoszony; `CheckCanMove` w `try/catch`; nazwa bez znaków ASCII nie czyści pola; jest test celu będącego plikiem.
2. Testy `Core` 82/82. Lista kontrolna `review-code-csharp.md`; projekt nie ma `docs/rules/`. Konwencje i wpisy 1.1.4 w `version.md`, `.csproj` i readme zgodne z kodem. Kodowanie ścieżek zgodne z istniejącymi katalogami w `.claude\projects`.
3. Mutacje (5) na kopii poza repo: ochrona przed nadpisaniem przy scalaniu wykryta; strażnik `source == target` i warunek `Directory.Exists(targetFile)` przeżyły (uwagi 3 i 4).
4. Logika WPF nie ma testów automatycznych; oceniana z kodu, ścieżka szczęśliwa (z przeniesieniem stanu Claude Code) potwierdzona przez UI Automation. Nie weryfikowano skracania bardzo długich ścieżek przez Claude Code.
