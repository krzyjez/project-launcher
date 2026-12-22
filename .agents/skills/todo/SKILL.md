---
name: todo
description: Aktualizuj plik `todo.md` w katalogu głównym projektu, utrzymując luźną, ale uporządkowaną listę otwartych tematów roboczych.
version: 6
modified-date: 2026-10-20
metadata:
  source_component: "components/common/todo-cmd.md"
  source_version: 6
  source_modified_date: 2026-10-20
---

# Todo

Aktualizuj robocze notatki projektu w pliku `todo.md`.

Ten komponent służy do utrzymywania tematów, do zajęcia się w przyszłości. Może to być zadanie, problem, pytanie, decyzja do potwierdzenia, luźny opis sytuacji albo szkic feature'a.

Co jest istotne w tym pliku:

- przy modyfikacjach zachowuj numerację i dopisuj rzeczy przy właściwym temacie,
- nie wpisuj kodu ani długich wklejek technicznych.

## Pracuj zawsze na jednym pliku

- Używaj pliku `todo.md` w katalogu głównym projektu.
- Jeśli plik nie istnieje, utwórz go pod dokładnie tą nazwą.
- Nie szukaj alternatywnych nazw.

## Co może trafić do `todo.md`

W `todo.md` mogą trafiać różne rodzaje krótkich notatek roboczych, na przykład:

- zadania do zrobienia,
- rzeczy do sprawdzenia,
- problemy i błędy do naprawienia,
- opis sytuacji, która wymaga później decyzji,
- otwarte pytania,
- luźny szkic feature'a lub pomysłu,
- blokery i zależności.

Wpis nie musi być zawsze zapisany jako idealny, konkretny next step. Ważniejsze jest to, żeby temat dało się potem szybko odnaleźć i kontynuować.

## Numeracja i dopiski

Szanuj istniejącą numerację i lokalny styl pliku.

Jeśli nowa rzecz dotyczy już istniejącego tematu:

- nie dopisuj jej na końcu pliku jako osobnego, luźnego wpisu,
- dopisz ją tam, gdzie jest opisany ten temat,
- jeśli potrzeba, użyj lokalnej podnumeracji, na przykład `a)`, `b)`, `c)` albo innego już używanego wariantu.

Nie renumeruj istniejących tematów. Numer tematu jest jego identyfikatorem - powołują się na niego commity, gałęzie i rozmowy - więc nigdy nie wraca do użycia: nowy temat dostaje numer o jeden większy od najwyższego w pliku.

Najlepiej, żeby cały kontekst jednego problemu albo feature'a był w jednym miejscu.

Przykład:

```md
# 4. Synchronizacja zamówień
a) Sporadycznie pojawiają się duplikaty po retry.
b) Sprawdzić, czy dotyczy to tylko importu ręcznego.
c) @ użytkownik widział ten przypadek także na produkcji.
```

## Komentarze użytkownika

Wpisy zaczynające się od `@` albo zapisane w nawiasach `{}` to komentarze użytkownika - jego uwagi do tematu. Traktuj je jako ważne.

Zasady:

- nie usuwaj komentarzy użytkownika, chyba że użytkownik wyraźnie tego chce,
- nie przepisuj ich bez potrzeby,
- możesz je porządkować tylko wtedy, gdy zachowujesz ich sens i oznaczenie,
- komentarz nie powinien leżeć bez końca: najlepiej, gdy prowadzi do decyzji, co dalej z tematem - wtedy decyzja trafia do treści tematu, a komentarz znika za zgodą użytkownika.

## Czego nie wpisywać

Nie wpisuj:

- gotowego kodu,
- całych klas, metod ani dużych fragmentów plików,
- długich logów i stack trace'y,
- obszernych wklejek z dokumentacji.

Jeśli trzeba zachować techniczny szczegół, streść go krótko własnymi słowami. Zamiast wklejać kod, wskaż plik lub opisz problem.

## Duże tematy w osobnym pliku

`todo.md` jest na krótkie tematy, które da się opisać w kilku linijkach. Temat przenieś do osobnego pliku, gdy:

