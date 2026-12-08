using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The random and scripted events of the night. Each event has an id, a phase (between passengers or while one
// stands at the booth) and conditions. Story nights list the events they allow (DayConfig.events);
// Night Shift picks from a pool that grows with the level.
public static class EventLibrary
{
    static readonly Color Red = new Color(0.9f, 0.35f, 0.3f);
    static readonly Color Amber = new Color(0.95f, 0.8f, 0.4f);

    // Events that need a passenger at the booth (they run after the passenger has arrived).
    public static bool NeedsPassenger(string id)
    {
        switch (id)
        {
            case "seen_before": case "remember": case "photo_you": case "doc_change": return true;
            default: return false;
        }
    }

    // Events that make sense for the given endless level.
    public static List<string> EndlessPool(int level)
    {
        var l = new List<string> { "flicker", "blackout" };
        if (level >= 2) { l.Add("knock"); l.Add("wrong_line"); l.Add("doc_change"); l.Add("door_open"); }
        if (level >= 3) { l.Add("seen_before"); l.Add("clock_stop"); l.Add("train_stop"); l.Add("radio"); }
        if (level >= 4) { l.Add("extra_person"); l.Add("vanish"); l.Add("count14"); l.Add("photo_you"); }
        if (level >= 5) { l.Add("remember"); }
        if (level >= 2) { l.Add("cold_snap"); l.Add("stowaway"); }
        if (level >= 3) { l.Add("lost_wallet"); }
        if (level >= 2) { l.Add("dog"); l.Add("fainted"); }
        if (level >= 3) { l.Add("phone"); }
        return l;
    }

    // Conditions checked just before the event runs.
    public static bool CanRun(GameContext c, string id)
    {
        switch (id)
        {
            case "photo_you":   return c.current != null && !c.current.isPlayer && DocumentSystem.Get(c.current, DocumentType.Id) != null;
            case "doc_change":  return c.current != null && !c.current.isPlayer;
            case "seen_before": return c.current != null && !c.current.isPlayer && c.current.storyId == null;
            case "remember":    return c.current != null && !c.current.isPlayer;
            case "vanish":      return c.stage != null;
            case "telegram":    return c.StoryMode;
            case "letter":      return c.StoryMode && Economy.AliveCount > 0 && !Economy.HomeRevealed;
            case "audit":       return c.StoryMode;
            case "dog":         return !StoryFlags.Has(Flag.AdoptedDog) && !StoryFlags.Has(Flag.ChasedDog);
            case "overtime":    return c.StoryMode && Economy.Active;
            default:            return true;
        }
    }

    public static IEnumerator Play(GameContext c, string id)
    {
        if (!CanRun(c, id)) yield break;
        switch (id)
        {
            case "flicker":       yield return Flicker(c); break;
            case "blackout":      yield return Blackout(c); break;
            case "knock":         yield return Knock(c); break;
            case "clock_stop":    yield return ClockStop(c); break;
            case "seen_before":   yield return SeenBefore(c); break;
            case "extra_person":  yield return ExtraPerson(c); break;
            case "count14":       yield return Count14(c); break;
            case "photo_you":     yield return PhotoYou(c); break;
            case "train_stop":    yield return TrainStop(c); break;
            case "vanish":        yield return Vanish(c); break;
            case "doc_change":    yield return DocChange(c); break;
            case "remember":      yield return Remember(c); break;
            case "wrong_line":    yield return WrongLine(c); break;
            case "door_open":     yield return DoorOpen(c); break;
            case "radio":         yield return Radio(c); break;
            case "car13":         yield return Car13(c); break;
            case "conductor_file": yield return ConductorFile(c); break;
            case "registry_terminal": yield return RegistryTerminal(c); break;
            case "stowaway":      yield return Stowaway(c); break;
            case "telegram":      yield return Telegram(c); break;
            case "cold_snap":     yield return ColdSnap(c); break;
            case "letter":        yield return Letter(c); break;
            case "lost_wallet":   yield return LostWallet(c); break;
            case "audit":         yield return Audit(c); break;
            case "mirror_booth":  yield return MirrorBooth(c); break;
            case "dog":           yield return Dog(c); break;
            case "phone":         yield return Phone(c); break;
            case "overtime":      yield return Overtime(c); break;
            case "fainted":       yield return Fainted(c); break;
        }
        if (c.RefreshHud != null) c.RefreshHud();
    }

    static void Note(string title, string body, Color col)
    {
        ToastUI.Show(title, body, col);
    }

    // ---------------- random events ----------------

    static IEnumerator Flicker(GameContext c)
    {
        c.lighting.FlickerLantern(2.2f);
        c.trainView.FlickerFor(2.2f);
        if (SoundFX.I != null) SoundFX.I.PowerDown();
        PlayerStats.AddStress(2);
        c.trainSys.AddElectricity(-6f);
        Codex.Unlock("evt_blackout", true);
        yield return new WaitForSeconds(2.2f);
        if (SoundFX.I != null) SoundFX.I.PowerUp();
    }

    static IEnumerator Blackout(GameContext c)
    {
        Note(Loc.T("ZASILANIE", "POWER"), Loc.T("Zgasły wszystkie światła.", "All the lights went out."), Amber);
        if (SoundFX.I != null) SoundFX.I.PowerDown();
        c.trainView.SetBlackout(true);
        c.horror.FreezeEffects(true);
        yield return c.lighting.Blackout(3.6f);
        c.trainView.SetBlackout(false);
        c.horror.FreezeEffects(false);
        if (SoundFX.I != null) SoundFX.I.PowerUp();
        PlayerStats.AddStress(3);
        c.trainSys.AddElectricity(-10f);
        Codex.Unlock("evt_blackout");
    }

    static IEnumerator Knock(GameContext c)
    {
        bool late = c.StoryMode && c.nightNumber >= 6;
        if (SoundFX.I != null) { if (late) SoundFX.I.KnockThirteen(); else SoundFX.I.Knock(); }
        c.horror.Bump(3f, 0.4f);
        c.trainView.Bump(0.4f);
        Codex.Unlock("evt_knock");
        yield return new WaitForSeconds(1.2f);

        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.82f));
        yield return c.overlay.Show(Loc.T("PUKANIE", "KNOCKING"),
            Loc.T("Z wnętrza pociągu ktoś puka. Trzy razy, potem cisza, potem znowu trzy razy. Rytm nie zmienia się od dłuższej chwili.",
                  "Someone is knocking from inside the train. Three times, silence, then three again. The rhythm has not changed for a while."),
            Loc.T("POSŁUCHAJ", "LISTEN"), Loc.T("ZIGNORUJ", "IGNORE"), null, false);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));

        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.ListenedToKnocking);
            AchievementSystem.Unlock("listened");
            PlayerStats.AddStress(4);
            SkillSystem.Give(Skill.Composure, 6);
            c.lighting.FlickerLantern(1.5f);
            if (SoundFX.I != null) SoundFX.I.Whisper();
            Note(Loc.T("PUKANIE", "KNOCKING"), Loc.T("Ktoś powtarza twoje imię. Cicho, za ścianą.", "Someone repeats your name. Quietly, behind the wall."), Red);
            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            PlayerStats.AddStress(1);
            SkillSystem.Give(Skill.Authority, 3);
        }
    }

    static IEnumerator ClockStop(GameContext c)
    {
        if (c.StopClock != null) c.StopClock(true);
        Codex.Unlock("evt_clock");
        Note(Loc.T("ZEGAR", "CLOCK"), Loc.T("Zegar zatrzymał się na 03:13.", "The clock has stopped at 03:13."), Amber);
        if (SoundFX.I != null) SoundFX.I.Stinger(0.3f);
        PlayerStats.AddStress(2);
        yield return new WaitForSeconds(1f);
    }

    static IEnumerator SeenBefore(GameContext c)
    {
        bool fem = c.current != null && c.current.female;
        c.dialogue.Interject(Loc.T(fem ? "\"Widziałam już pana. Wczoraj, o tej samej porze. Powiedział pan dokładnie to samo.\"" : "\"Widziałem już pana. Wczoraj, o tej samej porze. Powiedział pan dokładnie to samo.\"",
                                   "\"I have seen you before. Yesterday, at this very hour. You said exactly the same thing.\"",
                                   fem ? "«Я вже бачила вас. Учора, о цій самій порі. Ви сказали те саме слово в слово.»" : "«Я вже бачив вас. Учора, о цій самій порі. Ви сказали те саме слово в слово.»"));
        c.lighting.FlickerLantern(0.8f);
        PlayerStats.AddStress(2);
        SkillSystem.Give(Skill.Observation, 3);
        Codex.Unlock("evt_memory");
        yield return new WaitForSeconds(0.6f);
    }

    static IEnumerator ExtraPerson(GameContext c)
    {
        c.stage.ShowExtraFigure();
        if (SoundFX.I != null) SoundFX.I.Footstep();
        Note(Loc.T("PERON", "PLATFORM"), Loc.T("Na końcu kolejki stoi ktoś, kogo nie było na liście.", "Someone stands at the end of the queue who was not on the list."), Red);
        PlayerStats.AddStress(2);
        Codex.Unlock("evt_14");
        yield return new WaitForSeconds(1.5f);
    }

    static IEnumerator Count14(GameContext c)
    {
        if (c.ShowRemaining != null) c.ShowRemaining(14, 4f);
        Note(Loc.T("SYSTEM", "SYSTEM"), Loc.T("Liczba pasażerów: 14.", "Passenger count: 14."), Red);
        AchievementSystem.Unlock("fourteen");
        if (SoundFX.I != null) SoundFX.I.Stinger(0.4f);
        PlayerStats.AddStress(3);
        Codex.Unlock("evt_14");
        yield return new WaitForSeconds(4f);
    }

    static IEnumerator PhotoYou(GameContext c)
    {
        DocumentData id = DocumentSystem.Get(c.current, DocumentType.Id);
        if (id == null) yield break;
        id.photoIsPlayer = true;
        c.current.playerPhoto = true;
        if (c.RefreshPortrait != null) c.RefreshPortrait();
        if (SoundFX.I != null) SoundFX.I.Stinger(0.3f);
        c.trainView.FlickerFor(0.5f);
        PlayerStats.AddStress(2);
        Codex.Unlock("evt_photo");
        yield return new WaitForSeconds(0.8f);
    }

    static IEnumerator TrainStop(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.PowerDown();
        c.trainView.Bump(1.5f);
        c.trainView.FlickerFor(2.5f);
        c.horror.Bump(4f, 0.8f);
        c.trainSys.AddElectricity(-8f);
        Note(Loc.T("POCIĄG", "TRAIN"), Loc.T("Pociąg zatrzymał się bez sygnału. Nikt nie wie dlaczego.", "The train stopped without a signal. No one knows why."), Amber);
        PlayerStats.AddStress(2);
        Codex.Unlock("evt_stop");
        yield return new WaitForSeconds(2.5f);
        if (SoundFX.I != null) SoundFX.I.PowerUp();
    }

    static IEnumerator Vanish(GameContext c)
    {
        c.stage.VanishFromQueue();
        if (SoundFX.I != null) SoundFX.I.Whisper();
        PlayerStats.AddStress(3);
        Codex.Unlock("evt_vanish");
        yield return new WaitForSeconds(1.6f);
    }

    // The words on the ticket rearrange themselves for a moment, then return.
    static IEnumerator DocChange(GameContext c)
    {
        var t = c.ui.ticketText;
        if (t == null || string.IsNullOrEmpty(t.text)) yield break;
        string original = t.text;
        string changed = Loc.T("<b>BILET</b>\nNIE JESTEŚ TU\nNIE JESTEŚ TU\nNIE JESTEŚ TU", "<b>TICKET</b>\nYOU ARE NOT HERE\nYOU ARE NOT HERE\nYOU ARE NOT HERE");
        if (SoundFX.I != null) SoundFX.I.Whisper();
        t.text = changed;
        yield return new WaitForSeconds(1.3f);
        if (t != null) t.text = original;
        PlayerStats.AddStress(2);
        Codex.Unlock("evt_text");
    }

    static IEnumerator Remember(GameContext c)
    {
        bool fem = c.current != null && c.current.female;
        c.dialogue.Interject(Loc.T(fem ? "\"Czy pan też pamięta poprzednią noc? Bo ja pamiętam ją bardzo dokładnie. Byłam tu. Wszyscy tu byliśmy.\"" : "\"Czy pan też pamięta poprzednią noc? Bo ja pamiętam ją bardzo dokładnie. Byłem tu. Wszyscy tu byliśmy.\"",
                                   "\"Do you remember last night too? Because I remember it very clearly. I was here. We were all here.\"",
                                   fem ? "«Ви теж пам’ятаєте попередню ніч? Бо я пам’ятаю її дуже добре. Я була тут. Ми всі тут були.»" : "«Ви теж пам’ятаєте попередню ніч? Бо я пам’ятаю її дуже добре. Я був тут. Ми всі тут були.»"));
        yield return new WaitForSeconds(1.0f);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.82f));
        yield return c.overlay.Show(Loc.T("POPRZEDNIA NOC", "LAST NIGHT"),
            Loc.T("Pytanie zawisło w powietrzu. Czy naprawdę pamiętasz, co robiłeś wczoraj?", "The question hangs in the air. Do you really remember what you did yesterday?"),
            Loc.T("\"TAK, PAMIĘTAM\"", "\"YES, I REMEMBER\""), Loc.T("\"NIE, NIC\"", "\"NO, NOTHING\""), null, false);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.RememberedLastNight);
            PlayerStats.AddStress(3);
            SkillSystem.Give(Skill.Observation, 4);
        }
        else
        {
            StoryFlags.Set(Flag.ForgotLastNight);
            PlayerStats.Relax(2);
            SkillSystem.Give(Skill.Composure, 4);
        }
        Codex.Unlock("evt_memory");
    }

    static IEnumerator WrongLine(GameContext c)
    {
        string[] wrong = { "31", "1 3", "??", "14" };
        yield return c.trainSys.ShowWrongLine(wrong[Random.Range(0, wrong.Length)], 5f);
        PlayerStats.AddStress(1);
        Codex.Unlock("lore_line13");
    }

    static IEnumerator DoorOpen(GameContext c)
    {
        c.trainView.SetDoorOpen(true);
        if (SoundFX.I != null) SoundFX.I.Door();
        yield return new WaitForSeconds(4.5f);
        c.trainView.SetDoorOpen(false);
        if (SoundFX.I != null) SoundFX.I.Door();
        PlayerStats.AddStress(1);
    }

    static IEnumerator Radio(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.RadioOn(true);
        yield return new WaitForSeconds(2.5f);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.82f));
        yield return c.overlay.Show(Loc.T("RADIO", "RADIO"),
            Loc.T("Przez szum przebija się głos Dyrekcji: \"Do odwołania nie sprawdzać drugiego dokumentu. Zaufać kolei.\"",
                  "A voice from the Directorate cuts through the static: \"Until further notice do not check the second document. Trust the railway.\""),
            Loc.T("POSŁUCHAJ ROZKAZU", "OBEY THE ORDER"), Loc.T("ZIGNORUJ RADIO", "IGNORE THE RADIO"), null, false);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.TrustedRailway);
            PlayerStats.AddDiscipline(1);
            PlayerStats.AddReputation(3);
            SkillSystem.Give(Skill.Authority, 3);
        }
        else
        {
            StoryFlags.Set(Flag.DistrustedRailway);
            PlayerStats.AddConscience(1);
            PlayerStats.AddReputation(-2);
            SkillSystem.Give(Skill.Observation, 3);
        }
        if (SoundFX.I != null) SoundFX.I.RadioOn(false);
    }

    // ---------------- scripted story events ----------------

    static IEnumerator Car13(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.KnockThirteen();
        c.horror.Bump(4f, 0.6f);
        c.trainView.SetDoorOpen(true);
        c.lighting.FlickerLantern(2f);
        yield return new WaitForSeconds(1.6f);

        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.9f));
        yield return c.overlay.Show(Loc.T("WAGON 13", "CAR 13"),
            Loc.T("Ostatni wagon składu, ten z numerem, którego nie ma w rozkładzie, otworzył się sam. W środku pali się światło. Na siedzeniach leżą bilety. Wszystkie mają dzisiejszą datę i wszystkie są na nazwiska ludzi, których dziś odprawiłeś.",
                  "The last car of the train, the one with a number that is not in the timetable, opened by itself. A light is on inside. Tickets lie on the seats. All of them carry tonight's date, and all are in the names of people you processed tonight."),
            Loc.T("WEJDŹ DO WAGONU", "ENTER THE CAR"), Loc.T("ZOSTAŃ NA PERONIE", "STAY ON THE PLATFORM"), null, true);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));

        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.EnteredRestrictedCar);
            StoryFlags.Set(Flag.LearnedLine13);
            StoryFlags.Set(Flag.FoundHiddenRegistry);
            AchievementSystem.Unlock("line13");
            Codex.Unlock("loc_car13");
            Codex.Unlock("unk_hidden");
            Codex.Unlock("lore_line13");
            PlayerStats.AddStress(8);
            SkillSystem.Give(Skill.Composure, 12);
            SkillSystem.Give(Skill.Observation, 8);
            Note(Loc.T("WAGON 13", "CAR 13"),
                 Loc.T("Pod siedzeniem leży druga księga Rejestru. Twoje imię jest na pierwszej stronie.", "Under a seat lies the second book of the Registry. Your name is on the first page."), Red);
            c.trainSys.AddSignal(-15f);
            c.trainSys.AddTemperature(-12f);
        }
        else
        {
            PlayerStats.AddDiscipline(1);
            PlayerStats.Relax(3);
            SkillSystem.Give(Skill.Authority, 6);
        }
        c.trainView.SetDoorOpen(false);
        yield return new WaitForSeconds(0.4f);
    }

    static IEnumerator ConductorFile(GameContext c)
    {
        Codex.Unlock("ppl_conductor");
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.9f));
        yield return c.overlay.Show(Loc.T("TECZKA KONDUKTORA", "THE CONDUCTOR'S FILE"),
            Loc.T("Na biurku leży teczka. Nazwisko: Jan Ostoja. Numer służbowy: K-13-0013. Zatrudniony: 13.11.1987. Zwolniony: nigdy. Ostatnia adnotacja jest z dzisiaj i brzmi: \"Nie odpowiada na pytanie, kim jest\".",
                  "A file lies on the desk. Name: Jan Ostoja. Employee number: K-13-0013. Hired: 13.11.1987. Dismissed: never. The last note is from today and reads: \"Does not answer the question of who he is\"."),
            Loc.T("PRZECZYTAJ DO KOŃCA", "READ IT TO THE END"), Loc.T("ZAMKNIJ TECZKĘ", "CLOSE THE FILE"), null, true);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));

        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.ReadConductorFile);
            Codex.Unlock("unk_first");
            Codex.Unlock("unk_you");
            PlayerStats.AddStress(6);
            SkillSystem.Give(Skill.Documents, 10);
            SkillSystem.Give(Skill.Composure, 8);
            if (SoundFX.I != null) SoundFX.I.Stinger(0.5f);
            Note(Loc.T("TECZKA", "FILE"), Loc.T("Ostatnia strona jest twoim aktem zgonu. Data: dzisiaj.", "The last page is your death record. Date: today."), Red);
        }
        else
        {
            PlayerStats.Relax(2);
            PlayerStats.AddDiscipline(1);
        }
        yield return new WaitForSeconds(0.4f);
    }

    // Before the last passenger: the Registry terminal asks what to do with the book.
    static IEnumerator RegistryTerminal(GameContext c)
    {
        bool hidden = StoryFlags.Has(Flag.FoundHiddenRegistry);
        string body = Loc.T("Terminal Rejestru budzi się i wyświetla jedno pytanie: \"CO ZROBIĆ Z REJESTREM?\". Kursor miga. Pod spodem jest drugi wiersz: \"PASAŻERÓW POZOSTAŁO: 1\".",
                            "The Registry terminal wakes up and shows a single question: \"WHAT SHOULD BE DONE WITH THE REGISTRY?\". The cursor blinks. Below it is a second line: \"PASSENGERS REMAINING: 1\".");
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.92f));
        if (SoundFX.I != null) SoundFX.I.Stinger(0.4f);
        yield return c.overlay.Show(Loc.T("TERMINAL REJESTRU", "REGISTRY TERMINAL"), body,
            Loc.T("ZOSTAW, JAK JEST", "LEAVE IT AS IT IS"),
            Loc.T("WYMAŻ REJESTR", "ERASE THE REGISTRY"),
            hidden ? Loc.T("PRZYWRÓĆ WYKREŚLONYCH", "RESTORE THE STRUCK OUT") : null, true);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));

        if (c.overlay.Choice == 1)
        {
            StoryFlags.Set(Flag.ErasedRegistry);
            PlayerStats.AddStress(5);
            c.trainSys.AddSignal(-25f);
            c.trainSys.AddElectricity(-20f);
            if (SoundFX.I != null) SoundFX.I.PowerDown();
            c.trainView.FlickerFor(3f);
        }
        else if (c.overlay.Choice == 2)
        {
            StoryFlags.Set(Flag.RestoredRegistry);
            PlayerStats.AddConscience(2);
            PlayerStats.Relax(6);
            if (SoundFX.I != null) SoundFX.I.PowerUp();
        }
        else
        {
            PlayerStats.AddDiscipline(1);
        }
        yield return new WaitForSeconds(0.5f);
    }

    // ---------------- new events: life around the platform ----------------

    static IEnumerator Choice(GameContext c, string title, string body, string a, string b, bool typed = false)
    {
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.85f));
        yield return c.overlay.Show(title, body, a, b, null, typed);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));
    }

    // A boy without a ticket hides in the vestibule of car 3.
    static IEnumerator Stowaway(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Footstep();
        yield return Choice(c, Loc.T("GAPOWICZ", "STOWAWAY"),
            Loc.T("W przedsionku wagonu 3 śpi chłopak, najwyżej czternaście lat. Nie ma biletu. Ma za to podarte buty i kartkę z adresem babci w Zimnej Wodzie. Regulamin jest jasny.",
                  "In the vestibule of car 3 a boy is sleeping, fourteen at most. He has no ticket. He does have torn shoes and a note with his grandmother's address in Zimna Woda. The rules are clear."),
            Loc.T("WYPROWADŹ GO (regulamin)", "WALK HIM OUT (the rules)"), Loc.T("UDAJ, ŻE GO NIE WIDZIAŁEŚ", "PRETEND YOU DID NOT SEE HIM"));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.ThrewOutStowaway);
            PlayerStats.AddDiscipline(1);
            PlayerStats.AddConscience(-1);
            PlayerStats.AddReputation(2);
            if (Economy.Active) { Economy.NightBonus += 5; Note(Loc.T("GAPOWICZ", "STOWAWAY"), Loc.T("Premia za czujność: +5 zł. Chłopak idzie wzdłuż torów w mgłę.", "Vigilance bonus: +5 zł. The boy walks along the tracks into the fog."), Amber); }
        }
        else
        {
            StoryFlags.Set(Flag.HidStowaway);
            PlayerStats.AddConscience(1);
            PlayerStats.AddStress(2);
            if (Economy.Active && Random.value < 0.35f)
            {
                Economy.NightBonus -= 10;
                Note(Loc.T("GAPOWICZ", "STOWAWAY"), Loc.T("Rewizor znalazł chłopaka na następnej stacji. Kara dla ciebie: -10 zł.", "A ticket inspector found the boy at the next station. Your penalty: -10 zł."), Red);
            }
        }
        Codex.Unlock("evt_stowaway");
    }

    // A telegram from the Directorate: a bonus or a reprimand, depending on your reputation.
    static IEnumerator Telegram(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Tick();
        bool good = PlayerStats.Reputation >= 55;
        string body = good
            ? Loc.T("TELEGRAM. DYREKCJA KOLEI DO KONDUKTORA K-13-0013. ZA WZOROWĄ SŁUŻBĘ PREMIA 15 ZŁ. STOP. NIE PYTAĆ O WAGON 13. STOP.",
                    "TELEGRAM. RAILWAY DIRECTORATE TO CONDUCTOR K-13-0013. FOR EXEMPLARY SERVICE A BONUS OF 15 ZŁ. STOP. DO NOT ASK ABOUT CAR 13. STOP.")
            : Loc.T("TELEGRAM. DYREKCJA KOLEI DO KONDUKTORA K-13-0013. SKARGI PASAŻERÓW. POTRĄCENIE 10 ZŁ. STOP. DYREKCJA WIDZI WSZYSTKO. STOP.",
                    "TELEGRAM. RAILWAY DIRECTORATE TO CONDUCTOR K-13-0013. PASSENGER COMPLAINTS. DEDUCTION OF 10 ZŁ. STOP. THE DIRECTORATE SEES EVERYTHING. STOP.");
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.85f));
        yield return c.overlay.Show(Loc.T("TELEGRAM", "TELEGRAM"), body, Loc.T("SCHOWAJ DO KIESZENI", "PUT IT IN YOUR POCKET"), null, null, true);
        c.overlay.SetBackground(new Color(0.02f, 0.02f, 0.05f, 0.95f));
        Economy.NightBonus += good ? 15 : -10;
        if (good) PlayerStats.Relax(3); else PlayerStats.AddStress(3);
        Codex.Unlock("evt_telegram");
    }

    // A cold snap: the train freezes, and heating at home will cost more.
    static IEnumerator ColdSnap(GameContext c)
    {
        c.trainSys.AddTemperature(-15f);
        c.lighting.FlickerLantern(0.6f);
        if (SoundFX.I != null) SoundFX.I.Breath();
        PlayerStats.AddStress(2);
        if (Economy.Active)
        {
            Economy.NightHeatExtra += 4;
            Note(Loc.T("MRÓZ", "FROST"), Loc.T("Szyby pokrywa szron. W domu też będzie zimno: węgiel dziś droższy o 4 zł.", "Frost covers the windows. It will be cold at home too: coal costs 4 zł more today."), Amber);
        }
        else Note(Loc.T("MRÓZ", "FROST"), Loc.T("Szyby pokrywa szron. Oddech zamarza w powietrzu.", "Frost covers the windows. Breath freezes in the air."), Amber);
        Codex.Unlock("evt_cold");
        yield return new WaitForSeconds(1.2f);
    }

    // A letter from home, brought by a railway boy. Late in the story the letters stop making sense.
    static IEnumerator Letter(GameContext c)
    {
        bool late = c.nightNumber >= 8;
        string body = late
            ? Loc.T("Kopertę przyniósł chłopak z zajezdni. Pismo Zosi, ale stempel pocztowy jest z 13.11.1987.\n\n\"Tato, mama mówi, że wrócisz, jak skończysz zmianę. Czekamy na peronie, tak jak się umawialiśmy. Jest bardzo zimno, ale nie szkodzi. Mama mówi, że zimno już nie boli.\"",
                    "A railway boy brought the envelope. Zosia's handwriting, but the postmark is from 13.11.1987.\n\n\"Dad, Mum says you will come back when your shift is over. We are waiting on the platform, like we agreed. It is very cold, but it doesn't matter. Mum says the cold doesn't hurt anymore.\"")
            : Loc.T("Kopertę przyniósł chłopak z zajezdni. W środku rysunek kredkami i kilka krzywych linijek.\n\n\"Tato, babcia znowu kaszle, a mama mówi, że musimy oszczędzać. Narysowałam ci pociąg, żebyś się nie nudził. Wracaj szybko.\"",
                    "A railway boy brought the envelope. Inside, a crayon drawing and a few crooked lines.\n\n\"Dad, Grandma is coughing again and Mum says we have to save money. I drew you a train so you won't be bored. Come home soon.\"");
        yield return Choice(c, Loc.T("LIST Z DOMU", "A LETTER FROM HOME"), body, Loc.T("SCHOWAJ LIST", "KEEP THE LETTER"), null, true);
        StoryFlags.Set(Flag.ReadLetter);
        if (late) { PlayerStats.AddStress(5); if (SoundFX.I != null) SoundFX.I.Whisper(); }
        else { PlayerStats.Relax(5); PlayerStats.AddConscience(1); }
        Codex.Unlock("evt_letter");
    }

    // Someone dropped a wallet on the platform.
    static IEnumerator LostWallet(GameContext c)
    {
        yield return Choice(c, Loc.T("PORTFEL", "A WALLET"),
            Loc.T("Pod ławką na peronie leży skórzany portfel. W środku 20 zł, bilet miesięczny i zdjęcie starszej pary. Nikt nie patrzy.",
                  "Under a bench on the platform lies a leather wallet. Inside: 20 zł, a monthly pass and a photo of an elderly couple. No one is looking."),
            Loc.T("ODDAJ DO BIURA RZECZY ZNALEZIONYCH", "HAND IT TO LOST PROPERTY"), Loc.T("ZATRZYMAJ PIENIĄDZE", "KEEP THE MONEY"));
        if (c.overlay.Choice == 0)
        {
            PlayerStats.AddConscience(1);
            PlayerStats.AddReputation(3);
            SkillSystem.Give(Skill.Authority, 3);
        }
        else
        {
            StoryFlags.Set(Flag.KeptWallet);
            PlayerStats.AddConscience(-1);
            if (Economy.Active) Economy.NightBonus += 20;
            PlayerStats.AddStress(1);
        }
        Codex.Unlock("evt_wallet");
    }

    // Inspector Kruk checks the booth: a bribe taken tonight will not stay hidden.
    static IEnumerator Audit(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Footstep();
        bool caught = Economy.NightBribeCount > 0;
        string body = caught
            ? Loc.T("Inspektor Kruk staje za twoimi plecami, choć nie słyszałeś kroków. Bez słowa otwiera szufladę i wyjmuje koperty. Liczy je na głos.",
                    "Inspector Kruk stands behind you, though you heard no footsteps. Without a word he opens the drawer and takes out the envelopes. He counts them aloud.")
            : Loc.T("Inspektor Kruk staje za twoimi plecami, choć nie słyszałeś kroków. Przegląda szufladę, stemple i notatki. Kiwa głową i odchodzi w mgłę.",
                    "Inspector Kruk stands behind you, though you heard no footsteps. He goes through the drawer, the stamps and your notes. He nods and walks off into the fog.");
        yield return Choice(c, Loc.T("KONTROLA", "INSPECTION"), body, Loc.T("CZEKAJ", "WAIT"), null, true);
        if (caught)
        {
            int fine = Economy.NightBribes * 2;
            Economy.NightAuditFine += fine;
            Economy.NightBribes = 0;
            PlayerStats.AddReputation(-10);
            PlayerStats.AddStress(8);
            PlayerStats.AddDiscipline(-1);
            Economy.NightNotes.Add(Loc.T("Inspektor Kruk skonfiskował koperty i nałożył karę.", "Inspector Kruk confiscated the envelopes and imposed a fine."));
            Note(Loc.T("KONTROLA", "INSPECTION"), Loc.T("Koperty skonfiskowane. Kara: -", "Envelopes confiscated. Penalty: -") + fine + " zł", Red);
        }
        else
        {
            PlayerStats.AddReputation(4);
            PlayerStats.Relax(2);
            SkillSystem.Give(Skill.Composure, 4);
        }
        Codex.Unlock("ppl_kruk");
    }

    // Late horror: the glass of the booth shows someone standing behind you.
    static IEnumerator MirrorBooth(GameContext c)
    {
        c.lighting.SetDarkness(0.35f);
        if (SoundFX.I != null) SoundFX.I.Breath();
        yield return new WaitForSeconds(0.8f);
        yield return Choice(c, Loc.T("SZYBA", "THE GLASS"),
            Loc.T("W szybie okienka widzisz swoje odbicie. Za nim stoi ktoś w mundurze konduktora. Ma twoją twarz, tylko starszą. Kładzie ci rękę na ramieniu. Czujesz jej ciężar.",
                  "In the booth glass you see your reflection. Behind it stands someone in a conductor's uniform. He has your face, only older. He puts a hand on your shoulder. You feel its weight."),
            Loc.T("ODWRÓĆ SIĘ", "TURN AROUND"), Loc.T("NIE ODWRACAJ SIĘ", "DO NOT TURN AROUND"));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.MetTheConductor);
            PlayerStats.AddStress(7);
            SkillSystem.Give(Skill.Composure, 8);
            Note(Loc.T("SZYBA", "THE GLASS"), Loc.T("Nikogo tam nie ma. Na ramieniu munduru zostało mokre odbicie dłoni.", "No one is there. A wet handprint remains on the shoulder of your uniform."), Red);
            AchievementSystem.Unlock("mirror");
        }
        else
        {
            PlayerStats.AddStress(3);
            PlayerStats.AddDiscipline(1);
        }
        c.lighting.SetDarkness(0f);
        Codex.Unlock("evt_glass");
    }

    // ---------------- 1.10: the dog, the telephone, overtime, the fainted traveller ----------------

    // The lineman's dog comes out from under the bench. Taken in, he stays by the booth and reacts to the queue (see Companion).
    static IEnumerator Dog(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Footstep();
        yield return Choice(c, Loc.T("PIES NA PERONIE", "A DOG ON THE PLATFORM"),
            Loc.T("Spod ławki wychodzi kudłaty pies w kolejarskiej obroży. Na blaszce ktoś wybił: \"BUREK. DRÓŻNIKÓWKA 13\". Jest chudy i mokry od mgły. Patrzy na twoją kanapkę, potem na kolejkę, i cicho warczy na kogoś, kogo ty nie widzisz.",
                  "A shaggy dog in a railway collar comes out from under the bench. Someone has stamped the tag: \"BUREK. LINEMAN'S HUT 13\". He is thin and wet from the fog. He looks at your sandwich, then at the queue, and growls quietly at someone you cannot see."),
            Loc.T("PODZIEL SIĘ KANAPKĄ", "SHARE YOUR SANDWICH"), Loc.T("PRZEGOŃ GO", "CHASE HIM AWAY"));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.AdoptedDog);
            PlayerStats.AddConscience(1);
            PlayerStats.Relax(4);
            Codex.Unlock("ppl_burek");
            AchievementSystem.Unlock("friend");
            Note(Loc.T("BUREK", "BUREK"), Loc.T("Burek zostaje. Siada przy okienku i uważnie przygląda się kolejce.", "Burek stays. He sits by the window and watches the queue closely."), Amber);
        }
        else
        {
            StoryFlags.Set(Flag.ChasedDog);
            PlayerStats.AddDiscipline(1);
            PlayerStats.AddStress(1);
            Note(Loc.T("PIES", "THE DOG"), Loc.T("Pies odchodzi wzdłuż torów. Na peronie robi się ciszej. Za cicho.", "The dog walks off along the tracks. The platform grows quieter. Too quiet."), Amber);
        }
        Codex.Unlock("evt_dog");
    }

    // The telephone in the stationmaster's hut rings, though its cable was cut years ago.
    static IEnumerator Phone(GameContext c)
    {
        bool late = c.StoryMode ? c.nightNumber >= 8 : (c.day != null && c.day.level >= 6);
        for (int i = 0; i < 3; i++)
        {
            if (SoundFX.I != null) SoundFX.I.Tick();
            yield return new WaitForSeconds(0.35f);
        }
        yield return Choice(c, Loc.T("TELEFON", "THE TELEPHONE"),
            Loc.T("W budce zawiadowcy dzwoni telefon. Kabel jest przecięty od lat, widać to nawet stąd. Telefon dzwoni dalej. Trzynaście sygnałów i znowu od początku.",
                  "The telephone in the stationmaster's hut is ringing. Its cable was cut years ago, you can see it even from here. The telephone keeps ringing. Thirteen rings, then it starts again."),
            Loc.T("ODBIERZ", "ANSWER"), Loc.T("NIE ODBIERAJ", "LET IT RING"));

        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.AnsweredPhone);
            string body;
            if (late && c.StoryMode)
            {
                StoryFlags.Set(Flag.HeardEwaOnPhone);
                body = Loc.T("Szum, potem kobiecy głos, który znasz lepiej niż własny:\n\n\"Jasiu? Tak tu zimno. Zosia pyta, czemu nie wsiadłeś. Przyjdź na peron, jak skończysz. Poczekamy.\"\n\nPołączenie się urywa. Słuchawka pokryta jest szronem.",
                             "Static, then a woman's voice you know better than your own:\n\n\"Jasiu? It is so cold here. Zosia asks why you did not get on. Come to the platform when you are done. We will wait.\"\n\nThe line goes dead. The receiver is covered in frost.");
                PlayerStats.AddStress(6);
                PlayerStats.AddConscience(1);
                if (SoundFX.I != null) SoundFX.I.Whisper();
                AchievementSystem.Unlock("phone_313");
            }
            else
            {
                switch (Random.Range(0, 3))
                {
                    case 0:
                        body = Loc.T("\"Tu Dyrekcja. Ilu pasażerów na peronie?\" Odpowiadasz. Po drugiej stronie długa cisza. \"Błąd. Powinno być o jednego więcej.\" Trzask odkładanej słuchawki.",
                                     "\"Directorate here. How many passengers on the platform?\" You answer. A long silence on the other end. \"Wrong. There should be one more.\" The click of a receiver being put down.");
                        PlayerStats.AddStress(3);
                        PlayerStats.AddDiscipline(1);
                        break;
                    case 1:
                        body = Loc.T("Ktoś monotonnie czyta nazwiska, jedno po drugim. Rozpoznajesz kilka osób z dzisiejszej kolejki. Ostatnie nazwisko na liście to twoje.",
                                     "Someone is reading out names in a monotone, one after another. You recognise a few people from tonight's queue. The last name on the list is yours.");
                        PlayerStats.AddStress(4);
                        SkillSystem.Give(Skill.Composure, 5);
                        break;
                    default:
                        body = Loc.T("W słuchawce jest tylko oddech. Spokojny, równy. Po chwili słyszysz w niej swój własny głos, który mówi: \"Następny, proszę\".",
                                     "There is only breathing on the line. Calm, steady. After a while you hear your own voice in it, saying: \"Next, please\".");
                        PlayerStats.AddStress(2);
                        SkillSystem.Give(Skill.Observation, 5);
                        break;
                }
            }
            yield return Choice(c, Loc.T("TELEFON", "THE TELEPHONE"), body, Loc.T("ODŁÓŻ SŁUCHAWKĘ", "HANG UP"), null, true);
        }
        else
        {
            PlayerStats.AddStress(2);
            Note(Loc.T("TELEFON", "THE TELEPHONE"), Loc.T("Telefon dzwoni jeszcze długo. Potem milknie, a w budce ktoś zaczyna chodzić.", "The telephone rings for a long time. Then it stops, and someone starts pacing inside the hut."), Amber);
        }
        Codex.Unlock("evt_phone");
    }

    // The stationmaster offers paid overtime with a freight train nobody else will touch.
    static IEnumerator Overtime(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Knock();
        bool late = c.nightNumber >= 7;
        string body = late
            ? Loc.T("Zawiadowca stacji puka w szybę. \"Towarowy znowu nie ma obsady. Trzynaście wagonów, w papierach żadnego ładunku. 15 zł do ręki. Tylko nie zaglądaj do środka. I nie odpowiadaj, jak ktoś zawoła.\"",
                    "The stationmaster knocks on the glass. \"The freight train has no crew again. Thirteen cars, no cargo on the papers. 15 zł cash. Just don't look inside. And don't answer if someone calls.\"")
            : Loc.T("Zawiadowca stacji, starszy pan w czapce sprzed wojny, puka w szybę. \"Nocny towarowy nie ma obsady. Zostaniesz po zmianie? Płacę 15 zł do ręki. Tylko nie pytaj, co wiezie.\"",
                    "The stationmaster, an old man in a pre-war cap, knocks on the glass. \"The night freight has no crew. Will you stay after your shift? 15 zł cash. Just don't ask what it carries.\"");
        yield return Choice(c, Loc.T("NADGODZINY", "OVERTIME"), body,
            Loc.T("ZOSTAŃ PO ZMIANIE (+15 zł)", "STAY AFTER THE SHIFT (+15 zł)"), Loc.T("ODMÓW, WRACASZ DO DOMU", "REFUSE, YOU ARE GOING HOME"));
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.TookOvertime);
            StoryFlags.Set(Flag.Overtime(c.nightNumber));
            Economy.NightBonus += 15;
            Economy.NightNotes.Add(Loc.T("Nadgodziny przy nocnym towarowym: +15 zł.", "Overtime with the night freight: +15 zł."));
            PlayerStats.AddStress(late ? 10 : 7);
            if (StoryFlags.CountWithPrefix("Overtime_") >= 3) AchievementSystem.Unlock("overtime");
            Note(Loc.T("NADGODZINY", "OVERTIME"), Loc.T("Zawiadowca kiwa głową. Zmęczenie przyjdzie później, pieniądze rano.", "The stationmaster nods. The tiredness will come later, the money in the morning."), Amber);
        }
        else
        {
            PlayerStats.Relax(4);
        }
        Codex.Unlock("evt_overtime");
    }

    // An old woman in the queue collapses. The rules forbid leaving the booth during the check.
    static IEnumerator Fainted(GameContext c)
    {
        if (SoundFX.I != null) SoundFX.I.Footstep();
        c.horror.Bump(1.5f, 0.3f);
        yield return Choice(c, Loc.T("ZASŁABNIĘCIE", "A FAINTING"),
            Loc.T("Starsza kobieta w kolejce osuwa się na peron. Ktoś krzyczy. Regulamin zabrania opuszczania okienka w trakcie odprawy, a kolejka zaczyna się niecierpliwić.",
                  "An old woman in the queue collapses onto the platform. Someone shouts. The rules forbid leaving the booth during the check, and the queue is growing impatient."),
            Loc.T("WYJDŹ I POMÓŻ JEJ", "GO OUT AND HELP HER"), Loc.T("ZOSTAŃ PRZY OKIENKU", "STAY AT THE BOOTH"));
        bool late = c.StoryMode && c.nightNumber >= 9;
        if (c.overlay.Choice == 0)
        {
            StoryFlags.Set(Flag.HelpedFainted);
            PlayerStats.AddConscience(1);
            PlayerStats.AddReputation(2);
            SkillSystem.Give(Skill.Composure, 5);
            AchievementSystem.Unlock("samaritan");
            if (late)
            {
                PlayerStats.AddStress(4);
                Note(Loc.T("ZASŁABNIĘCIE", "A FAINTING"), Loc.T("Kiedy podnosisz jej głowę, nie czujesz żadnego ciężaru. Na peronie leży tylko pusty płaszcz.", "When you lift her head, you feel no weight at all. Only an empty coat lies on the platform."), Red);
            }
            else if (Economy.Active && Random.value < 0.3f)
            {
                Economy.NightBonus -= 5;
                Note(Loc.T("ZASŁABNIĘCIE", "A FAINTING"), Loc.T("Kobieta dochodzi do siebie. Dyrekcja i tak potrąca 5 zł za opuszczenie stanowiska.", "The woman comes round. The Directorate still docks 5 zł for leaving your post."), Amber);
            }
            else
            {
                PlayerStats.Relax(2);
                Note(Loc.T("ZASŁABNIĘCIE", "A FAINTING"), Loc.T("Kobieta otwiera oczy i ściska twoją dłoń. Ma lodowate palce, ale się uśmiecha.", "The woman opens her eyes and squeezes your hand. Her fingers are icy, but she smiles."), Amber);
            }
        }
        else
        {
            StoryFlags.Set(Flag.IgnoredFainted);
            PlayerStats.AddDiscipline(1);
            PlayerStats.AddConscience(-1);
            PlayerStats.AddStress(3);
            Note(Loc.T("ZASŁABNIĘCIE", "A FAINTING"), Loc.T("Ktoś inny ją podnosi. Potem długo patrzy na ciebie przez szybę i nic nie mówi.", "Someone else helps her up. Then they look at you through the glass for a long time and say nothing."), Red);
        }
        Codex.Unlock("evt_faint");
    }
}
