using System.Collections.Generic;
using UnityEngine;

// One thing the conductor can buy in the railway kiosk. Bought once, kept for the whole campaign.
public class UpgradeDef
{
    public string id;
    public int price;
    public string namePl, nameEn, descPl, descEn;
    public string name { get { return Loc.T(namePl, nameEn); } }
    public string desc { get { return Loc.T(descPl, descEn); } }
}

// Money, citations, bribes, the family at home and the kiosk upgrades (Story Mode only).
// The conductor earns a wage for every correct decision, pays fines for mistakes, can take bribes,
// and every morning has to decide what the family gets: rent, food, heating, medicine.
public static class Economy
{
    public const int Wage = 5;             // per correct decision
    public const int Rent = 20;
    public const int Food = 15;
    public const int Heat = 10;
    public const int HeatWithStove = 4;
    public const int Medicine = 15;        // per sick person
    public const int FinePerCitation = 5;

    public static bool Active { get { return GameState.Mode == GameMode.Story; } }

    static StoryProgress S { get { return SaveSystem.Data.story; } }

    public static int Money
    {
        get { return S.money; }
        set { S.money = Mathf.Max(0, value); }
    }

    // ---------------- the night's accumulators (paid out in the morning) ----------------

    public static int NightSalary, NightFines, NightBribes, NightCitations, NightBribeCount, NightAuditFine, NightBonus;
    public static int NightHeatExtra;       // a cold snap makes heating dearer
    public static bool InspectorNight;      // bribes are found more easily
    public static readonly List<string> NightNotes = new List<string>();

    public static void BeginNight(DayConfig day, int nightIndex)
    {
        NightSalary = 0; NightFines = 0; NightBribes = 0; NightCitations = 0; NightBribeCount = 0;
        NightAuditFine = 0; NightBonus = 0; NightHeatExtra = 0;
        NightNotes.Clear();
        InspectorNight = day != null && day.act == 2 && nightIndex == 3;
        if (!Active) return;
        if (Has("thermos")) PlayerStats.Relax(10);
        if (Has("radio")) PlayerStats.Relax(4);
    }

    // ---------------- wage, citations ----------------

    public static void OnCorrect()
    {
        if (!Active) return;
        NightSalary += Wage;
    }

    // Unjudged nights: the pay still comes, nobody checks why.
    public static void OnUnjudged()
    {
        if (!Active) return;
        NightSalary += Wage;
    }

    // A mistake earns a citation. The first one of the night is only a warning.
    public static void OnMistake(string reason)
    {
        if (!Active) return;
        NightCitations++;
        int fine = NightCitations <= 1 ? 0 : FinePerCitation * (NightCitations - 1);
        NightFines += fine;
        string body = Loc.T("Upomnienie nr ", "Citation no. ") + NightCitations + ": " + reason +
                      (fine > 0 ? Loc.T("\nKara: -" + fine + " zł", "\nPenalty: -" + fine + " zł") : Loc.T("\nOstrzeżenie, bez kary.", "\nWarning, no penalty."));
        ToastUI.Show(Loc.T("UPOMNIENIE", "CITATION"), body, new Color(0.95f, 0.55f, 0.65f));
        Codex.Unlock("eco_citation", true);
    }

    // ---------------- bribes ----------------

    public static void TakeBribe(PassengerData p)
    {
        if (p == null || p.bribe <= 0) return;
        p.bribeTaken = true;
        NightBribes += p.bribe;
        NightBribeCount++;
        S.bribesTaken++;
        PlayerStats.AddConscience(-1);
        PlayerStats.AddDiscipline(-1);
        StoryFlags.Set(Flag.TookBribe);
        Codex.Unlock("eco_bribe");
        if (S.bribesTaken >= 5) AchievementSystem.Unlock("corrupt");
        if (SoundFX.I != null) SoundFX.I.Paper();
    }

    public static void RefuseBribe(PassengerData p)
    {
        if (p == null) return;
        S.bribesRefused++;
        PlayerStats.AddDiscipline(1);
        PlayerStats.AddReputation(2);
        SkillSystem.Give(Skill.Authority, 5);
        Codex.Unlock("eco_bribe", true);
        if (S.bribesRefused >= 5) AchievementSystem.Unlock("incorruptible");
    }

