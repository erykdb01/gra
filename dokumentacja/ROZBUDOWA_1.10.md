# Ostatni Peron – rozbudowa 1.10

**Data:** 8 grudnia 2026

Ta wersja dokłada nowego towarzysza, cztery nowe wydarzenia i ich konsekwencje w gazecie, Kodeksie i osiągnięciach. Wszystkie teksty są po polsku, angielsku i ukraińsku.

## Co doszło

### 🐕 Burek, pies dróżnika (nowa mechanika)
- W drugiej nocy kampanii spod ławki wychodzi pies w kolejarskiej obroży. Możesz podzielić się z nim kanapką albo go przegonić.
- Przygarnięty Burek siada przy okienku do końca rozgrywki i **reaguje na pasażerów**:
  - merda ogonem przy żywych,
  - skomle i chowa się przy zmarłych,
  - nie zauważa nieistniejących,
  - warczy na podszywaczy, przekrzywia łeb przy zmienionych, jeży sierść przy nieznanych, ziewa przy pętli, nadstawia uszu przy echach.
- Burek reaguje tylko czasem (60%, od aktu VI już tylko 40%). Nigdy nie kłamie, ale nie sprawdza biletów, więc decyzja dalej należy do gracza.
- Przy ostatnim pasażerze Burek kładzie się przy nogach konduktora i nie patrzy w okienko.
- Działa też w trybie Nocna Zmiana (od poziomu 2).

### ☎️ Telefon w budce
- Telefon zawiadowcy dzwoni, choć ma przecięty kabel. Odbierasz albo nie.
- Po drugiej stronie: Dyrekcja, ktoś czytający listę nazwisk (z twoim na końcu) albo twój własny głos.
- Od nocy 8 dzwoni Ewa. Za to jest sekretne osiągnięcie.

### 💼 Nadgodziny
- Zawiadowca proponuje 15 zł za obsadę nocnego towarowego. Pieniądze trafiają do rachunku nocy, ale stres rośnie.
- Od nocy 7 towarowy ma trzynaście wagonów i żadnego ładunku w papierach.

### 🧓 Zasłabnięcie na peronie
- Starsza kobieta upada w kolejce. Regulamin zabrania opuszczania okienka.
- Pomoc podnosi sumienie i reputację, ale Dyrekcja może potrącić 5 zł. W nocy 10 na peronie zostaje tylko pusty płaszcz.
- Zostanie w okienku daje dyscyplinę, ale kosztuje sumienie.

### 🖤 Menu główne: alternatywki na peronie
- Na peronie w menu głównym czekają na pociąg trzy nowe pixel-artowe postacie w stylu alt:
  - fioletowe włosy z turkusowym pasmem, czarna kurtka, plecak, choker i glany,
  - turkusowy bob z grzywką, długi czarny płaszcz i torebka,
  - różowe kucyki, czarna czapka i fioletowa bluza.
- Dwie stoją razem i rozmawiają, czasem zerkają na pociąg. Trzecia stoi sama na skraju peronu. **Nie rzuca cienia i nie oddycha.** Czasem na chwilę migocze.
- Postacie powstają w kodzie jak cała reszta grafiki (nowe fryzury, glany i choker w `CharacterArt`).

### 📰 Gazeta
- 5 nowych nagłówków reaguje na nowe decyzje (pies, pomoc albo jej brak, telefon, nadgodziny).
- Nagłówek „Zaginął pies dróżnika” znika, gdy Burek jest z tobą.

### 📖 Kodeks i 🏆 osiągnięcia
- 5 nowych wpisów w Kodeksie: Burek, Pies na peronie, Telefon w budce, Nadgodziny, Zasłabnięcie.
- 5 nowych osiągnięć: Przyjaciel, Mądry pies, Samarytanin, Nadgodziny i sekretne Zamiejscowa. Razem jest ich teraz 44.

## Gdzie pojawiają się wydarzenia

| Wydarzenie | Kampania | Nocna Zmiana |
|---|---|---|
| Pies na peronie | noc 2 (zawsze, przed 4. pasażerem) | od poziomu 2 |
| Nadgodziny | noce 3, 6, 9 (losowo) | nie |
| Zasłabnięcie | noce 4, 7, 10 (losowo) | od poziomu 2 |
| Telefon | noce 5, 8, 10, 11 (losowo) | od poziomu 3 |

## Zmienione pliki
`CharacterArt.cs`, `Events/EventLibrary.cs`, `GameManager.cs`, `MainMenu.cs`, `Localization/UkStrings.cs`, `Progression/AchievementSystem.cs`, `Progression/Codex.cs`, `Story/EndlessManager.cs`, `Story/Newspaper.cs`, `Story/StoryData.cs`, `Story/StoryFlag.cs`, `Story/StoryManager.cs`, `README.md`

## Nowe pliki
`Story/Companion.cs` (Burek), `Localization/UkStrings_4.cs` (ukraińskie teksty)

Nowe pliki `.cs` dostaną swoje pliki `.meta` od Unity przy pierwszym otwarciu projektu. Zapis gry się nie zmienia: nowe decyzje są zapisywane jako zwykłe flagi fabularne, więc stare zapisy działają.
