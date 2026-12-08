# OSTATNI PERON / THE LAST PLATFORM

**PL** | [EN](#english) | [UA](#українська)

> *Pasażerów pozostało: 1.*

Pixel-artowy horror psychologiczny, tajemnica i gra narracyjna w stylu *Papers, Please* i *Death and Taxes*. Jesteś konduktorem nocnego pociągu **Linia 13**. Każdej nocy na peronie czeka **13 osób**. Sprawdzasz dokumenty, rozmawiasz, szukasz anomalii i decydujesz: **WPUŚĆ** albo **ODMÓW**.

Gra działa po polsku, angielsku i ukraińsku (przełącznik w menu głównym i w ustawieniach). Cała grafika, cały dźwięk i cała muzyka są generowane w kodzie, więc projekt nie zawiera zewnętrznych plików graficznych ani audio.

**Wersja:** 1.10 (8 grudnia 2026). Co nowego: [dokumentacja/ROZBUDOWA_1.10.md](dokumentacja/ROZBUDOWA_1.10.md)
**Silnik:** Unity 6 (6000.6.0f1), URP 2D, TextMeshPro, Input System
**Platforma:** Windows (Desktop)

---

## Spis treści

1. [Fabuła](#fabuła)
2. [Tryby gry](#tryby-gry)
3. [Jak się gra](#jak-się-gra)
4. [Ukryte prawdy o pasażerach](#ukryte-prawdy-o-pasażerach)
5. [Dokumenty i tryb inspekcji](#dokumenty-i-tryb-inspekcji)
6. [Rozmowa z pasażerem](#rozmowa-z-pasażerem)
7. [Statystyki, umiejętności i stres](#statystyki-umiejętności-i-stres)
8. [Pociąg i wydarzenia](#pociąg-i-wydarzenia)
9. [Zakończenia](#zakończenia)
10. [Menu, Kodeks, osiągnięcia, ustawienia, zapis](#menu-kodeks-osiągnięcia-ustawienia-zapis)
11. [Sterowanie](#sterowanie)
12. [Uruchomienie i budowanie .exe](#uruchomienie-i-budowanie-exe)
13. [Struktura projektu](#struktura-projektu)
14. [Rozwiązywanie problemów](#rozwiązywanie-problemów)
15. [Autorzy](#autorzy)

---

## Fabuła

Jest 13 listopada 1998 roku. Zaczynasz pracę jako konduktor na peronie stacji, z której odjeżdża pociąg linii 13. Dostajesz zasady, stempel i listę pasażerów. Zasady zmieniają się z nocy na noc, a to, co uznajesz za pewne, powoli przestaje być pewne. W Rejestrze widnieją ludzie, którzy nigdy nie istnieli. Na peronie stoją ludzie, którzy nie żyją. Ktoś zna twoje nazwisko, a numer twojej służbowej odznaki, K-13-0013, wraca w miejscach, w których nie powinien.

Kampania ma **12 nocy w 7 aktach**:

| Akt | Tytuł |
|---|---|
| 1 | Zmiana |
| 2 | Złe nazwiska |
| 3 | Martwy peron |
| 4 | Linia 13 |
| 5 | Konduktor |
| 6 | Ostatni pasażer |
| 7 | Ostatni peron |

Postacie wracają: Anna, Marek, Lena, inspektor Kruk, Piotr, Człowiek w Szarym Płaszczu i człowiek bez dokumentów. Ich losy zależą od twoich wcześniejszych decyzji (system flag fabularnych).

## Tryby gry

- **STORY MODE** - kampania: 12 nocy, każda z własną zasadą, briefingiem, nowymi pasażerami, wydarzeniami i dokumentami. Pięć zakończeń.
- **NIGHT SHIFT** - nieskończona, proceduralna zmiana. Z każdym poziomem więcej fałszerstw, anomalii, dokumentów i wydarzeń, a mniej czasu na decyzję. Zapisywane są: rekord punktów, najlepszy poziom i najdłuższa seria.
- **CONTINUE** - wznawia kampanię z ostatniego zapisu.

## Jak się gra

Każda noc to **13 pasażerów**. Dla każdego:

1. Pasażer podchodzi do okienka, a jego dokumenty lądują na biurku.
2. Oglądasz dokumenty, w razie potrzeby wchodzisz w tryb inspekcji i rozmawiasz z pasażerem.
3. Decydujesz: **WPUŚĆ** (stempel zielony) albo **ODMÓW** (stempel czerwony).
4. Dostajesz informację zwrotną. We wczesnych nocach (akty 1-3, w Night Shift poziomy 1-2) gra pokazuje, kim pasażer naprawdę był. Później komunikaty są niejednoznaczne i sam musisz wyciągać wnioski.

Każda noc ma zasadę dnia (np. "wpuszczaj tylko żywych" albo "odmawiaj osobom bez ważnego biletu"). Zasada mówi, kogo wolno wpuścić, ale bardzo szybko przestaje wystarczać.

Po nocy dostajesz **ekran wyników** z animowanymi licznikami: pasażerowie, poprawne decyzje, błędy, odmowy, wpuszczeni, najdłuższa seria, dyscyplina, sumienie, stres, XP, wynik zmiany i złamane zasady. Jeśli noc się nie uda (za duży stres, zniszczony pociąg, zbyt wiele błędów), możesz ją powtórzyć.

## Ukryte prawdy o pasażerach

Gra **nigdy** nie mówi wprost, kim jest pasażer. Każdy z nich ma jedną z ośmiu ukrytych prawd:

| Prawda | Znaczenie |
|---|---|
| Żywy | Dokumenty się zgadzają, nic nie jest nie tak. |
| Martwy | Rejestr lub akt zgonu mówi, że osoba nie żyje. |
| Nieistniejący | Nie ma go w rejestrach, a dane są sprzeczne. |
| Zmieniony | Dane lub wygląd zostały zmodyfikowane. |
| Pętla | Ten sam człowiek wraca w kółko. |
| Impostor | Podszywa się pod kogoś innego. |
| Echo | Powtórzenie kogoś, kto już tu był. |
| Nieznany | Coś, czego system nie potrafi nazwać. |

Wskazówki są zawsze zapisane w dokumentach lub w rozmowie, więc każdego pasażera da się rozszyfrować, ale trzeba uważnie patrzeć. Martwi przestają oddychać, nieistniejący nie mają cienia, a światło potrafi zmienić się w obecności kogoś nienaturalnego.

## Dokumenty i tryb inspekcji

**9 dokumentów** odblokowuje się stopniowo w kolejnych nocach: bilet, dowód osobisty, baza kolejowa, rejestr, manifest, karta medyczna, akt zgonu, historia podróży i rozkazy.

**Tryb inspekcji** (przycisk INSPECT po prawej albo klik w dokument):

- przeciąganie dokumentów po biurku,
- powiększanie i obracanie,
- porównywanie dwóch dokumentów obok siebie,
- oznaczanie podejrzanych pól,
- skan mikrotekstu,
- sprawdzanie podpisu, zdjęcia, daty i numeru,
- **terminal bazy danych** do sprawdzania danych w rejestrze.

## Rozmowa z pasażerem

Dostępnych jest od 4 do 6 pytań (liczba zależy od umiejętności Przesłuchanie). Pytania kontekstowe pojawiają się tylko wtedy, gdy dokumenty dają do nich powód. Pasażerowie kłamią, mówią półprawdy, wymigują się od odpowiedzi i czasem sami zaczynają rozmowę. Tempo pisania tekstu ustawiasz w opcjach, a SPACJA lub klik pomija animację.

## Statystyki, umiejętności i stres

**Statystyki** (kompaktowy HUD po lewej, pełny panel pod **TAB**):

- **Dyscyplina** i **Sumienie** (0-10), często sobie przeciwstawne,
- **Stres** (0-100),
- **Reputacja** (0-100),
- **Autorytet** = poziom × 8 + reputacja / 5,
- **Integralność pociągu**,
- **Wynik zmiany**.

**5 umiejętności** (poziomy 1-10, zdobywasz XP): Obserwacja, Dokumenty, Przesłuchanie, Opanowanie, Autorytet. Wyższy poziom daje więcej pytań, łatwiejszą inspekcję i większą odporność na stres.

**Stres** zmienia grę: drży ekran, migoczą latarnie, tekst się zniekształca, słychać szepty i oddech. Efekty można ograniczyć w ustawieniach (trzęsienie ekranu, efekty grozy).

## Pociąg i wydarzenia

Pociąg jest osobnym bohaterem. Ma pięć parametrów: **integralność, temperaturę, prąd, ciśnienie i sygnał**. Potrafi zgasnąć, migotać, otworzyć drzwi w trakcie jazdy albo pokazać zły numer linii.

**29 wydarzeń** (26 losowych i 3 fabularne), m.in.: awaria światła, pukanie z wagonu 13, zatrzymany zegar, 14 pasażerów, zdjęcie konduktora na cudzym dowodzie, zmiana dokumentu na oczach gracza, radio z nieznanego nadajnika, teczka konduktora i terminal Rejestru, a od wersji 1.10 także pies dróżnika, telefon z przeciętym kablem, nadgodziny przy towarowym i zasłabnięcie na peronie. Wiele z nich to wybory moralne, które ustawiają flagi, stres, XP i wpisy w Kodeksie.

## Zakończenia

Pięć zakończeń, zależnych od decyzji z całej kampanii:

- **A - Rozkazy:** wykonałeś rozkazy do końca i nie wszedłeś do pociągu.
- **B - Złamany system:** skasowałeś Rejestr.
- **C - Prawda:** odnalazłeś ukryty rejestr, spotkałeś konduktora i twoje sumienie przeważyło nad dyscypliną.
- **D - Część Linii 13:** wpuściłeś samego siebie i stałeś się częścią pociągu.
- **Sekretne:** przywróciłeś Rejestr, odnalazłeś ukryty rejestr i pomogłeś co najmniej czterem postaciom.

W ostatniej nocy, po 12 zwykłych pasażerach, na peronie zostaje jeden: ty. Napis "PASAŻERÓW POZOSTAŁO: 1", status: NIEZNANY.

## Menu, Kodeks, osiągnięcia, ustawienia, zapis

- **Menu główne:** filmowe intro (pociąg wjeżdża na stację, logo LINIA 13) oraz ukryte sekrety, jeśli chwilę poczekasz (sylwetka na peronie, otwarte drzwi w pociągu, migotanie świateł i licznik "PASAŻERÓW: 13 → 14").
- **Kodeks:** 8 kategorii, wpisy odblokowują się w trakcie gry, zablokowane pokazują "???".
- **Osiągnięcia:** 44 sztuki, w tym sekretne ukryte pod "???".
- **Pauza (ESC):** Kontynuuj, Kodeks, Ustawienia, Powtórz noc, Menu główne. Powtórz noc i Menu wymagają drugiego kliknięcia jako potwierdzenia.
- **Ustawienia:** głośność główna, muzyki i efektów, pełny ekran, rozdzielczość, język, trzęsienie ekranu, efekty grozy, tempo tekstu.
- **Zapis:** plik JSON `ostatni_peron_save.json` w folderze `Application.persistentDataPath`. Zapis jest atomowy (z kopią `.bak`), więc awaria w trakcie zapisu nie psuje postępów.

## Sterowanie

| Klawisz / akcja | Funkcja |
|---|---|
| Mysz | przeciąganie dokumentów, wybór pytań, klikanie przycisków |
| **TAB** | pełny panel statusu |
| **ESC** | pauza albo zamknięcie otwartego panelu |
| **SPACJA** | pomija animację pisania tekstu |
| Przycisk INSPECT | tryb inspekcji dokumentów |
| Przycisk STATUS | panel statusu (to samo co TAB) |

## Uruchomienie i budowanie .exe

**Uruchomienie w edytorze**

1. Otwórz folder projektu w Unity Hub (Unity 6, wersja 6000.6.0f1).
2. Poczekaj na kompilację skryptów. W Console nie może być czerwonych błędów.
3. Otwórz scenę `Assets/Scenes/MainMenu.unity` i naciśnij Play.

**Budowanie**

1. Z górnego menu wybierz **Ostatni Peron > Build Windows (Desktop)**.
2. Narzędzie samo zbuduje sceny `MainMenu` (indeks 0) i `Peron` (indeks 1) i wygeneruje plik `.exe` w wybranym folderze.
3. Do znajomych wysyłaj cały folder z buildem (plik `.exe`, folder `_Data` i reszta), najlepiej spakowany do ZIP.

Ręcznie: **File > Build Profiles**, dodaj obie sceny (MainMenu pierwsza), wybierz Windows i kliknij Build.

## Struktura projektu

```
Assets/
  Scenes/              MainMenu, Peron
  Scripts/
    Core/              zapis (SaveSystem, SaveData), stan gry, zdarzenia, raport zmiany
    Story/             noce, postacie, flagi fabularne, zakończenia, tryb nieskończony
    Documents/         dokumenty i inspektor
    Dialogue/          rozmowy z pasażerami
    Horror/            stres i anomalie
    Train/             system pociągu
    Progression/       umiejętności, statystyki, Kodeks, osiągnięcia
    Events/            biblioteka wydarzeń
    UI/                panele interfejsu (wyniki, Kodeks, osiągnięcia, powiadomienia)
    World/             oświetlenie i pixel-art
    Editor/            narzędzie budowania
    (katalog główny)   GameManager, MainMenu, pasażerowie, dźwięk, ustawienia, pauza
```

Zasady projektu: dane oddzielone od logiki (noce, pasażerowie i wydarzenia opisane danymi), teksty przez `Loc.T("PL", "EN")` (ukraiński z tabeli `Localization/UkStrings*.cs`, kluczem jest tekst polski) albo `Loc.T("PL", "EN", "UA")` dla zdań składanych w trakcie gry (płeć pasażera, liczebniki), brak zewnętrznych assetów (grafika i dźwięk generowane w kodzie).

## Rozwiązywanie problemów

- **Nie ma menu "Ostatni Peron"** - skrypty się nie skompilowały. Sprawdź Console i popraw czerwone błędy.
- **Ostrzeżenia CS0618** - to tylko ostrzeżenia o przestarzałych funkcjach, nie blokują budowania.
- **Dokumenty na biurku po zmianie języka** - zmieniają język dopiero przy następnym pasażerze.
- **Reset zapisu** - usuń plik `ostatni_peron_save.json` z `persistentDataPath`.

## Autorzy

Illia (iansky), Eryk (erykd), Emilia

---

<a name="english"></a>

# THE LAST PLATFORM (English)

> *Passengers remaining: 1.*

A pixel-art psychological horror, mystery and narrative-management game in the spirit of *Papers, Please* and *Death and Taxes*. You are the conductor of the night train **Line 13**. Every night **13 people** wait on the platform. You check their documents, talk to them, hunt for anomalies and decide: **ADMIT** or **DENY**.

The game is fully playable in Polish, English and Ukrainian (switch in the main menu or in settings). All graphics, sound and music are generated in code, so the project contains no external art or audio files.

**Version:** full overhaul (19 September 2026)
**Engine:** Unity 6 (6000.6.0f1), URP 2D, TextMeshPro, Input System
**Platform:** Windows (Desktop)

## Story

It is 13 November 1998. You start as a conductor on a platform where the Line 13 train departs. You get rules, a stamp and a passenger list. The rules change from night to night, and what you took for certain slowly stops being certain. The Registry lists people who never existed. People who are dead stand on the platform. Someone knows your name, and your badge number, K-13-0013, keeps appearing where it should not.

The campaign has **12 nights in 7 acts**: The Shift, Wrong Names, Dead Platform, Line 13, The Conductor, The Last Passenger, The Last Platform. Recurring characters (Anna, Marek, Lena, Inspector Kruk, Piotr, the Man in the Grey Coat and the man without papers) react to your earlier choices through a story-flag system.

## Modes

- **STORY MODE** - the campaign: 12 nights, each with its own rule, briefing, new passengers, events and documents. Five endings.
- **NIGHT SHIFT** - an endless, procedurally generated shift. Each level adds more forgeries, anomalies, documents and events, and less time to decide. Your high score, best level and best streak are saved.
- **CONTINUE** - resumes the campaign from the latest save.

## How to play

Each night has **13 passengers**. For each one:

1. The passenger steps up to the window and their documents land on the desk.
2. You examine the documents, enter Inspect mode if needed, and question the passenger.
3. You decide: **ADMIT** (green stamp) or **DENY** (red stamp).
4. You get feedback. In early nights (acts 1-3, or Night Shift levels 1-2) the game reveals who the passenger truly was. Later the messages are ambiguous and you must draw your own conclusions.

Every night has a rule of the day (for example "admit only the living"). The rule tells you whom you may admit, but it quickly stops being enough.

After each night a **results screen** shows animated counters: passengers, correct decisions, mistakes, denied, admitted, best streak, discipline, conscience, stress, XP, shift score and rules broken. If the night fails (too much stress, a wrecked train, too many mistakes) you can retry it.

## Hidden truths

The game **never** tells you what a passenger is. Each one has one of eight hidden truths: Living, Dead, Non-Existent, Altered, Loop, Impostor, Echo, or Unknown (something the system cannot name). The clues are always in the documents or in the conversation, so every passenger can be figured out, but you have to look carefully. The dead stop breathing, the non-existent cast no shadow, and the light may change around someone unnatural.

## Documents and Inspect mode

**9 documents** unlock gradually over the nights: ticket, ID card, railway database, registry, manifest, medical card, death certificate, travel history and orders.

**Inspect mode** (the INSPECT button on the right, or click a document) lets you drag documents around, zoom and rotate them, compare two documents side by side, mark suspicious fields, scan microtext, check the signature, photo, date and number, and query the **database terminal**.

## Dialogue

You get 4 to 6 questions (the count depends on your Interrogation skill). Contextual questions appear only when the documents give a reason. Passengers lie, tell half-truths, dodge questions and sometimes start talking on their own. Typewriter speed is adjustable, and SPACE or a click skips the animation.

## Stats, skills and stress

**Stats** (compact HUD on the left, full panel on **TAB**): Discipline and Conscience (0-10), Stress (0-100), Reputation (0-100), Authority (= level × 8 + reputation / 5), Train Integrity and Shift Score.

**5 skills** (levels 1-10, earned through XP): Observation, Documents, Interrogation, Composure, Authority. Higher levels give more questions, easier inspection and better stress resistance.

**Stress** changes the game: the screen shakes, lamps flicker, text distorts, and you hear whispers and breathing. You can tone these effects down in settings (screen shake, horror effects).

## The train and events

The train is a character of its own, with five parameters: **integrity, temperature, electricity, pressure and signal**. It can go dark, flicker, open its doors mid-ride or display the wrong line number.

**18 events** (15 random, 3 scripted), among them: a light failure, knocking from car 13, a stopped clock, 14 passengers, the conductor's photo on someone else's ID, a document changing before your eyes, a radio from an unknown transmitter, the conductor's file and the Registry terminal. Many are moral choices that set flags, stress, XP and Codex entries.

## Endings

Five endings, driven by decisions across the whole campaign:

- **A - Orders:** you followed orders to the end and never boarded the train.
- **B - Broken System:** you erased the Registry.
- **C - The Truth:** you found the hidden registry, met the conductor, and your conscience outweighed your discipline.
- **D - Part of Line 13:** you admitted yourself and became part of the train.
- **Secret:** you restored the Registry, found the hidden registry and helped at least four characters.

On the final night, after 12 regular passengers, one person remains: you. "PASSENGERS REMAINING: 1", status: UNKNOWN.

## Menu, Codex, achievements, settings, save

- **Main menu:** a cinematic intro (the train pulls in, the LINE 13 logo) and hidden secrets if you wait (a silhouette on the platform, an open train door, flickering lights and a "PASSENGERS: 13 → 14" counter).
- **Codex:** 8 categories; entries unlock as you play, locked ones show "???".
- **Achievements:** 28 in total, secret ones hidden as "???".
- **Pause (ESC):** Resume, Codex, Settings, Restart Night, Main Menu. Restart Night and Main Menu ask for a second click to confirm.
- **Settings:** master, music and SFX volume, fullscreen, resolution, language, screen shake, horror effects, text speed.
- **Save:** a JSON file `ostatni_peron_save.json` in `Application.persistentDataPath`. Writes are atomic (with a `.bak` copy), so a crash mid-save does not corrupt your progress.

## Controls

| Key / action | Function |
|---|---|
| Mouse | drag documents, pick questions, click buttons |
| **TAB** | full status panel |
| **ESC** | pause or close the open panel |
| **SPACE** | skip the typewriter |
| INSPECT button | document inspection mode |
| STATUS button | status panel (same as TAB) |

## Running and building the .exe

**Run in the editor**

1. Open the project folder in Unity Hub (Unity 6, version 6000.6.0f1).
2. Wait for scripts to compile. The Console must have no red errors.
3. Open `Assets/Scenes/MainMenu.unity` and press Play.

**Build**

1. From the top menu choose **Ostatni Peron > Build Windows (Desktop)**.
2. The tool builds the `MainMenu` (index 0) and `Peron` (index 1) scenes and produces the `.exe` in the folder you pick.
3. When sharing, send the whole build folder (the `.exe`, the `_Data` folder and the rest), ideally zipped.

Manual route: **File > Build Profiles**, add both scenes (MainMenu first), select Windows and click Build.

## Project structure

```
Assets/
  Scenes/              MainMenu, Peron
  Scripts/
    Core/              save (SaveSystem, SaveData), game state, events, shift report
    Story/             nights, cast, story flags, endings, endless mode
    Documents/         documents and the inspector
    Dialogue/          passenger conversations
    Horror/            stress and anomalies
    Train/             train system
    Progression/       skills, stats, Codex, achievements
    Events/            event library
    UI/                UI panels (results, Codex, achievements, toasts)
    World/             lighting and pixel art
    Editor/            build tool
    (root)             GameManager, MainMenu, passengers, sound, settings, pause
```

Design rules: data separated from logic (nights, passengers and events are described as data), all text through `Loc.T("PL", "EN")` (Ukrainian comes from the table in `Localization/UkStrings*.cs`, keyed by the Polish text) or `Loc.T("PL", "EN", "UA")` for sentences built at run time (passenger gender, plurals), no external assets (graphics and audio generated in code).

## Troubleshooting

- **No "Ostatni Peron" menu** - the scripts did not compile. Check the Console and fix the red errors.
- **CS0618 warnings** - only deprecation warnings, they do not block the build.
- **Desk documents after a language switch** - they change language at the next passenger.
- **Reset the save** - delete `ostatni_peron_save.json` from `persistentDataPath`.

## Authors

Illia (iansky), Eryk (erykd), Emilia

---

<a name="українська"></a>

# ОСТАННІЙ ПЕРОН (українською)

**PL** | [EN](#english) | **UA**

Психологічний хорор-симулятор провідника на залізничній станції. Ви — провідник Лінії 13, ніч за ніччю перевіряєте документи пасажирів, ставите питання, а тоді ставите печатку: **ПРОПУСТИТИ** або **ВІДМОВИТИ**. Правила змінюються щоночі, а пасажири не завжди є тими, ким здаються: серед них є живі, мертві, ті, кого немає в Реєстрі, самозванці, відлуння — і хтось, кого система не може назвати.

## Мова гри

Гра повністю доступна трьома мовами: польською, англійською та українською. Мову можна змінити в головному меню (кнопки PL / EN / UA у правому верхньому куті) або в налаштуваннях. Під час першого запуску вибирається мова системи (польська, українська, інакше англійська).

Українська версія враховує рід, число та відмінки: репліки пасажирів узгоджуються зі статтю пасажира (він / вона), числівники змінюють форму іменників (1 секунда, 2 секунди, 5 секунд), а до всіх імен, міст і станцій підібрано українські відповідники. Звертання до гравця — на «ви».

Шрифт: якщо шрифт TextMeshPro не містить кирилиці, гра автоматично додає системний шрифт із кирилицею (`Localization/LocFont.cs`).

## Збірка

Дивіться розділи вище: Unity 6, сцена `Assets/Scenes/MainMenu.unity`, меню **Ostatni Peron → Build Windows (Desktop)**.