- przekracza ok. 2 kB (mierz w bajtach - kilka długich linii waży więcej niż dwadzieścia krótkich),
- potrzebuje własnych podrozdziałów, żeby dało się go czytać - to wyraźny sygnał, że jest za duży na `todo.md`; nie usuwaj wtedy podrozdziałów mechanicznie, tylko przenieś temat razem z jego strukturą,
- opisuje nową funkcjonalność, której opis się rozrasta; krótki pomysł na kilka linijek może zostać w `todo.md`.

Zasady pliku:

- plik: `docs/<numer>-<krótka-nazwa>-todo.md`, np. `docs/29-memory-budget-todo.md`; krótka nazwa w `kebab-case`,
- w `todo.md` zostaje nagłówek tematu - opisowy, bo nazwa pliku jest krótka - jedno zdanie, o co chodzi, i link do pliku,
- gałąź robiona dla takiego tematu nosi nazwę pliku bez `-todo.md`, np. `29-memory-budget`, żeby temat dał się odnaleźć w historii Gita; temat, nad którym praca już trwa na gałęzi o innej nazwie, zostaje przy niej.

Przeniesienie istniejącego tematu zaproponuj użytkownikowi; nie wykonuj go bez zgody. Plik czyta się dopiero przy pracy nad tematem, nie na starcie sesji.

Gdy temat dostaje `[done]`, zanim wyczyścisz jego treść, zapytaj użytkownika, co zrobić z jego plikiem: nowa funkcjonalność powinna zostać opisana w dokumentacji projektu, przy innych tematach decyzja zapada za każdym razem. Jeśli plik zostaje, link do niego zostaje pod nagłówkiem `[done]`.

## Jak utrzymywać plik

- Możesz scalać oczywiste duplikaty.
- Możesz lekko porządkować wpisy, jeśli poprawia to czytelność.
- Nie przebudowuj pliku na siłę do jednego szablonu, jeśli projekt ma już własny styl.
- Możesz zmieniać znaczniki - i zawartość zgodnie z konwencją - patrz rozdział poniżej
- Gdy kierunek tematu się zmienia (np. zapada decyzja, że zamiast nowej komendy wystarczy istniejąca), zaktualizuj też jego nagłówek, żeby mówił, czym temat jest teraz.

## Znaczniki

Znaczniki wypisujemy w nawiasach kwadratowych w temacie, np.:

```md
# 4. [done] Obsługa błędnego emaila
```

Posługujemy się następującymi znacznikami:
- **todo** - temat jest do zrobienia, planowany - stan początkowy tematu, nowy temat trafia z takim znacznikiem.
- **for-test** - temat jest zrealizowany ale wymaga przetestowania - jeśli zmieniamy na ten znacznik to zamiast treści z etapu **todo** wypisujemy wskazówki co należy przetestować. Jeśli zrealizowałeś temat ustawiasz taki status. Nigdy nie przechodź od **todo** do **done** samodzielnie z pominięciem tego statusu.
- **done** - temat wykonany, zrealizowany i przetestowany - jeśli zmieniamy na ten status to należy wykasować wszystkie wpisy w danym temacie i zostawić sam nagłówek. Wyjątki: linia, dokąd trafił temat przekazany do innego projektu, i link do pliku tematu, jeśli plik zostaje. Przed wyczyszczeniem sprawdź, czy w treści nie ma trwałego ustalenia do `project-memory.md` albo rzeczy do ręcznego posprzątania, i pokaż je użytkownikowi. Zmiana na ten status wymaga potwierdzenia użytkownika.
- **rejected** - temat został odrzucony i nie będzie realizowany - powinna znaleźć się uwaga dlaczego
- **postponed** - temat został opóźniony z różnych powodów - dobrze by było gdyby powód został wpisany
- **blocked** - temat został zablokowany z przyczyn zewnętrznych - np. błędu biblioteki i czekamy na jego poprawienie, przyczyna powinna znaleźć się w temacie

Używaj tylko tych znaczników. Temat przekazany do innego projektu (np. skillem `issue-for`) to w tym projekcie `[done]` z dopiskiem w nagłówku albo jednej linii, dokąd trafił - ta linia zostaje mimo zasady „sam nagłówek”.

## Budżet i przegląd

Budżet pliku to ok. 15 kB. Mierz rozmiar w bajtach, nie w liniach.

Po zapisie sprawdź rozmiar pliku. Jeśli przekracza budżet, napisz użytkownikowi jedną linią, ile waży plik, i zaproponuj przegląd. Przegląd wykonuj też na polecenie użytkownika.

