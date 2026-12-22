---
name: memory
description: Aktualizuj plik `project-memory.md` w katalogu głównym projektu, zapisując trwałe lub półtrwałe decyzje, ważny kontekst, pułapki, źródła prawdy i operacyjne konwencje projektu.
version: 3
modified-date: 2026-10-20
metadata:
  source_component: "components/common/memory-cmd.md"
  source_version: 3
  source_modified_date: 2026-10-20
---

# Memory

Aktualizuj pamięć projektu w pliku `project-memory.md`.

Ten komponent służy do zapisywania rzeczy, które projekt ma pamiętać dłużej niż jedną sesję. Nie jest to changelog i nie jest to lista TODO.

Jeśli obok tej komendy istnieje plik `memory-example.md`, traktuj go jako przykład oczekiwanego stylu, poziomu konkretu i struktury `project-memory.md`.

## Pracuj zawsze na jednym pliku

- Używaj pliku `project-memory.md` w katalogu głównym projektu.
- Jeśli plik nie istnieje, utwórz go pod dokładnie tą nazwą.
- Nie szukaj alternatywnych nazw.
- Jeśli plik istnieje, ale ma strukturę wyraźnie inną niż oczekiwana, nie restrukturyzuj go po cichu. Najpierw pokaż problem i zaproponuj uporządkowanie dokumentu do obowiązującej struktury.

## Główna zasada selekcji

Zapisuj tylko informacje trwałe albo półtrwałe, czyli takie, które:

- wpływają na przyszłe implementacje,
- zmniejszają ryzyko powtórzenia błędu,
- wyjaśniają nieoczywistą interpretację projektu,
- wskazują źródła prawdy,
- będą potrzebne po resecie kontekstu.

Nie zapisuj rzeczy, które są tylko chwilowym postępem albo prostym raportem z sesji.

## Czego szukać

Do pamięci projektu zwykle należą:

- decyzje architektoniczne,
- reguły domenowe,
- nieoczywiste interpretacje pól, statusów albo zachowań,
- lokalne źródła prawdy i ich priorytet,
- ograniczenia techniczne,
- pułapki, na których AI albo człowiek już się pomylili,
- istotne heurystyki robocze,
- trwałe operacyjne konwencje pracy z projektem.

Jeśli projekt ma osobne dokumenty z regułami, normami albo dokumentację techniczną, traktuj je jako źródło zasad technicznych. Do `project-memory.md` zapisuj tylko wyjątki, trwałe ustalenia, pułapki albo informacje kontekstowe o projekcie.

## Czego nie zapisywać

Nie zapisuj:

- zwykłych postępów implementacyjnych,
- detali, które należą do `version.md`,
- listy zadań do wykonania,
- pełnych standardów kodowania lub pełnych norm jakości, jeśli mają własny dokument,
- gotowego kodu,
- fragmentów kodu,
- pseudokodu,
- długiego streszczenia rozmowy,
- pytań, na które odpowiedź nie jest jeszcze znana,
- rzeczy oczywistych z kodu, jeśli nie niosą dodatkowej wiedzy.

## Struktura `project-memory.md`

Plik powinien mieć strukturę merytoryczną, nie chronologiczną.

Używaj następujących sekcji:

- `## Sources Of Truth`
- `## Architecture`
- `## Domain Rules`
- `## Operational Conventions`
- `## Pitfalls`

Jeśli plik tworzysz od zera, utwórz od razu taki szkielet.

## Jak przypisywać informacje do sekcji

- `Sources Of Truth`
  Informacje o tym, które pliki, dokumenty albo elementy kodu są nadrzędne przy konfliktach.
- `Architecture`
  Budowa systemu, przepływy, granice modułów, odpowiedzialności komponentów.
- `Domain Rules`
  Reguły biznesowe, interpretacje danych, znaczenie statusów, ograniczenia domeny.
- `Operational Conventions`
  Sposób pracy z projektem, środowisko, narzędzia, reguły edycji, operacyjne konwencje.
- `Pitfalls`
  Rzeczy, które już wcześniej prowadziły do błędów, nieporozumień albo złych założeń.

Jeśli informacja pasuje do kilku sekcji, wybierz jedną tę, w której będzie najbardziej użyteczna w przyszłości. Nie duplikuj wpisów.

## Daty i historia

- Główną osią ma być temat, nie data. Data z metryczki (niżej) służy przeglądowi, nie porządkowaniu pliku.
- Nie zamieniaj `project-memory.md` w dziennik sesji.

## Metryczka wpisu

Każdy nowy albo zmieniony wpis kończ metryczką w nawiasach kwadratowych: datą i źródłem wpisu.

