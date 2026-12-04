# Ostatni Peron – rozbudowa 1

## Jak wgrać

1. Zrób kopię folderu `Assets/Scripts` (na wszelki wypadek).
2. Skopiuj zawartość folderu `Scripts` z tej paczki do `C:\Users\5i\gra\Assets\Scripts` i zgódź się na nadpisanie plików.
3. Otwórz projekt w Unity i poczekaj na kompilację. Jeśli w Console pojawi się czerwony błąd, wklej go Claude'owi, to go poprawi. Kod nie był kompilowany w Unity.

Pliki `.meta` zostają nietknięte. Nowe pliki (`Economy/`, `Story/Newspaper.cs`, `UI/NewspaperUI.cs`) dostaną swoje `.meta` od Unity.

## Co doszło

### Pieniądze i praca (jak w Papers, Please)
- **Pensja:** 5 zł za każdą dobrą decyzję. W nocach, w których nikt cię nie ocenia, 5 zł za każdego pasażera.
- **Upomnienia:** każdy błąd daje upomnienie. Pierwsze w nocy to tylko ostrzeżenie, a każde kolejne kosztuje więcej (5, 10, 15 zł...).
- **Łapówki:** od aktu II pasażerowie, którzy nie powinni jechać, czasem wsuwają kopertę (10–40 zł). Weź albo odsuń.
  - Wzięta koperta obniża sumienie i dyscyplinę.
  - Jeśli weźmiesz pieniądze i mimo to odmówisz, dostajesz stres.
  - Kontrola może wykryć łapówkę i zabrać dwa razy tyle.
  - W noc inspekcji (noc 4) inspektor Kruk sam sprawdza szufladę.

### Poranek w domu (nowy ekran po każdej nocy)
- **Rachunek nocy:** pensja, koperty, upomnienia, kary i premie.
- **Wydatki do wyboru:** czynsz 20 zł, jedzenie 15 zł, ogrzewanie 10 zł, lekarstwa 15 zł od każdej chorej osoby.
- **Rodzina:** Ewa (żona), Zosia (córka), Helena (matka).
  - Bez jedzenia rodzina głodnieje, a bez ogrzewania marznie.
  - Dwie noce głodu albo zimna kończą się chorobą.
  - Choroba bez lekarstw przez dwie noce zabija.
- **Eksmisja:** dwa niezapłacone czynsze z rzędu i trafiacie do pokoiku przy zajezdni. Czynszu już nie ma, ale nie da się ogrzać.
- **Kiosk kolejowy:** 9 ulepszeń na całą kampanię:
  - termos (mniej stresu),
  - radio (podpowiedź na noc),
  - lupa i notes (XP),
  - mundur,
  - różaniec (stres rośnie wolniej),
  - piec (tańsze ogrzewanie),
  - zamek do szuflady,
  - regulamin (+1 dozwolony błąd).
- **Twist horrorowy:** od nocy 9 na stole leży zdjęcie rodzinne. Odkrywa, że rodzina zginęła w katastrofie Linii 13 w dniu 13.11.1987, a ty od 11 lat płacisz za puste mieszkanie. Teksty o domu robią się coraz dziwniejsze z każdą nocą.

### Gazeta „Kurier Nocny”
- Rano przed każdą nocą (od drugiej) czytasz gazetę: nagłówek główny, dwa mniejsze i ogłoszenie drobne.
- Nagłówki reagują na twoje decyzje: wpuszczonych zmarłych, łapówki, błędy, śmierć w rodzinie, eksmisję, gapowicza, wagon 13, Annę i Lenę...
- W sumie ponad 30 nagłówków i 8 ogłoszeń.

### Nowe wydarzenia (7)
- Gapowicz, telegram z Dyrekcji, mróz, list od Zosi (późniejsze listy mają stempel z 1987), portfel pod ławką, kontrola Kruka i szyba okienka (odbicie starszego ciebie).
- Trzy z nich trafiły też do trybu Nocna Zmiana.

### Nowe postacie fabularne
- **Zosia Ostoja** (noc 10): twoja córka, zmarła. Urodzona w 1978, a wciąż ma 9 lat. Prawdziwy dylemat: regulamin mówi „odmów”.
- **Ewa Ostoja** (noc 12, ostatnia): echo twojej żony. Mówi to, co trzeba usłyszeć przed ostatnim pasażerem.

### Klimat
- Przy wysokim stresie (od aktu III) słyszysz szepty, widzisz rzeczy w szybie i latarnia mruga.
- Zakończenia dostają dopisek zależny od losu rodziny.

### Kodeks i osiągnięcia
- 14 nowych wpisów w Kodeksie i 8 nowych osiągnięć (m.in. Koperta, Nieprzekupny, Żywiciel rodziny, Puste mieszkanie, „Tato?”).

### Poprawki
- Komunikat „ale on tak prosił” uwzględnia płeć pasażera.
- TAB nie otwiera statusu nad ekranem domu ani gazety.
- Status (TAB) pokazuje oszczędności i bilans nocy, a HUD pokazuje stan konta.
- Zapis gry ma wersję 3. Stare zapisy wczytują się poprawnie i dostają 20 zł na start.

## Zmienione pliki
`Core/SaveData.cs`, `Core/SaveSystem.cs`, `DayConfig.cs`, `Events/EventLibrary.cs`, `GameManager.cs`, `HudPanel.cs`, `PassengerData.cs`, `PassengerGenerator.cs`, `Progression/AchievementSystem.cs`, `Progression/Codex.cs`, `Progression/PlayerStats.cs`, `Story/StoryCast.cs`, `Story/StoryData.cs`, `Story/StoryFlag.cs`

## Nowe pliki
`Economy/Economy.cs`, `Economy/HomeUI.cs`, `Story/Newspaper.cs`, `UI/NewspaperUI.cs`
