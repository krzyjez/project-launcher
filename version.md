# 1.1.5 2026-12-22 17:00
- Po nieudanym zapisie rejestru karta od razu wraca do starej sciezki, takze gdy ponowne wczytanie rejestru sie nie uda.
- Ostrzezenie o przerwanym przenoszeniu stanu Claude Code podaje stary i nowy katalog stanu; potwierdzenie uprzedza, ze pierwsza sesja w nowym katalogu zapyta o zaufanie.
- Testy scalania stanu Claude Code: plik w konflikcie zostaje w starym katalogu, scalanie bez konfliktow usuwa stary katalog, konflikt plik-katalog, ta sama nazwa katalogu stanu dla obu sciezek.

# 1.1.4 2026-12-22 14:41
- Zmiana katalogu projektu przenosi tez pamiec i sesje Claude Code (`.claude\projects\<sciezka>`); gdy pod nowa sciezka jest juz stan, pliki sa scalane bez nadpisywania, a pozostawione pokazywane uzytkownikowi. Potwierdzenie informuje o przeniesieniu tych danych.
- Po nieudanym zapisie rejestru i cofnieciu katalogu launcher wczytuje rejestr od nowa, zeby nastepny zapis nie wpisal niezapisanej sciezki.
- Blad przy sprawdzaniu warunkow przeniesienia jest obslugiwany komunikatem zamiast zamykac launcher.
- Nazwa projektu bez liter i cyfr ASCII nie czysci pola `Katalog`.
- Nowa klasa `ClaudeProjectState` w `ProjectLauncher.Core` z testami; dodatkowe testy `ProjectFolderRename` (cel bedacy plikiem, nazwa bez znakow ASCII).

# 1.1.3 2026-12-22 14:28
- Okno edycji projektu ma pole `Katalog`; zmiana nazwy katalogu przenosi katalog projektu po potwierdzeniu i zapisuje nowa sciezke w rejestrze.
- Pole `Katalog` podaza za nazwa projektu, gdy byly dotad zgodne (male litery, myslniki, bez polskich znakow); reczna zmiana wylacza podazanie.
- Przeniesienie jest blokowane, gdy katalog docelowy istnieje, repozytorium ma dodatkowe worktree, katalog sam jest worktree albo Windows nie pozwala go przeniesc; wtedy nic nie jest zapisywane. Gdy zapis rejestru sie nie uda, katalog wraca na miejsce.
- Nowa klasa `ProjectFolderRename` w `ProjectLauncher.Core` z testami nazwy, walidacji i warunkow przeniesienia.

# 1.1.2 2026-07-28 17:04
- Wysokosc okna dopasowuje sie do liczby projektow (`SizeToContent`) i jest ograniczona uzyteczna wysokoscia ekranu zamiast stalymi 720 px, wiec przewijanie listy wlacza sie dopiero po wypelnieniu monitora.
- Margines okna wzgledem obszaru roboczego zmniejszony z 48 px do 16 px.
- Zweryfikowano na obszarze roboczym 1707x912: 7 projektow daje okno 802 px bez przewijania, 30 projektow zatrzymuje sie na 896 px z przewijaniem, okno pozostaje wysrodkowane.

# 1.1.1 2026-07-28 16:58
- Sekcja `Odstawione` pokazuje pierwsza linie opisu projektu zamiast sciezki; sciezka pozostaje w dymku karty.
- Wiersz odstawionego projektu uzyty jest teraz jako trzykolumnowy grid, dzieki czemu dlugi opis przycina sie wielokropkiem zamiast dobijac do licznika uruchomien.
- `ProjectItem` udostepnia wyliczana wlasciwosc `DescriptionFirstLine` z powiadomieniem o zmianie opisu.
- `PublishDir` w pliku projektu kieruje `dotnet publish` do katalogu `dist`, na ktory wskazuje skrot `Projekty.lnk`.
- `.gitignore` obejmuje ogolne `bin/` i `obj/`, smieci Visual Studio oraz `.claude/settings.local.json`.

# 1.1.0 2026-07-28 00:00
- Zainicjalizowano historię wersji na podstawie wersji aplikacji WPF.