- `[2026-10-20 decyzja]` - ustalenie podjęte albo potwierdzone przez użytkownika,
- `[2026-10-20 wniosek]` - wniosek agenta, np. pułapka odkryta w trakcie pracy.

Metryczka mówi przeglądowi, co wolno zaproponować do usunięcia łatwiej: wniosek agenta można usunąć, gdy przestał być prawdziwy; decyzję użytkownika - tylko za jego zgodą. Wpisów bez metryczki nie uzupełniaj hurtem; przy przeglądzie traktuj je jak decyzje. Gdy poprawiasz bez potwierdzenia użytkownika wpis oznaczony `decyzja` albo wpis bez metryczki, zostaw metryczkę bez zmian (wpis bez metryczki zostaje bez niej), żeby nie obniżyć jego ochrony; gdy użytkownik potwierdził zmianę, wpisz nową datę.

## Styl wpisów

- Pisz krótko i konkretnie.
- Preferuj płaskie punkty zamiast długich akapitów.
- Aktualizuj istniejące punkty, jeśli nowa wiedza zastępuje starą.
- Usuwaj lub poprawiaj wpisy, które są już nieaktualne.
- Nie dopisuj nowej wersji informacji obok starej tylko po to, by zachować historię; `project-memory.md` ma przechowywać aktualną wiedzę, a nie log zmian.
- Przy konflikcie z aktualnym kodem lub nowszym ustaleniem nie konserwuj starej informacji tylko dlatego, że była kiedyś zapisana.
- Nie wklejaj kodu do `project-memory.md`.
- Jeśli trwała norma projektu ma własny dokument, nie duplikuj jej tutaj; zapisz tu tylko wyjątek, kontekst albo odwołanie do źródła prawdy.

## Budżet i przegląd

Budżet pliku to ok. 15 kB. Mierz rozmiar w bajtach, nie w liniach - jedna długa linia potrafi ważyć tyle co cały plik.

Po zapisie sprawdź rozmiar pliku. Jeśli przekracza budżet, napisz użytkownikowi jedną linią, ile waży plik, i zaproponuj przegląd. Przegląd wykonuj też na polecenie użytkownika.

Przegląd:

1. Dla każdego wpisu wybierz jedną ocenę:
   - `zostaje`,
   - `nieaktualne` - sprzeczne z kodem, zastąpione nowszym ustaleniem albo będące raportem z sesji, a nie trwałą wiedzą,
   - `duplikat` - powtarza inny wpis w tym pliku; zostaje jeden z nich,
   - `wynika z kodu lub dokumentu` - ta sama treść jest w kodzie albo w dokumencie projektu; wpis zastąp odwołaniem do tego dokumentu (jedna linia w `Sources Of Truth`, np. „struktura bazy: `docs/backend/database-structure.md`”), bo bez odwołania agent nie dowie się, że ta wiedza gdzieś jest,
   - `do przeniesienia` - wpis słuszny, ale jego miejsce jest w innym pliku: w `docs/rules`, w regule, w istniejącym dokumencie tematycznym projektu, w lokalnym skillu projektu, a pomysł do zrealizowania - w `todo.md`; wskaż dokąd,
   - `do skrócenia` - wpis słuszny, ale rozwlekły.
2. Zanim zaproponujesz usunięcie albo przeniesienie wpisu, sprawdź, czy inne pliki projektu nie odsyłają do niego (np. „opisane w `project-memory.md`”); takie odesłanie trzeba poprawić razem z wpisem.
3. Pokaż użytkownikowi listę wpisów do zmiany z oceną i krótkim uzasadnieniem, pogrupowaną według oceny. Wpisów `zostaje` nie wypisuj pojedynczo - wystarczy ich liczba.
4. W osobnym punkcie wypisz sprzeczności: między wpisami oraz między wpisem a regułami projektu (`AGENTS.md`, `CLAUDE.md`, `docs/rules`). Nie rozstrzygaj ich - decyduje użytkownik.
5. Jeśli nawet po przyjęciu wszystkich propozycji plik przekroczy budżet, powiedz to i wskaż, co jeszcze dałoby się przenieść. Drugiej rundy nie wykonuj bez polecenia.
6. Zmieniaj plik dopiero po akceptacji listy przez użytkownika, w zakresie, który zaakceptował. Przeniesienie do innego pliku to osobna zmiana tamtego pliku - zaproponuj ją, ale wykonaj dopiero po zgodzie.
7. Na koniec podaj rozmiar pliku przed i po przeglądzie.

## Zasada końcowa

`project-memory.md` ma odpowiadać na pytanie: `co trzeba wiedzieć o projekcie, żeby nie wracać do tych samych pomyłek i ustaleń?`