Przegląd przygotowuje listę propozycji, pogrupowaną tak:

1. **`[for-test]`** - wypisz każdy taki temat i zapytaj, czy jest już przetestowany; przetestowany zmienia się na `[done]` według opisu tego znacznika (najpierw kontrola trwałych ustaleń i pliku tematu, potem sam nagłówek). Przy każdym podaj, co tanio dało się ustalić: commity (`git log`), logi narzędzi, issues, ślady użycia - żeby użytkownikowi łatwiej było odpowiedzieć. Jeśli w temacie `[for-test]` jest jeszcze niezrobiona praca, zaproponuj wydzielenie jej jako nowego tematu `[todo]`, zanim temat zostanie skrócony do wskazówek testu.
2. **Nieaktualny status** - tematy `[todo]`, które według historii Gita albo kodu są już zrobione; zaproponuj `[for-test]` ze wskazówkami testu.
3. **Nagłówki `[done]` i `[rejected]` do usunięcia** - tylko tematy, które mają ten znacznik już w zatwierdzonej wersji pliku (`git show HEAD:todo.md`), żeby zmiana znacznika i usunięcie nagłówka nie trafiły do jednego commita i historia Gita pokazywała zamknięcie. Nie usuwaj nagłówka o najwyższym numerze w pliku - od niego liczy się numer następnego tematu. Jeśli pod nagłówkiem została treść, najpierw sprawdź, czy nie ma w niej trwałego ustalenia do `project-memory.md` albo rzeczy do ręcznego posprzątania, i wypisz je. Jeśli temat ma plik w `docs/`, ustal z użytkownikiem jego los przed usunięciem nagłówka, żeby plik nie został bez odwołania.
4. **Niestandardowe znaczniki i sekcje** - zamiana na standardowe znaczniki, np. `[zamkniete]` na `[done]`, `[przeniesione]` na `[done]` z dopiskiem dokąd; sekcje w rodzaju „Historia zamknięć” rozbij na nagłówki tematów ze standardowym znacznikiem, zachowując ich numery (wpis bez numeru dostaje numer o jeden większy od najwyższego w pliku); usunąć je można dopiero w następnym przeglądzie, według punktu 3.
5. **Duże tematy** - propozycje przeniesienia do osobnego pliku według rozdziału „Duże tematy w osobnym pliku”.
6. **Do skrócenia albo przeniesienia** - rozwlekłe tematy oraz wpisy, które są trwałym ustaleniem i pasują do `project-memory.md`; przed przeniesieniem sprawdź, czy ustalenie nie jest już opisane w dokumentacji - wtedy wystarczy je usunąć z `todo.md`.
7. **Komentarze użytkownika** - wypisz każdy komentarz (`@`, `{}`) z tematem i, jeśli się da, datą z `git blame`; stary komentarz może być już nieaktualny. Zaproponuj, co z nim zrobić: decyzja wpisana do treści tematu i usunięcie komentarza, komentarz nieaktualny do usunięcia albo pozostawienie. Przy przenoszeniu tematu do osobnego pliku komentarz przechodzi razem z tematem słowo w słowo, ale najpierw pokaż go użytkownikowi z taką propozycją.

Przegląd rób na aktualnej wersji `todo.md`: na `main` po pobraniu zmian z GitHuba (`git pull`) albo na gałęzi, do której najpierw scalono aktualny `main`: zamknij bieżący krok workflow `branch`, pobierz `main` z GitHuba (`git fetch`) i scal `origin/main` w osobnym kroku. Na gałęzi, która odbiła od `main` wcześniej, plik jest starszą kopią - statusy bywają nieaktualne, a zmiany przeglądu pokłócą się przy scalaniu ze zmianami z `main`.

Zmieniaj plik dopiero po akceptacji użytkownika, w zakresie, który zaakceptował. Komentarzy użytkownika nie usuwaj ani nie skracaj bez jego wyraźnej zgody. Na koniec podaj rozmiar pliku przed i po przeglądzie.

## Zasada końcowa

`todo.md` ma pomagać wrócić do otwartego tematu bez gubienia kontekstu i bez rozwlekania pliku.

Jeśli informacja lepiej pasuje do `project-memory.md` albo `version.md`, nie zapisuj jej tutaj.
