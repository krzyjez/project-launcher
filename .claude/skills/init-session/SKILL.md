---
name: init-session
description: Buduje krótki kontekst roboczy dla Project Launchera na początku sesji albo po resecie kontekstu, bez zapisywania plików.
version: 8
modified-date: 2026-12-22
metadata:
  source_component: "components/common/init-session-scaffold.md"
  source_version: 12
  source_modified_date: 2026-10-20
---

# Init Session

Zbuduj krótki i użyteczny kontekst roboczy dla bieżącej sesji w repozytorium Project Launcher.

Nie streszczaj całego repozytorium. Przeczytaj tylko tyle, aby płynnie przejść do bieżącego zadania.

## Workflow

1. Uruchom `agent-signal get-name <sessionId>` i traktuj zwrócone imię jako własny identyfikator agenta. Przed każdym `branch step-begin` pobierz je ponownie - użytkownik może zmienić imię w trakcie sesji (w Claude wbudowanym `/rename`). W Codexie argument można pominąć tylko przy dostępnej zmiennej `CODEX_THREAD_ID`. W Claude podaj identyfikator własnej sesji, ustalony z kontekstu sesji lub ścieżki jej transkryptu. Nie wybieraj ID na podstawie ostatniej aktywności w repo; jeśli nie znasz własnego ID, zgłoś brak tej informacji zamiast zgadywać.
2. Przeczytaj `readme.md` jako podstawowy opis produktu i kontraktu `launch-projects.json`.
3. Jeśli istnieje, przeczytaj `project-memory.md` (w całości do ok. 15 kB; większy - najpierw nagłówki, potem sekcje związane z zadaniem). Z `todo.md` weź tylko nagłówki tematów (linie `# `), wyszukiwaniem, a nie odczytem całego pliku.
4. Przeczytaj kilka najnowszych wpisów z początku `version.md` (np. pierwsze 40 linii) tylko wtedy, gdy zadanie dotyczy wersji, ostatnich zmian albo wydania.
5. Logika (model, rejestr, ustawienia, uruchamianie edytora) jest w `ProjectLauncher.Core`, a interfejsy w `ProjectLauncher.Wpf` i `ProjectLauncher.AvaloniaUi`. Zajrzyj do `.csproj` projektu, którego dotyczy zadanie (wersja programu jest w `ProjectLauncher.Wpf\ProjectLauncher.Wpf.csproj`), a następnie tylko do plików bezpośrednio z nim związanych.
6. Sprawdź stan względem GitHuba, issues, todo i harnessu (sekcje dla użytkownika):
   - wykonaj `branch remote-check` i przepisz jego linie `REMOTE:` bez zmian; niczego nie pobieraj ani nie przełączaj - przy ostrzeżeniu decyzja o `pull` należy do użytkownika; kod wyjścia 1 nie przerywa sesji - przepisz wypisaną linię `REMOTE: nie sprawdzono - <powód>`; gdy programu `branch` nie ma albo nie wypisał linii `REMOTE:`, wpisz `REMOTE: nie sprawdzono - <krótki powód>`,
   - wykonaj `gh issue list --state open --limit 10`; gdy `gh` nie działa, nie jest zalogowany albo repozytorium nie ma remote na GitHubie, zapisz `Issues: nie sprawdzono` i idź dalej,
   - z nagłówków `todo.md` weź otwarte tematy: bez `[done]` i `[rejected]`, `[postponed]` tylko jako licznik,
   - wykonaj `project-audit-report --project P:\project-launcher`; przy `Harness: nieaktualne` zaktualizuj harness automatycznie, bez pytania, skillem `ai-update` i poczekaj na koniec, zanim zbudujesz `WORKING MEMORY`; nie aktualizuj, gdy w tym repozytorium pracuje inny agent (`agent-signal status`: inna sesja z tym `repoPath` w stanie `working`) - wtedy `Harness: nieaktualne - pominięto, pracuje <imię>`, albo gdy nie ma aktywnego workflow `branch`, a `REMOTE:` ostrzega o nowszych commitach - wtedy `Harness: nieaktualne - najpierw pull`; w obu przypadkach wypisz też listę z programu. Gdy programu nie ma - `Harness: nie sprawdzono`. Gdy wywołanie zawiera wynik aktualizacji wykonanej przed sesją (rozszerzenie `new-session`), nie uruchamiaj `ai-update` ponownie - podaj ten wynik i to, co program nadal zgłasza.
