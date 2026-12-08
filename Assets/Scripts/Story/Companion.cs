using UnityEngine;

// Burek, the lineman's dog. If the conductor takes him in (event "dog"), he sits by the booth for the rest of the run
// and reacts to the people in the queue. Animals feel what the documents hide: he wags at the living,
// whines at the dead and does not look at the non-existent at all. He does not react every time,
// and he never lies, so he is a hint, not an answer: the ticket and the rule of the night still decide.
public static class Companion
{
    static readonly Color DogColor = new Color(0.85f, 0.72f, 0.5f);

    // Reactions in this run (for the achievement).
    public static int Warnings;

    public static bool Present { get { return StoryFlags.Has(Flag.AdoptedDog); } }

    public static void ResetRunCounters() { Warnings = 0; }

    // Called when a passenger steps up to the booth.
    public static void OnPassengerArrives(PassengerData p, DayConfig day)
    {
        if (p == null || !Present) return;

        if (p.isPlayer)
        {
            ToastUI.Show(Loc.T("BUREK", "BUREK"),
                Loc.T("Burek kładzie się przy twoich nogach i nie patrzy w okienko. Pierwszy raz nie wiesz, co to znaczy.",
                      "Burek lies down at your feet and does not look at the window. For the first time you do not know what it means."), DogColor);
            return;
        }

        // late in the campaign the dog is not always by the booth
        bool late = day != null && day.act >= 6;
        float chance = late ? 0.4f : 0.6f;
        if (Random.value > chance) return;

        string line = Reaction(p.truth);
        if (string.IsNullOrEmpty(line)) return;
        ToastUI.Show(Loc.T("BUREK", "BUREK"), line, DogColor);
        Codex.Unlock("ppl_burek", true);

        if (p.truth != PassengerTruth.Alive)
        {
            Warnings++;
            if (Warnings >= 10) AchievementSystem.Unlock("good_dog");
        }
    }

    static string Reaction(PassengerTruth t)
    {
        switch (t)
        {
            case PassengerTruth.Alive:
                return Loc.T("Burek merda ogonem i wącha buty pasażera.", "Burek wags his tail and sniffs the passenger's shoes.");
            case PassengerTruth.Dead:
                return Loc.T("Burek cicho skomle i chowa się pod ławkę.", "Burek whines quietly and hides under the bench.");
            case PassengerTruth.NonExistent:
                return Loc.T("Burek patrzy w puste miejsce obok okienka, jakby nikogo tam nie było.", "Burek stares at the empty spot by the window, as if no one were there.");
            case PassengerTruth.Altered:
                return Loc.T("Burek przekrzywia łeb, jakby coś się nie zgadzało w zapachu.", "Burek tilts his head, as if something in the smell did not add up.");
            case PassengerTruth.Impostor:
                return Loc.T("Burek warczy nisko i nie spuszcza pasażera z oczu.", "Burek growls low and does not take his eyes off the passenger.");
            case PassengerTruth.Loop:
                return Loc.T("Burek ziewa i macha ogonem leniwie, jakby już dziś tę osobę witał.", "Burek yawns and wags lazily, as if he had already greeted this person tonight.");
            case PassengerTruth.Echo:
                return Loc.T("Burek nadstawia uszu, jakby słyszał głos z bardzo daleka.", "Burek pricks up his ears, as if he heard a voice from very far away.");
            case PassengerTruth.Unknown:
                return Loc.T("Burek jeży sierść na karku i cofa się pod ścianę.", "The fur on Burek's neck stands up and he backs against the wall.");
        }
        return null;
    }
}
