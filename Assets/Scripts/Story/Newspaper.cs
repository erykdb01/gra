using System;
using System.Collections.Generic;
using UnityEngine;

// The morning paper "Kurier Nocny" (like the newspaper in Papers, Please / Death and Taxes):
// headlines react to the story flags, the family and the previous night.
public class Headline
{
    public string pl, en, subPl, subEn;
    public int priority;
    public Func<int, bool> cond;     // night index -> show?
    public string Text { get { return Loc.T(pl, en); } }
    public string Sub { get { return Loc.T(subPl, subEn); } }
}

public static class Newspaper
{
    static readonly List<Headline> pool = new List<Headline>();

    static void H(int prio, string pl, string en, string subPl, string subEn, Func<int, bool> when_)
    {
        pool.Add(new Headline { priority = prio, pl = pl, en = en, subPl = subPl, subEn = subEn, cond = when_ });
    }

    static bool F(string f) { return StoryFlags.Has(f); }
    static StoryProgress S { get { return SaveSystem.Data.story; } }

    static void Build()
    {
        if (pool.Count > 0) return;

        // ---- fixed story beats (by night index of the night that is about to start) ----
        H(85, "NOWY KONDUKTOR NA LINII 13", "NEW CONDUCTOR ON LINE 13",
            "Dyrekcja Kolei zapewnia: \"Linia działa bez zarzutu od 1987 roku\".", "The Railway Directorate assures: \"The line has run flawlessly since 1987\".", n => n == 1);
        H(90, "PLAGA FAŁSZYWYCH BILETÓW", "A PLAGUE OF FORGED TICKETS",
            "Policja kolejowa: bilety na cudze nazwiska krążą po dworcach w całym województwie.", "Railway police: tickets in other people's names circulate at stations across the province.", n => n == 1);
        H(90, "URZĄD STANU CYWILNEGO: \"BRAK ZGŁOSZEŃ\"", "REGISTRY OFFICE: \"NO REPORTS\"",
            "Mieszkańcy pytają o krewnych, których nie ma w księgach. Urzędnicy rozkładają ręce.", "Residents ask about relatives missing from the books. The clerks shrug.", n => n == 2);
        H(90, "INSPEKTOR DYREKCJI W DRODZE", "DIRECTORATE INSPECTOR ON HIS WAY",
            "\"Każde uchybienie zostanie zapisane\", zapowiada rzecznik kolei.", "\"Every lapse will be recorded\", announces the railway spokesman.", n => n == 3);
        H(90, "DYREKCJA: ZMARLI MAJĄ PRAWO DO PRZEJAZDU", "DIRECTORATE: THE DEAD MAY TRAVEL",
            "Nowe rozporządzenie wchodzi w życie dziś o północy. Szczegółów nie podano.", "A new regulation comes into force at midnight. No details were given.", n => n == 4);
        H(90, "BAZY DANYCH SOBIE PRZECZĄ", "THE DATABASES CONTRADICT EACH OTHER",
            "Informatycy kolei: \"To nie błąd systemu. Ktoś poprawia wpisy ręcznie\".", "Railway IT: \"It is not a system error. Someone is correcting entries by hand\".", n => n == 5);
        H(90, "PUKANIE Z ZAJEZDNI", "KNOCKING FROM THE DEPOT",
            "Dróżnicy skarżą się na hałas z wagonu, którego nie ma w ewidencji.", "Linemen complain about noise from a car that is not on the books.", n => n == 6);
        H(90, "\"POCIĄG NAS SŁUCHA\" - MÓWIĄ PASAŻEROWIE", "\"THE TRAIN LISTENS TO US\", SAY PASSENGERS",
            "Psychologowie apelują o spokój i więcej snu.", "Psychologists call for calm and more sleep.", n => n == 7);
        H(90, "ZEGARY W MIEŚCIE CHODZĄ DO TYŁU", "CITY CLOCKS RUN BACKWARDS",
            "Zegarmistrzowie bezradni. \"Mechanizm jest sprawny. To czas jest zepsuty\".", "Watchmakers helpless. \"The mechanism is fine. It is time that is broken\".", n => n == 8);
        H(90, "KIM JEST K-13-0013?", "WHO IS K-13-0013?",
            "Numer pojawia się na murach, w rozkładach jazdy i na nekrologach.", "The number appears on walls, in timetables and in obituaries.", n => n == 9);
        H(90, "DYREKCJA MILCZY", "THE DIRECTORATE IS SILENT",
            "Od wczoraj żaden telefon w gmachu Dyrekcji nie odpowiada.", "Since yesterday no telephone in the Directorate building answers.", n => n == 10);
        H(95, "OSTATNI KURS LINII 13", "THE LAST RUN OF LINE 13",
            "Gazeta ukaże się jutro bez tej strony.", "Tomorrow's paper will appear without this page.", n => n == 11);

        // ---- reactions to the player's choices ----
        H(70, "ZMARŁY WIDZIANY W POCIĄGU", "DEAD MAN SEEN ON THE TRAIN",
            "Wdowa z Radomia twierdzi, że mąż pomachał jej z okna wagonu. Pochowano go w marcu.", "A widow from Radom says her husband waved to her from a carriage window. He was buried in March.", n => F(Flag.AdmittedDead) && n >= 2);
        H(65, "KONDUKTOR PRZYŁAPANY NA ŁAPÓWCE?", "CONDUCTOR CAUGHT TAKING BRIBES?",
            "Dyrekcja wszczyna postępowanie. Nazwiska nie podano. Jeszcze.", "The Directorate opens proceedings. No name was given. Yet.", n => S.lastBribes > 0);
        H(60, "\"NIE DA SIĘ GO PRZEKUPIĆ\"", "\"HE CANNOT BE BOUGHT\"",
            "Pasażerowie chwalą konduktora z peronu 13. Inni klną na niego pod nosem.", "Passengers praise the conductor of platform 13. Others curse him under their breath.", n => S.bribesRefused >= 3 && S.bribesTaken == 0);
        H(62, "SKARGI NA PERON 13", "COMPLAINTS ABOUT PLATFORM 13",
            "Wczorajszej nocy konduktor popełnił kilka błędów. Dyrekcja: \"Wyciągniemy konsekwencje\".", "Last night the conductor made several mistakes. The Directorate: \"There will be consequences\".", n => S.lastMistakes >= 3);
        H(55, "WZOROWA ZMIANA NA PERONIE 13", "MODEL SHIFT ON PLATFORM 13",
            "Ani jednego uchybienia. Dyrekcja rozważa premię.", "Not a single lapse. The Directorate is considering a bonus.", n => n >= 1 && S.lastMistakes == 0);
        H(68, "TRAGEDIA PRZY KOLEJOWEJ", "TRAGEDY ON KOLEJOWA STREET",
            "W kamienicy pod numerem 13 zmarła kobieta. Sąsiedzi: \"Od tygodni nie było tam ciepła\".", "A woman died in the tenement at number 13. Neighbours: \"There has been no heat there for weeks\".", n => S.lastDeaths > 0 && !F(Flag.SawEmptyHome));
        H(58, "EKSMISJE W ZIMIE", "EVICTIONS IN WINTER",
            "Administracja domów kolejowych wyrzuca dłużników. Rodziny śpią w zajezdniach.", "Railway housing evicts debtors. Families sleep in depots.", n => F(Flag.Evicted));
        H(57, "GAPOWICZ WYRZUCONY Z POCIĄGU", "STOWAWAY THROWN OFF THE TRAIN",
            "Chłopiec bez biletu szedł pieszo wzdłuż torów do rana. Nikt go więcej nie widział.", "A boy without a ticket walked along the tracks until morning. No one has seen him since.", n => F(Flag.ThrewOutStowaway));
        H(56, "\"KONDUKTOR MNIE SCHOWAŁ\"", "\"THE CONDUCTOR HID ME\"",
            "Chłopiec, który dojechał bez biletu, opowiada o \"panu z latarnią\".", "A boy who travelled without a ticket tells of \"the man with the lantern\".", n => F(Flag.HidStowaway));
        H(54, "ZNALEZIONO PORTFEL... PUSTY", "WALLET FOUND... EMPTY",
            "Właściciel szukał go na peronie 13. Pieniądze zniknęły.", "The owner searched for it on platform 13. The money is gone.", n => F(Flag.KeptWallet));
        H(66, "WAGON 13 NIE ISTNIEJE", "CAR 13 DOES NOT EXIST",
            "Dyrekcja dementuje plotki o \"trzynastym wagonie\". Kto twierdzi inaczej, zostanie ukarany.", "The Directorate denies rumours of a \"thirteenth car\". Anyone who says otherwise will be punished.", n => F(Flag.EnteredRestrictedCar));
        H(64, "RADIO NADAJE NAZWISKA", "THE RADIO BROADCASTS NAMES",
            "Na falach średnich ktoś czyta listę pasażerów. Lista jest coraz krótsza.", "On medium wave someone reads a passenger list. The list is getting shorter.", n => F(Flag.DistrustedRailway) || F(Flag.TrustedRailway));
        H(63, "PANI ANNA WRÓCIŁA DO DOMU", "MRS ANNA CAME HOME",
            "Sąsiedzi widzieli ją na schodach z małą dziewczynką za rękę. Nikt nie wie, skąd się wzięła.", "Neighbours saw her on the stairs holding a little girl's hand. No one knows where the girl came from.", n => F(Flag.Helped("Anna")) && F(Flag.Helped("Lena")));
        H(61, "\"NIKT\" ZNÓW NA DWORCU", "\"NOBODY\" BACK AT THE STATION",
            "Bezdomny bez nazwiska twierdzi, że konduktor \"go zobaczył\".", "A homeless man without a name says the conductor \"saw him\".", n => F(Flag.Helped("Nodocs")));
        H(67, "CÓRKA KONDUKTORA NA PERONIE?", "THE CONDUCTOR'S DAUGHTER ON THE PLATFORM?",
            "Świadkowie widzieli dziewczynkę w sukience z 1987 roku. Pytała o tatę.", "Witnesses saw a girl in a dress from 1987. She was asking for her father.", n => F(Flag.MetZosia));
        H(80, "WSPOMNIENIE: KATASTROFA LINII 13", "REMEMBERED: THE LINE 13 DISASTER",
            "13 listopada 1987 skład wypadł z torów za stacją 12. Wśród ofiar matka, żona i córka kolejarza.", "On 13 November 1987 the train left the rails past station 12. Among the victims: a railwayman's mother, wife and daughter.", n => F(Flag.SawEmptyHome) || (n >= 9 && F(Flag.ReadConductorFile)));

        // 1.10
        H(59, "PIES DRÓŻNIKA ODNALEZIONY", "THE LINEMAN'S DOG FOUND",
            "Kudłaty Burek pilnuje okienka na peronie 13. Dróżnik wciąż się nie odnalazł.", "Shaggy Burek guards the booth on platform 13. The lineman is still missing.", n => F(Flag.AdoptedDog));
        H(57, "KONDUKTOR RATUJE STARUSZKĘ", "CONDUCTOR SAVES ELDERLY WOMAN",
            "Opuścił okienko, żeby pomóc nieznajomej. Dyrekcja: \"Regulamin jest regulaminem\".", "He left his booth to help a stranger. The Directorate: \"Rules are rules\".", n => F(Flag.HelpedFainted));
        H(56, "\"PATRZYŁ ZZA SZYBY\"", "\"HE WATCHED FROM BEHIND THE GLASS\"",
            "Świadkowie oburzeni: konduktor nie ruszył się, gdy kobieta upadła na peron.", "Witnesses outraged: the conductor did not move when a woman collapsed on the platform.", n => F(Flag.IgnoredFainted) && !F(Flag.HelpedFainted));
        H(60, "TELEFONY BEZ KABLI DZWONIĄ W NOCY", "PHONES WITHOUT CABLES RING AT NIGHT",
            "Poczta Polska: \"Te linie odłączono w 1987 roku\". Mieszkańcy twierdzą, że słyszą w nich bliskich.", "The post office: \"Those lines were disconnected in 1987\". Residents say they hear their loved ones on them.", n => F(Flag.AnsweredPhone));
        H(55, "TOWAROWY BEZ ŁADUNKU", "A FREIGHT TRAIN WITH NO CARGO",
            "Kolejarze, którzy obsługują nocne kursy, nie chcą mówić, co słychać w wagonach.", "Railwaymen who crew the night runs will not say what can be heard inside the cars.", n => F(Flag.TookOvertime));

        // ---- filler ----
        H(10, "MRÓZ ŚCISKA", "THE FROST TIGHTENS", "Węgiel drożeje trzeci raz w tym miesiącu.", "Coal goes up for the third time this month.", n => true);
        H(10, "CENY CHLEBA W GÓRĘ", "BREAD PRICES UP", "Kolejki przed piekarniami od piątej rano.", "Queues outside bakeries from five in the morning.", n => true);
        H(10, "MGŁA NAD TORAMI", "FOG OVER THE TRACKS", "Maszyniści jadą na pamięć. \"Ta trasa sama się prowadzi\".", "Drivers go by memory. \"This route drives itself\".", n => true);
        H(10, "ZAGINĄŁ PIES DRÓŻNIKA", "THE LINEMAN'S DOG IS MISSING", "Ostatni raz widziano go przy peronie 13. Szczekał na pusty wagon.", "Last seen near platform 13, barking at an empty car.", n => !F(Flag.AdoptedDog));
        H(10, "KONCERT CHÓRU KOLEJARZY ODWOŁANY", "RAILWAYMEN'S CHOIR CONCERT CANCELLED", "Połowa chórzystów nie pamięta, że się zapisała.", "Half the singers do not remember signing up.", n => n >= 3);
        H(10, "NA DWORCU ZNALEZIONO 13 WALIZEK", "13 SUITCASES FOUND AT THE STATION", "Wszystkie puste. Wszystkie podpisane tym samym nazwiskiem.", "All empty. All labelled with the same name.", n => n >= 5);
    }

