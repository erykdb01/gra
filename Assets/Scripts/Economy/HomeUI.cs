using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The morning at home after a story night (like the end of a day in Papers, Please):
// the night's ledger, what to pay for (rent, food, heating, medicine), the family, and the railway kiosk.
public class HomeUI : MonoBehaviour
{
    CanvasGroup group;
    RectTransform mainView, shopView;
    TextMeshProUGUI title, flavour, ledger, expHead, famHead, family, balance, shopHead, shopMoney;
    Button btnSleep, btnShop, btnPhoto, btnBack;
    TextMeshProUGUI lblSleep, lblShop, lblPhoto, lblBack;
    readonly Button[] exp = new Button[4];
    readonly TextMeshProUGUI[] expLbl = new TextMeshProUGUI[4];
    readonly bool[] sel = new bool[4];           // 0 rent, 1 food, 2 heat, 3 medicine
    readonly List<GameObject> shopRows = new List<GameObject>();
    bool done;
    int night;

    public List<string> Notes = new List<string>();

    public static HomeUI Create(Canvas canvas)
    {
        RectTransform rt = UIKit.NewRect("HomeUI", canvas.transform);
        HomeUI h = rt.gameObject.AddComponent<HomeUI>();
        h.Build(rt);
        return h;
    }

    static readonly Color Paper = new Color(0.86f, 0.82f, 0.72f, 1f);
    static readonly Color Dim = new Color(0.65f, 0.67f, 0.75f, 1f);

    void Build(RectTransform rt)
    {
        UIKit.Stretch(rt);
        Image bg = rt.gameObject.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.04f, 0.05f, 0.97f);
        bg.raycastTarget = true;
        group = rt.gameObject.AddComponent<CanvasGroup>();

