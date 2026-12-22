---
ReviewType: branch-review
FormatVersion: 2
Id: 60c5b382f1004ce4a6fe7a91fe1fd3b4
WorkflowId: 50253282282e44bbb4600b1e3fd31c50
BranchName: rename-project-folder
BaseBranch: main
HeadCommit: ebbba61adbca5f1122dd36782f18396f68250ad6
BaseCommit: 23a6eb4e43bb0620ac875efe3a5a930dfc6f9e99
MergeBaseCommit: 23a6eb4e43bb0620ac875efe3a5a930dfc6f9e99
ReportPath: .workai/reviews/2026-12-22-rename-project-folder-001.md
CreatedAt: 2026-12-22T14:33:05.0967085+01:00
Result: issues
Reviewer: pr-review-toolkit:code-reviewer, pr-review-toolkit:pr-test-analyzer, pr-review-toolkit:silent-failure-hunter
Remote: origin
GitHubRepository: krzyjez/project-launcher
PullRequestNumber: 3
PullRequestUrl: https://github.com/krzyjez/project-launcher/pull/3
---

# Review: rename-project-folder

<!-- review-body -->
**Wynik: issues** — przed scaleniem trzeba poprawić ścieżkę wycofania: po nieudanym zapisie rejestru katalog wraca na miejsce, ale lista projektów w pamięci zostaje z nową ścieżką i następny zapis wpisze ją do rejestru. Jedna uwaga wymaga decyzji użytkownika.

**Cel:** Przegląd ogólny całej gałęzi (zmiana katalogu z okna „Edytuj projekt”, pole Katalog podążające za nazwą, blokady przeniesienia, wycofanie po nieudanym zapisie) oraz osobno obsługi błędów i adekwatności testów.

## Problemy

1. **Ważne · techniczne — po wycofaniu przeniesienia w pamięci zostaje nowa ścieżka, która potem trafia do rejestru.**
   Warunek: katalog został przeniesiony, a `SaveProjects()` rzuca `IOException`/`UnauthorizedAccessException` (np. chwilowa blokada wspólnego `launch-projects.json`). Lambda w [MainWindow.xaml.cs](ProjectLauncher.Wpf/MainWindow.xaml.cs#L1009) zdążyła ustawić `current.Path = newPath` i pozostałe pola w `_projects`; kod wycofania ([MainWindow.xaml.cs](ProjectLauncher.Wpf/MainWindow.xaml.cs#L1027)) przenosi katalog z powrotem, ale pamięci nie przywraca. `_registryWriteTime` się nie zmienia, więc następne `_UpdateRegistry` (np. licznik uruchomień w `OpenProject`) nie przeładuje pliku i zapisze listę z `newPath`. Skutek: rejestr wskazuje nieistniejący katalog, mimo komunikatu „katalog wrócił na miejsce”; karta od razu ma złą ścieżkę. Gdy wycofanie się nie uda, komunikat „rejestr nadal wskazuje stary” jest nieścisły z tego samego powodu. Wniosek z kodu, zgodny u trzech recenzentów; nie odtworzono.
   Naprawa: w gałęzi wycofania (także w jej `catch`) wymusić ponowne wczytanie rejestru, np. `_TryReloadProjects()` albo `_registryLoadFailed = true`, ewentualnie przywrócić pola obiektu.

2. **Ważne · strategiczne — przeniesienie katalogu odcina stan narzędzi zapisany pod starą ścieżką.**
   Warunek: każda udana zmiana katalogu. Claude Code trzyma pamięć projektu i historię sesji w `%USERPROFILE%\.claude\projects\<zakodowana-ścieżka>`; po zmianie katalogu nowa sesja nie widzi auto-memory ani starych sesji, a stary katalog zostaje osierocony. Prawdopodobnie dotyczy to też Codexa i workspace storage VS Code. Potwierdzenie o tym nie ostrzega. Wniosek ze struktury `.claude\projects`, nie z testu.
   Do decyzji: (a) tylko ostrzeżenie w potwierdzeniu i readme, (b) przenoszenie także `.claude\projects\<stara-ścieżka>`, (c) świadoma akceptacja kosztu.

3. **Drobne · techniczne — wyjątek z `CheckCanMove` zamyka launcher.**
   `Directory.EnumerateDirectories` w [ProjectFolderRename.cs](ProjectLauncher.Core/ProjectFolderRename.cs#L61) może rzucić `IOException`/`UnauthorizedAccessException`, a wywołanie w [MainWindow.xaml.cs](ProjectLauncher.Wpf/MainWindow.xaml.cs#L1048) jest poza `try`; aplikacja nie ma globalnej obsługi wyjątków. Danych to nie narusza (nic jeszcze nie przeniesiono), ale program się zamyka. Mało prawdopodobne; wniosek z kodu.
   Naprawa: objąć `CheckCanMove` tym samym `try/catch` co `Directory.Move`.

4. **Drobne · techniczne — nazwa projektu bez znaków ASCII czyści pole Katalog i blokuje zapis.**
   Gdy pole podąża za nazwą, a nowa nazwa składa się np. z cyrylicy albo samej interpunkcji, `ToFolderName` zwraca `""`, a walidacja blokuje zapis komunikatem o pustej nazwie katalogu. Naprawa: przy pustym wyniku zostawić dotychczasową nazwę katalogu i dodać przypadek testowy.

5. **Drobne · techniczne — brak testu dla celu, który jest plikiem.**
   Mutacja usuwająca `|| File.Exists(targetPath)` w [ProjectFolderRename.cs](ProjectLauncher.Core/ProjectFolderRename.cs#L53) przeżyła. Bez warunku `Directory.Move` i tak rzuci wyjątek, ale komunikat będzie mylący („katalog otwarty w VS Code”). Naprawa: dodać przypadek `CheckCanMove` z plikiem o docelowej nazwie.

## Sprawdzenia i ograniczenia

1. Lista kontrolna: `review-code-csharp.md`; projekt nie ma `docs/rules/`. Konwencje projektu (komentarze po polsku, `_` przy prywatnych, wcięcia, teksty UI bez diakrytyków), wpis 1.1.3 w `version.md` i punkt w readme są zgodne z kodem.
2. Testy `Core` przechodzą (73/73, w tym 22 nowe). Mutacje na kopii poza repo: usunięcie sprawdzenia istniejącego celu, odrzucania samego worktree i liczenia podkatalogów w `.git/worktrees` — wykryte; cel będący plikiem — przeżyła (uwaga 5).
3. Ścieżka szczęśliwa potwierdzona przez UI Automation na testowym rejestrze. Logika WPF (blokady, wycofanie) nie ma testów automatycznych i była oceniana tylko przez czytanie kodu.
4. Zmiana samej wielkości liter opiera się na obsłudze w `Directory.Move`; sprawdzona tylko poza runtime aplikacji.