    // After the decision: a taken bribe may be found by the Directorate.
    public static string AfterBribeDecision(PassengerData p, bool admitted)
    {
        if (p == null || !p.bribeTaken) return null;
        if (!admitted)
        {
            PlayerStats.AddStress(4);
            PlayerStats.AddConscience(-1);
            return Loc.T("Wziąłeś pieniądze i odmówiłeś. Pasażer patrzy na ciebie tak, że to zapamiętasz.",
                         "You took the money and refused anyway. The passenger looks at you in a way you will remember.");
        }
        float chance = InspectorNight ? 0.5f : 0.22f;
        if (Has("lock")) chance *= 0.5f;
        if (Random.value < chance)
        {
            int fine = p.bribe * 2;
            NightAuditFine += fine;
            PlayerStats.AddReputation(-8);
            PlayerStats.AddStress(5);
            NightNotes.Add(Loc.T("Kontrola wykryła łapówkę od: ", "An audit found a bribe from: ") + p.DisplayName + " (-" + fine + " zł)");
            return Loc.T("Ktoś przy torach zapisuje coś w notesie. Dyrekcja się dowie.", "Someone by the tracks writes something in a notebook. The Directorate will know.");
        }
        return null;
    }

    // ---------------- upgrades ----------------

    static readonly List<UpgradeDef> upgrades = new List<UpgradeDef>();

    public static List<UpgradeDef> Upgrades
    {
        get
        {
            if (upgrades.Count == 0)
            {
                U("thermos", 25, "Termos z kawą", "Thermos of Coffee", "Na początku każdej nocy stres spada o 10.", "Stress drops by 10 at the start of every night.");
                U("radio", 20, "Radio tranzystorowe", "Transistor Radio", "Przed zmianą słyszysz wskazówkę, na kogo uważać tej nocy. Trochę mniej stresu.", "Before the shift you hear a hint about whom to watch for. A little less stress.");
                U("loupe", 30, "Lupa jubilerska", "Jeweller's Loupe", "Natychmiast +80 XP umiejętności Dokumenty.", "Instantly +80 XP in the Documents skill.");
                U("notebook", 30, "Notes konduktora", "Conductor's Notebook", "Natychmiast +80 XP umiejętności Przesłuchanie.", "Instantly +80 XP in the Interrogation skill.");
                U("uniform", 35, "Wyprasowany mundur", "Pressed Uniform", "+10 reputacji i +60 XP Autorytetu.", "+10 reputation and +60 XP of Authority.");
                U("rosary", 40, "Różaniec po babci", "Grandmother's Rosary", "Stres rośnie o 15% wolniej.", "Stress builds up 15% more slowly.");
                U("stove", 45, "Naprawiony piec kaflowy", "Repaired Tiled Stove", "Ogrzewanie mieszkania kosztuje 4 zł zamiast 10.", "Heating the flat costs 4 zł instead of 10.");
                U("lock", 25, "Zamek do szuflady", "Drawer Lock", "Kontrola o połowę rzadziej znajduje łapówki.", "Audits find bribes half as often.");
                U("rulebook", 50, "Regulamin z adnotacjami", "Annotated Rulebook", "+1 dozwolony błąd każdej nocy.", "+1 allowed mistake every night.");
            }
            return upgrades;
        }
    }

    static void U(string id, int price, string np, string ne, string dp, string de)
    {
        upgrades.Add(new UpgradeDef { id = id, price = price, namePl = np, nameEn = ne, descPl = dp, descEn = de });
    }

    public static bool Has(string id) { return Active && S.upgrades != null && S.upgrades.Contains(id); }

    public static bool Buy(UpgradeDef u)
    {
        if (u == null || S.upgrades.Contains(u.id) || Money < u.price) return false;
        Money -= u.price;
        S.upgrades.Add(u.id);
        switch (u.id)
        {
            case "loupe": SkillSystem.Give(Skill.Documents, 80); break;
            case "notebook": SkillSystem.Give(Skill.Interrogation, 80); break;
            case "uniform": PlayerStats.AddReputation(10); SkillSystem.Give(Skill.Authority, 60); break;
        }
        Codex.Unlock("loc_kiosk", true);
        if (S.upgrades.Count >= 5) AchievementSystem.Unlock("shopper");
        SaveSystem.Save();
        return true;
    }

    public static int MistakeBonus { get { return Has("rulebook") ? 1 : 0; } }
    public static float StressFactor { get { return Has("rosary") ? 0.85f : 1f; } }
    public static int HeatCost { get { return (Has("stove") ? HeatWithStove : Heat) + NightHeatExtra; } }