7. Jeśli praca obejmuje workflow brancha, przed każdym `branch step-begin <name>` pobierz imię przez `agent-signal get-name`, a `branch step-end <name> "<description>"` zamykaj tym samym imieniem, którym krok otwarto. Po szczegóły workflow sięgaj do lokalnego skilla `branch`.
8. Jeśli użytkownik nie podał zadania, zakończ na krótkim `WORKING MEMORY`.

## Output Contract

Wypisz sekcję `WORKING MEMORY`. Kolejność: linie `REMOTE:`, główna część, `Issues:`, `Todo:`, `Harness:`.

Główna część ma maksymalnie 10 krótkich linii:

- `Cel` - rola launchera.
- `Źródła prawdy` - najważniejsze pliki dla bieżącego zadania.
- `Stack` - .NET 9, `Core` oraz WPF albo Avalonia, jeśli ma znaczenie.
- `Kontrakt danych` - tylko gdy zadanie dotyczy rejestru projektów.
- `Scope` - bieżący zakres sesji.

Jeśli użytkownik nie podał zadania, wpisz dosłownie:

`Scope: (nie podano zadania - init-session only)`

Po głównej części dopisz sekcje dla użytkownika, poza limitem linii:

- `Issues:` - jedna linia na issue: `#numer tytuł`; przy 10 wynikach sprawdź, czy jest więcej, i dopisz `…i N więcej`; gdy brak - `Issues: brak`.
- `Todo:` - jedna linia na otwarty temat: numer, status i skrót do ok. 8 słów, np. `11 [todo] branch finish: ponowienie nie znajduje raportu`; na końcu licznik odłożonych, np. `+2 odłożone`.
- `Harness:` - `aktualny`; po automatycznej aktualizacji `zaktualizowano - <komponenty>`, z komponentami pominiętymi przez `ai-update` i powodem oraz informacją, że zmiany działają od następnej sesji; przy pominięciu aktualizacji lista nieaktualnych komponentów i powód.

## Reading Rules

- Nie czytaj całego repozytorium podczas `init-session`.
- Nie czytaj katalogów `dist`, `dist-avalonia` ani wyników kompilacji.
- Nie czytaj wszystkich plików WPF, Avalonii ani `Core` bez związku z zadaniem.
- Traktuj `%USERPROFILE%\ai-tools\launch-projects.json` jako zewnętrzny rejestr danych; nie odczytuj go bez potrzeby bieżącego zadania.
- Treść tematu z `todo.md` czytaj dopiero, gdy zadanie go dotyczy.
- Linie `Uwaga:` z `project-audit-report --project` (budżet `todo.md` i `project-memory.md`, stan przeglądu lektur) przepisz bez zmian pod linią `Harness:`.
- Długie dokumenty mapuj przez nagłówki (`doc-toc`, gdy jest dostępny), a nie odczyt całości.

## Guardrails

- Nie twórz ani nie modyfikuj plików podczas samego `init-session`. Jedynym wyjątkiem jest automatyczna aktualizacja harnessu przez `ai-update` (Workflow, pkt 6).
- Główna część `WORKING MEMORY` jest dla agenta - nie streszczaj użytkownikowi przeczytanych plików ani tego, na czym polega projekt. Linie `REMOTE:` i `Harness:` oraz sekcje `Issues:` i `Todo:` są świadomie dla użytkownika.
- Nie wykonuj `git pull`, checkoutu ani innych operacji zmieniających gałąź; `branch remote-check` tylko pobiera refy.
- Nie zmieniaj rejestru `launch-projects.json` podczas budowania pamięci roboczej.
- Nie traktuj `project-launcher.ps1` jako głównej implementacji, chyba że zadanie wyraźnie dotyczy fallbacku PowerShell.