    static readonly string[] adsPl =
    {
        "Sprzedam latarnię kolejową. Świeci tylko na żywych. Tanio.",
        "Zamienię mieszkanie przy Kolejowej na cokolwiek dalej od torów.",
        "Kupię bilet na Linię 13. Zapłacę każdą cenę. Kontakt: peron.",
        "Zgubiono: wspomnienie z 13.11. Uczciwego znalazcę prosi się o zwrot.",
        "Zegarmistrz Sowa naprawia wszystko oprócz czasu.",
        "Szukam pracy. Jestem bardzo cierpliwy. Mogę czekać latami.",
        "Kto widział moją córkę? Sukienka w kropki, 9 lat, czeka na pociąg.",
        "Wróżka. Powiem panu, czy pan jeszcze żyje. 5 zł."
    };
    static readonly string[] adsEn =
    {
        "For sale: railway lantern. Shines only on the living. Cheap.",
        "Will swap flat on Kolejowa St. for anything further from the tracks.",
        "Will buy a ticket for Line 13. Any price. Contact: the platform.",
        "Lost: a memory from 13.11. Honest finder please return.",
        "Watchmaker Sowa repairs everything except time.",
        "Seeking work. Very patient. Can wait for years.",
        "Has anyone seen my daughter? Polka-dot dress, 9 years old, waiting for a train.",
        "Fortune teller. I will tell you whether you are still alive. 5 zł."
    };

    // Picks the main headline and two smaller ones for the night that is about to start.
    public static List<Headline> For(int nightIndex)
    {
        Build();
        var ok = new List<Headline>();
        foreach (Headline h in pool) { try { if (h.cond(nightIndex)) ok.Add(h); } catch { } }
        // shuffle, then stable sort by priority
        for (int i = ok.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); Headline t = ok[i]; ok[i] = ok[j]; ok[j] = t; }
        ok.Sort((a, b) => b.priority.CompareTo(a.priority));
        if (ok.Count > 3) ok.RemoveRange(3, ok.Count - 3);
        return ok;
    }

    public static string Ad()
    {
        int i = UnityEngine.Random.Range(0, adsPl.Length);
        return Loc.T(adsPl[i], adsEn[i]);
    }
}