    // The radio's hint: the most common forbidden kind of passenger tonight.
    public static string RadioHint(DayConfig day)
    {
        if (!Has("radio") || day == null) return null;
        int best = -1; float bw = 0f;
        for (int i = 0; i < day.w.Length; i++)
        {
            if (day.allow[i]) continue;
            if (day.w[i] > bw) { bw = day.w[i]; best = i; }
        }
        if (best < 0) return null;
        string tip;
        switch ((PassengerTruth)best)
        {
            case PassengerTruth.Dead: tip = Loc.T("zmarłych. Brak oddechu, akt zgonu, status w bazie.", "the dead. No breath, a death record, the status in the database."); break;
            case PassengerTruth.NonExistent: tip = Loc.T("nieistniejących. Brak cienia, brak wpisu w Rejestrze.", "the non-existent. No shadow, no Registry entry."); break;
            case PassengerTruth.Impostor: tip = Loc.T("podszywaczy. Porównuj zdjęcie z twarzą.", "impostors. Compare the photo with the face."); break;
            case PassengerTruth.Altered: tip = Loc.T("poprawionych danych. Jedna litera różnicy między bazą a Rejestrem.", "altered data. One letter of difference between the database and the Registry."); break;
            case PassengerTruth.Loop: tip = Loc.T("dat z przyszłości. Sprawdzaj daty na biletach i w historii podróży.", "dates from the future. Check the dates on tickets and in travel history."); break;
            case PassengerTruth.Echo: tip = Loc.T("ech. Mówią cudzymi zdaniami i są lekko przezroczyste.", "echoes. They speak in other people's sentences and are slightly see-through."); break;
            case PassengerTruth.Unknown: tip = Loc.T("czegoś bez nazwy. Jeśli dokumenty milczą, ufaj oczom.", "something without a name. If the documents are silent, trust your eyes."); break;
            default: tip = Loc.T("fałszywych biletów.", "forged tickets."); break;
        }
        return Loc.T("RADIO: \"Dziś najwięcej kłopotów sprawią ", "RADIO: \"Tonight the most trouble will come from ") + tip + "\"";
    }

    // ---------------- the family ----------------

    public static readonly string[] FamilyPl = { "Ewa (żona)", "Zosia (córka)", "Helena (matka)" };
    public static readonly string[] FamilyEn = { "Ewa (wife)", "Zosia (daughter)", "Helena (mother)" };

    public static string MemberName(int i) { return Loc.T(FamilyPl[i], FamilyEn[i]); }

    public static bool Dead(int i) { return S.famDead[i]; }
    public static bool Sick(int i) { return !S.famDead[i] && S.famSick[i] > 0; }
    public static int AliveCount { get { int n = 0; for (int i = 0; i < 3; i++) if (!S.famDead[i]) n++; return n; } }
    public static int SickCount { get { int n = 0; for (int i = 0; i < 3; i++) if (Sick(i)) n++; return n; } }
    public static int DeadCount { get { return 3 - AliveCount; } }

    // The truth behind the flat (late story): the family has been gone for years.
    public static bool HomeRevealed { get { return StoryFlags.Has(Flag.SawEmptyHome); } }

    public static string MemberStatus(int i)
    {
        if (HomeRevealed) return Loc.T("<color=#7A8299>nie ma jej tu od 1987</color>", "<color=#7A8299>not here since 1987</color>");
        if (S.famDead[i]) return Loc.T("<color=#B05050>nie żyje</color>", "<color=#B05050>dead</color>");
        var parts = new List<string>();
        if (S.famSick[i] > 0) parts.Add(Loc.T("<color=#E07070>chora</color>", "<color=#E07070>sick</color>"));
        if (S.famHunger[i] >= 2) parts.Add(Loc.T("<color=#E0B070>głodna</color>", "<color=#E0B070>hungry</color>"));
        else if (S.famHunger[i] == 1) parts.Add(Loc.T("<color=#C8C090>niedojada</color>", "<color=#C8C090>underfed</color>"));
        if (S.famCold[i] >= 2) parts.Add(Loc.T("<color=#80B0E0>zmarznięta</color>", "<color=#80B0E0>freezing</color>"));
        else if (S.famCold[i] == 1) parts.Add(Loc.T("<color=#A0C0D8>zimno jej</color>", "<color=#A0C0D8>cold</color>"));
        if (parts.Count == 0) return Loc.T("<color=#8FD08F>w porządku</color>", "<color=#8FD08F>fine</color>");
        return string.Join(", ", parts.ToArray());
    }