        title = UIKit.Text("Title", rt, "", 58, UIKit.Amber, TextAlignmentOptions.Center);
        UIKit.Anchor(title.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -28), new Vector2(1700, 80));
        title.enableAutoSizing = true; title.fontSizeMin = 30; title.fontSizeMax = 58;

        flavour = UIKit.Text("Flavour", rt, "", 26, Dim, TextAlignmentOptions.Center);
        UIKit.Anchor(flavour.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -108), new Vector2(1600, 70));
        flavour.fontStyle = FontStyles.Italic;
        flavour.enableAutoSizing = true; flavour.fontSizeMin = 16; flavour.fontSizeMax = 26;

        // ----- main view -----
        mainView = UIKit.NewRect("Main", rt);
        UIKit.Stretch(mainView);

        TextMeshProUGUI ledHead = UIKit.Text("LedgerHead", mainView, "", 30, UIKit.Amber, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(ledHead.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-880, -190), new Vector2(820, 40));
        ledHead.name = "LedgerHead";
        ledger = UIKit.Text("Ledger", mainView, "", 26, UIKit.Light, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(ledger.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-880, -236), new Vector2(820, 250));
        ledger.enableAutoSizing = true; ledger.fontSizeMin = 16; ledger.fontSizeMax = 26;
        ledgerHead = ledHead;

        expHead = UIKit.Text("ExpHead", mainView, "", 30, UIKit.Amber, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(expHead.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-880, -500), new Vector2(820, 40));
        for (int i = 0; i < 4; i++)
        {
            int k = i;
            exp[i] = UIKit.MakeButton("Exp" + i, mainView, "", new Vector2(820, 58), Paper, 26, out expLbl[i]);
            UIKit.Anchor((RectTransform)exp[i].transform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-880, -548 - i * 66), new Vector2(820, 58));
            expLbl[i].alignment = TextAlignmentOptions.MidlineLeft;
            expLbl[i].margin = new Vector4(22, 2, 22, 2);
            exp[i].onClick.AddListener(() => Toggle(k));
        }

        famHead = UIKit.Text("FamHead", mainView, "", 30, UIKit.Amber, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(famHead.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(80, -190), new Vector2(800, 40));
        family = UIKit.Text("Family", mainView, "", 28, UIKit.Light, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(family.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(80, -236), new Vector2(800, 420));
        family.enableAutoSizing = true; family.fontSizeMin = 16; family.fontSizeMax = 28;

        btnPhoto = UIKit.MakeButton("Photo", mainView, "", new Vector2(800, 60), new Color(0.75f, 0.7f, 0.85f), 26, out lblPhoto);
        UIKit.Anchor((RectTransform)btnPhoto.transform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(80, -680), new Vector2(800, 60));
        btnPhoto.onClick.AddListener(() => StartCoroutine(LookAtPhoto()));

        balance = UIKit.Text("Balance", mainView, "", 34, UIKit.Amber, TextAlignmentOptions.Center);
        UIKit.Anchor(balance.rectTransform, UIKit.BC, UIKit.BC, UIKit.BC, new Vector2(0, 150), new Vector2(1600, 50));

        btnShop = UIKit.MakeButton("Shop", mainView, "", new Vector2(420, 72), new Color(0.85f, 0.85f, 0.9f), 28, out lblShop);
        UIKit.Anchor((RectTransform)btnShop.transform, UIKit.BC, UIKit.BC, UIKit.BC, new Vector2(-330, 52), new Vector2(420, 72));
        btnShop.onClick.AddListener(() => ShowShop(true));

        btnSleep = UIKit.MakeButton("Sleep", mainView, "", new Vector2(560, 80), new Color(0.6f, 0.85f, 0.6f), 30, out lblSleep);
        UIKit.Anchor((RectTransform)btnSleep.transform, UIKit.BC, UIKit.BC, UIKit.BC, new Vector2(230, 50), new Vector2(560, 80));
        btnSleep.onClick.AddListener(() => done = true);

        // ----- kiosk view -----
        shopView = UIKit.NewRect("Shop", rt);
        UIKit.Stretch(shopView);
        shopHead = UIKit.Text("ShopHead", shopView, "", 34, UIKit.Amber, TextAlignmentOptions.Center);
        UIKit.Anchor(shopHead.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -180), new Vector2(1600, 44));
        shopMoney = UIKit.Text("ShopMoney", shopView, "", 30, UIKit.Light, TextAlignmentOptions.Center);
        UIKit.Anchor(shopMoney.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -226), new Vector2(1600, 40));
        btnBack = UIKit.MakeButton("Back", shopView, "", new Vector2(520, 72), new Color(0.6f, 0.85f, 0.6f), 28, out lblBack);
        UIKit.Anchor((RectTransform)btnBack.transform, UIKit.BC, UIKit.BC, UIKit.BC, new Vector2(0, 52), new Vector2(520, 72));
        btnBack.onClick.AddListener(() => ShowShop(false));
        shopView.gameObject.SetActive(false);

        gameObject.SetActive(false);
    }

    TextMeshProUGUI ledgerHead;

    // ---------------- flow ----------------

    public IEnumerator Show(int nightIndex)
    {
        night = nightIndex;
        done = false;
        Notes.Clear();
        StoryProgress s = SaveSystem.Data.story;

        // pay out the night
        int before = Economy.Money;
        Economy.Money = before + Economy.NightIncome;

        // default choices: whatever can be afforded, in order of importance
        int left = Economy.Money;
        for (int i = 0; i < 4; i++)
        {
            sel[i] = false;
            int c = Cost(i);
            if (!Available(i)) continue;
            if (left >= c) { sel[i] = true; left -= c; }
        }

        title.text = Loc.T("RANO. MIESZKANIE PRZY KOLEJOWEJ 13", "MORNING. THE FLAT AT 13 KOLEJOWA STREET");
        flavour.text = Flavour(nightIndex);
        ledgerHead.text = Loc.T("RACHUNEK NOCY", "THE NIGHT'S LEDGER");
        expHead.text = Loc.T("WYDATKI (kliknij, aby zmienić)", "EXPENSES (click to change)");
        famHead.text = Loc.T("RODZINA", "FAMILY");
        lblShop.text = Loc.T("KIOSK KOLEJOWY", "RAILWAY KIOSK");
        lblSleep.text = Loc.T("IDŹ SPAĆ", "GO TO SLEEP");
        lblPhoto.text = Loc.T("SPÓJRZ NA ZDJĘCIE RODZINNE", "LOOK AT THE FAMILY PHOTO");
        lblBack.text = Loc.T("WRÓĆ", "BACK");
        shopHead.text = Loc.T("KIOSK KOLEJOWY: \"Wszystko dla konduktora\"", "RAILWAY KIOSK: \"Everything for the conductor\"");

        ledger.text = LedgerText(before);
        btnPhoto.gameObject.SetActive(PhotoAvailable());
        Refresh();

        ShowShop(false);
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        UIState.Modal++;
        group.blocksRaycasts = true;
        yield return UIAnim.Fade(group, 0f, 1f, 0.4f);

        while (!done) yield return null;

        // apply
        int spend = 0;
        for (int i = 0; i < 4; i++) if (sel[i]) spend += Cost(i);
        Economy.Money -= spend;
        Notes = Economy.ApplyHome(sel[0] || s.evicted, sel[1], sel[2], sel[3], nightIndex);
        Economy.RememberNight();
        if (SoundFX.I != null) SoundFX.I.Click();

        yield return UIAnim.Fade(group, 1f, 0f, 0.3f);
        group.blocksRaycasts = false;
        UIState.Modal = Mathf.Max(0, UIState.Modal - 1);
        gameObject.SetActive(false);
    }

    // ---------------- expenses ----------------

    int Cost(int i)
    {
        switch (i)
        {
            case 0: return SaveSystem.Data.story.evicted ? 0 : Economy.Rent;
            case 1: return Economy.Food;
            case 2: return Economy.HeatCost;
            default: return Economy.SickCount * Economy.Medicine;
        }
    }

    bool Available(int i)
    {
        StoryProgress s = SaveSystem.Data.story;
        if (Economy.HomeRevealed) return i == 0 && !s.evicted;
        if (Economy.AliveCount == 0) return i == 0 && !s.evicted;
        switch (i)
        {
            case 0: return !s.evicted;
            case 2: return !s.evicted;
            case 3: return Economy.SickCount > 0;
            default: return true;
        }
    }

    string ExpName(int i)
    {
        switch (i)
        {
            case 0: return SaveSystem.Data.story.evicted ? Loc.T("Czynsz (pokój przy zajezdni, za darmo)", "Rent (room by the depot, free)") : Loc.T("Czynsz", "Rent");
            case 1: return Loc.T("Jedzenie", "Food");
            case 2: return SaveSystem.Data.story.evicted ? Loc.T("Ogrzewanie (brak pieca)", "Heating (no stove)") : Loc.T("Ogrzewanie", "Heating");
            default: return Economy.SickCount > 0 ? Loc.T("Lekarstwa (" + Economy.SickCount + " os.)", "Medicine (" + Economy.SickCount + " pers.)") : Loc.T("Lekarstwa (nikt nie choruje)", "Medicine (no one is sick)");
        }
    }

    int Remaining()
    {
        int r = Economy.Money;
        for (int i = 0; i < 4; i++) if (sel[i]) r -= Cost(i);
        return r;
    }

    void Toggle(int i)
    {
        if (!Available(i)) return;
        if (sel[i]) sel[i] = false;
        else if (Remaining() >= Cost(i)) sel[i] = true;
        else { if (SoundFX.I != null) SoundFX.I.Bad(); return; }
        if (SoundFX.I != null) SoundFX.I.Paper();
        Refresh();
    }

    void Refresh()
    {
        int rem = Remaining();
        for (int i = 0; i < 4; i++)
        {
            bool av = Available(i);
            int c = Cost(i);
            string box = sel[i] ? "[X]" : "[  ]";
            string price = c > 0 ? "-" + c + " zł" : "0 zł";
            expLbl[i].text = box + "  " + ExpName(i) + "<pos=82%>" + price;
            exp[i].interactable = av && (sel[i] || rem >= c);
            exp[i].GetComponent<Image>().color = av ? (sel[i] ? new Color(0.7f, 0.86f, 0.62f) : Paper) : new Color(0.5f, 0.5f, 0.5f);
        }
        family.text = FamilyText();
        balance.text = Loc.T("Oszczędności po opłatach: ", "Savings after expenses: ") + rem + " zł";
        balance.color = rem > 0 ? UIKit.Amber : new Color(0.9f, 0.5f, 0.45f);
    }

    string LedgerText(int before)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(Loc.T("Oszczędności: ", "Savings: ")).Append(before).Append(" zł\n");
        sb.Append(Loc.T("Pensja: ", "Wage: ")).Append("<color=#8FD08F>+").Append(Economy.NightSalary).Append(" zł</color>\n");
        if (Economy.NightBonus != 0) sb.Append(Loc.T("Premia / inne: ", "Bonus / other: ")).Append(Economy.NightBonus > 0 ? "<color=#8FD08F>+" : "<color=#E07070>").Append(Economy.NightBonus).Append(" zł</color>\n");
        if (Economy.NightBribes > 0) sb.Append(Loc.T("Koperty: ", "Envelopes: ")).Append("<color=#E0C070>+").Append(Economy.NightBribes).Append(" zł</color>\n");
        sb.Append(Loc.T("Upomnienia: ", "Citations: ")).Append(Economy.NightCitations).Append("  ").Append(Economy.NightFines > 0 ? "<color=#E07070>-" + Economy.NightFines + " zł</color>" : "0 zł").Append("\n");
        if (Economy.NightAuditFine > 0) sb.Append(Loc.T("Kontrola Dyrekcji: ", "Directorate audit: ")).Append("<color=#E07070>-").Append(Economy.NightAuditFine).Append(" zł</color>\n");
        foreach (string n in Economy.NightNotes) sb.Append("<size=80%><color=#B0B4C8>").Append(n).Append("</color></size>\n");
        sb.Append(Loc.T("<b>Razem: ", "<b>Total: ")).Append(Economy.Money).Append(" zł</b>");
        return sb.ToString();
    }

    string FamilyText()
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < 3; i++)
            sb.Append(Economy.MemberName(i)).Append(":  ").Append(Economy.MemberStatus(i)).Append("\n");
        StoryProgress s = SaveSystem.Data.story;
        if (!Economy.HomeRevealed)
        {
            if (s.evicted) sb.Append(Loc.T("\n<color=#B0B4C8>Mieszkacie w pokoiku przy zajezdni. Z kranu leci rdza.</color>", "\n<color=#B0B4C8>You live in a little room by the depot. The tap runs rust.</color>"));
            else if (s.rentMissed > 0) sb.Append(Loc.T("\n<color=#E0B070>Zaległy czynsz. Jeszcze raz i eksmisja.</color>", "\n<color=#E0B070>Rent overdue. Once more and you are evicted.</color>"));
            sb.Append(Loc.T("\n<size=80%><color=#9AA0B4>Bez jedzenia rodzina głodnieje, bez ciepła marznie. Głód lub zimno przez dwie noce to choroba. Choroba bez lekarstw przez dwie noce zabija.</color></size>",
                            "\n<size=80%><color=#9AA0B4>Without food the family goes hungry, without heat they freeze. Two nights of hunger or cold bring illness. Two nights of illness without medicine kill.</color></size>"));
        }
        else
        {
            sb.Append(Loc.T("\n<color=#9AA0B4>Trzy talerze na stole pokrywa kurz. Na wieszaku wisi tylko twój płaszcz.</color>", "\n<color=#9AA0B4>Dust covers three plates on the table. Only your coat hangs on the rack.</color>"));
        }
        return sb.ToString();
    }

    static string Flavour(int n)
    {
        string[] pl =
        {
            "Zosia narysowała pociąg kredkami. Ma trzynaście wagonów. \"Bo tyle jest\", mówi.",
            "Ewa pyta, czemu wracasz tak późno, skoro pociąg odjeżdża o północy. Nie wiesz, co odpowiedzieć.",
            "Helena znowu nakryła dla czterech osób, choć jest was czworo. Liczysz dwa razy. Wychodzi pięć.",
            "Za ścianą sąsiad puszcza radio. Spiker czyta listę nazwisk. Wyłączasz światło, zanim przeczyta twoje.",
            "Zosia pyta, czy w pociągu są zmarli. Ewa szybko zmienia temat. Zbyt szybko.",
            "Woda w czajniku nie chce się zagotować. Zegar w kuchni stoi na 03:13.",
            "Ewa mówi przez sen numer K-13-0013. Rano niczego nie pamięta.",
            "Zosia przestała rzucać cień na ścianę. Mówisz sobie, że to przez żarówkę.",
            "Mieszkanie jest za ciche. Słyszysz własne kroki dwa razy: raz teraz, raz chwilę później.",
            "Na drzwiach lodówki wisi kartka twoim pismem: \"Nie zapomnij, że ich nie ma\". Nie pamiętasz, kiedy ją napisałeś.",
            "Na stole leży zdjęcie rodzinne. Nie pamiętasz, kiedy ktoś je tam położył."
        };
        string[] en =
        {
            "Zosia drew a train in crayon. It has thirteen cars. \"Because that's how many there are\", she says.",
            "Ewa asks why you come home so late when the train leaves at midnight. You do not know what to say.",
            "Helena set the table for four again, though there are four of you. You count twice. You get five.",
            "Behind the wall a neighbour plays the radio. The announcer reads a list of names. You switch off the light before he reads yours.",
            "Zosia asks whether there are dead people on the train. Ewa changes the subject quickly. Too quickly.",
            "The water in the kettle will not boil. The kitchen clock stands at 03:13.",
            "Ewa says the number K-13-0013 in her sleep. In the morning she remembers nothing.",
            "Zosia has stopped casting a shadow on the wall. You tell yourself it is the bulb.",
            "The flat is too quiet. You hear your own footsteps twice: once now, once a moment later.",
            "On the fridge door hangs a note in your handwriting: \"Don't forget they are gone\". You don't remember writing it.",
            "A family photo lies on the table. You don't remember anyone putting it there."
        };
        if (StoryFlags.Has(Flag.SawEmptyHome))
            return Loc.T("Mieszkanie jest puste. Było puste od dawna. Płacisz za nie z przyzwyczajenia.", "The flat is empty. It has been empty for a long time. You pay for it out of habit.");
        int i = Mathf.Clamp(n, 0, pl.Length - 1);
        return Loc.T(pl[i], en[i]);
    }

    bool PhotoAvailable()
    {
        if (StoryFlags.Has(Flag.SawEmptyHome)) return false;
        return night >= 10 || (night >= 8 && (StoryFlags.Has(Flag.ReadConductorFile) || StoryFlags.Has(Flag.MetZosia)));
    }

    IEnumerator LookAtPhoto()
    {
        btnPhoto.gameObject.SetActive(false);
        if (SoundFX.I != null) SoundFX.I.Stinger(0.5f);
        flavour.text = Loc.T("Na zdjęciu stoicie we czworo na peronie. Na odwrocie, twoim pismem: \"Ostatni wspólny wyjazd. 13.11.1987\". Tego dnia pociąg Linii 13 wypadł z torów. Wsiadły trzy osoby. Ty zostałeś na peronie.",
                             "In the photo the four of you stand on the platform. On the back, in your handwriting: \"Our last trip together. 13.11.1987\". That day the Line 13 train left the rails. Three people boarded. You stayed on the platform.");
        StoryFlags.Set(Flag.SawEmptyHome);
        Codex.Unlock("unk_family");
        AchievementSystem.Unlock("empty_home");
        PlayerStats.AddStress(8);
        SkillSystem.Give(Skill.Observation, 10);
        for (int i = 0; i < 4; i++) if (!Available(i)) sel[i] = false;
        Refresh();
        yield return null;
    }

    // ---------------- kiosk ----------------

    void ShowShop(bool on)
    {
        mainView.gameObject.SetActive(!on);
        shopView.gameObject.SetActive(on);
        if (on) BuildShop();
        else Refresh();
        if (SoundFX.I != null && gameObject.activeSelf) SoundFX.I.Paper();
    }

    void BuildShop()
    {
        foreach (GameObject g in shopRows) Destroy(g);
        shopRows.Clear();
        shopMoney.text = Loc.T("Masz: ", "You have: ") + Remaining() + Loc.T(" zł (po zaplanowanych wydatkach)", " zł (after planned expenses)");
        List<UpgradeDef> list = Economy.Upgrades;
        for (int i = 0; i < list.Count; i++)
        {
            UpgradeDef u = list[i];
            bool owned = SaveSystem.Data.story.upgrades.Contains(u.id);
            TextMeshProUGUI lbl;
            Button b = UIKit.MakeButton("Up" + i, shopView, "", new Vector2(1500, 64), owned ? new Color(0.55f, 0.6f, 0.55f) : Paper, 24, out lbl);
            UIKit.Anchor((RectTransform)b.transform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -280 - i * 70), new Vector2(1500, 64));
            lbl.alignment = TextAlignmentOptions.MidlineLeft;
            lbl.margin = new Vector4(22, 2, 22, 2);
            lbl.text = "<b>" + u.name + "</b>  <size=80%>" + u.desc + "</size><pos=86%>" + (owned ? Loc.T("KUPIONE", "OWNED") : u.price + " zł");
            b.interactable = !owned && Remaining() >= u.price;
            UpgradeDef cap = u;
            b.onClick.AddListener(() => BuyItem(cap));
            shopRows.Add(b.gameObject);
        }
    }

    void BuyItem(UpgradeDef u)
    {
        // the kiosk takes money from the savings; planned expenses must still fit
        if (Remaining() < u.price) { if (SoundFX.I != null) SoundFX.I.Bad(); return; }
        if (Economy.Buy(u))
        {
            if (SoundFX.I != null) SoundFX.I.Good();
            ToastUI.Show(Loc.T("KIOSK", "KIOSK"), u.name, new Color(0.95f, 0.8f, 0.4f));
        }
        BuildShop();
    }
}