    // Morning: applies what the conductor paid for. Returns notes to show (deaths, illness).
    public static List<string> ApplyHome(bool rent, bool food, bool heat, bool meds, int nightIndex)
    {
        var notes = new List<string>();
        S.lastDeaths = 0;
        if (HomeRevealed) return notes;   // nobody lives here

        if (rent) S.rentMissed = 0;
        else if (!S.evicted)
        {
            S.rentMissed++;
            if (S.rentMissed >= 2)
            {
                S.evicted = true;
                StoryFlags.Set(Flag.Evicted);
                AchievementSystem.Unlock("evicted");
                notes.Add(Loc.T("EKSMISJA. Administrator wystawił wasze rzeczy na klatkę. Mieszkacie teraz w pokoiku przy zajezdni: bez czynszu, ale też bez ogrzewania.",
                                "EVICTION. The landlord put your things out on the stairs. You now live in a little room by the depot: no rent, but no heating either."));
                PlayerStats.AddStress(10);
            }
            else notes.Add(Loc.T("Czynsz niezapłacony. Administrator ostrzega: drugi raz i wylatujecie.", "Rent unpaid. The landlord warns you: once more and you are out."));
        }

        bool canHeat = !S.evicted;
        bool lateHorror = nightIndex >= 3;
        for (int i = 0; i < 3; i++)
        {
            if (S.famDead[i]) continue;
            S.famHunger[i] = food ? 0 : S.famHunger[i] + 1;
            S.famCold[i] = (heat && canHeat) ? 0 : S.famCold[i] + 1;

            if (S.famSick[i] > 0)
            {
                if (meds) { S.famSick[i] = 0; notes.Add(MemberName(i) + Loc.T(" wraca do zdrowia.", " is getting better.")); }
                else
                {
                    S.famSick[i]++;
                    if (S.famSick[i] >= 3)
                    {
                        S.famDead[i] = true;
                        S.lastDeaths++;
                        notes.Add(Loc.T("<color=#E07070>" + MemberName(i) + " zmarła w nocy.</color>", "<color=#E07070>" + MemberName(i) + " died in the night.</color>"));
                        StoryFlags.Set(Flag.FamilyDied);
                        PlayerStats.AddStress(15);
                        PlayerStats.AddConscience(-2);
                        continue;
                    }
                }
            }
            else
            {
                bool fall = S.famHunger[i] >= 2 || S.famCold[i] >= 2 || (lateHorror && Random.value < 0.07f);
                if (fall)
                {
                    S.famSick[i] = 1;
                    notes.Add(MemberName(i) + Loc.T(" zachorowała.", " has fallen ill."));
                }
            }
            if (S.famHunger[i] >= 4)
            {
                S.famDead[i] = true;
                S.lastDeaths++;
                notes.Add(Loc.T("<color=#E07070>" + MemberName(i) + " nie przeżyła głodu.</color>", "<color=#E07070>" + MemberName(i) + " did not survive the hunger.</color>"));
                StoryFlags.Set(Flag.FamilyDied);
                PlayerStats.AddStress(15);
                PlayerStats.AddConscience(-2);
            }
        }
        if (AliveCount == 0) StoryFlags.Set(Flag.LostFamily);
        Codex.Unlock("eco_family", true);
        return notes;
    }

    // Settles the morning automatically (used when the player leaves to the main menu).
    public static void AutoSettle(int nightIndex)
    {
        Money += NightIncome;
        int left = Money;
        bool rent = !S.evicted && left >= Rent; if (rent) left -= Rent;
        bool food = left >= Food; if (food) left -= Food;
        bool heat = !S.evicted && left >= HeatCost; if (heat) left -= HeatCost;
        int medCost = SickCount * Medicine;
        bool meds = SickCount > 0 && left >= medCost; if (meds) left -= medCost;
        Money = left;
        ApplyHome(rent || S.evicted, food, heat, meds, nightIndex);
        RememberNight();
    }

    public static int NightIncome { get { return NightSalary + NightBribes + NightBonus - NightFines - NightAuditFine; } }

    public static void RememberNight()
    {
        S.lastBribes = NightBribeCount;
        S.earnedTotal += Mathf.Max(0, NightSalary + NightBonus);
        S.finesTotal += NightFines + NightAuditFine;
        if (S.money >= 150) AchievementSystem.Unlock("rich");
    }

    // A line added to the ending.
    public static string EndingEpilogue()
    {
        if (!Active) return "";
        if (HomeRevealed)
            return Loc.T("\n\nW mieszkaniu przy Kolejowej 13 od jedenastu lat nikt nie mieszka. Co miesiąc ktoś jednak płaci za nie czynsz.",
                         "\n\nNo one has lived in the flat at 13 Kolejowa Street for eleven years. Yet every month someone pays the rent.");
        if (DeadCount == 0)
            return Loc.T("\n\nEwa, Zosia i Helena czekają na ciebie z kolacją. Zawsze czekały.", "\n\nEwa, Zosia and Helena are waiting for you with supper. They always have been.");
        if (AliveCount == 0)
            return Loc.T("\n\nW mieszkaniu nie pali się już światło. Nikt nie czeka.", "\n\nThe light in the flat is out. No one is waiting.");
        return Loc.T("\n\nW domu przy stole jest jedno puste krzesło. Albo dwa.", "\n\nAt home there is one empty chair at the table. Or two.");
    }
}
