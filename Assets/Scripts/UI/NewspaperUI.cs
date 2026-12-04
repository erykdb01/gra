using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The morning paper shown before a story night: masthead, a main headline, two smaller ones and a classified ad.
public class NewspaperUI : MonoBehaviour
{
    CanvasGroup group;
    RectTransform sheet;
    TextMeshProUGUI mast, dateLine, main, mainSub, side1, side2, ad, adHead, hint;
    Button btn;
    TextMeshProUGUI lbl;
    bool done;

    static readonly Color Ink = new Color(0.12f, 0.10f, 0.09f, 1f);
    static readonly Color Faded = new Color(0.32f, 0.29f, 0.26f, 1f);

    public static NewspaperUI Create(Canvas canvas)
    {
        RectTransform rt = UIKit.NewRect("Newspaper", canvas.transform);
        NewspaperUI n = rt.gameObject.AddComponent<NewspaperUI>();
        n.Build(rt);
        return n;
    }

    void Build(RectTransform rt)
    {
        UIKit.Stretch(rt);
        Image dim = rt.gameObject.AddComponent<Image>();
        dim.color = new Color(0.02f, 0.02f, 0.04f, 0.93f);
        dim.raycastTarget = true;
        group = rt.gameObject.AddComponent<CanvasGroup>();

        Image paper = UIKit.Img("Sheet", rt, PixelArt.Solid(), new Color(0.88f, 0.85f, 0.76f, 1f));
        sheet = paper.rectTransform;
        UIKit.Anchor(sheet, UIKit.MC, UIKit.MC, UIKit.MC, new Vector2(0, 40), new Vector2(1180, 860));
        sheet.localRotation = Quaternion.Euler(0, 0, -1.2f);

        mast = UIKit.Text("Mast", sheet, "", 84, Ink, TextAlignmentOptions.Center);
        UIKit.Anchor(mast.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -24), new Vector2(1100, 100));
        mast.fontStyle = FontStyles.Bold;

        dateLine = UIKit.Text("Date", sheet, "", 22, Faded, TextAlignmentOptions.Center);
        UIKit.Anchor(dateLine.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -124), new Vector2(1100, 30));

        Image rule1 = UIKit.Img("Rule1", sheet, PixelArt.Solid(), Ink);
        UIKit.Anchor(rule1.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -158), new Vector2(1100, 4));

        main = UIKit.Text("Main", sheet, "", 60, Ink, TextAlignmentOptions.Center);
        UIKit.Anchor(main.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -176), new Vector2(1100, 150));
        main.fontStyle = FontStyles.Bold;
        main.enableAutoSizing = true; main.fontSizeMin = 30; main.fontSizeMax = 60;

        mainSub = UIKit.Text("MainSub", sheet, "", 28, Faded, TextAlignmentOptions.Center);
        UIKit.Anchor(mainSub.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -330), new Vector2(1060, 80));
        mainSub.fontStyle = FontStyles.Italic;
        mainSub.enableAutoSizing = true; mainSub.fontSizeMin = 16; mainSub.fontSizeMax = 28;

        Image rule2 = UIKit.Img("Rule2", sheet, PixelArt.Solid(), Ink);
        UIKit.Anchor(rule2.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -424), new Vector2(1100, 2));
        Image colRule = UIKit.Img("ColRule", sheet, PixelArt.Solid(), Ink);
        UIKit.Anchor(colRule.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -440), new Vector2(2, 270));

        side1 = UIKit.Text("Side1", sheet, "", 26, Ink, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(side1.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-540, -440), new Vector2(520, 270));
        side1.enableAutoSizing = true; side1.fontSizeMin = 14; side1.fontSizeMax = 26;
        side2 = UIKit.Text("Side2", sheet, "", 26, Ink, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(side2.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(20, -440), new Vector2(520, 270));
        side2.enableAutoSizing = true; side2.fontSizeMin = 14; side2.fontSizeMax = 26;

        Image rule3 = UIKit.Img("Rule3", sheet, PixelArt.Solid(), Ink);
        UIKit.Anchor(rule3.rectTransform, UIKit.TC, UIKit.TC, UIKit.TC, new Vector2(0, -722), new Vector2(1100, 2));
        adHead = UIKit.Text("AdHead", sheet, "", 20, Faded, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(adHead.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-540, -732), new Vector2(1080, 26));
        ad = UIKit.Text("Ad", sheet, "", 24, Ink, TextAlignmentOptions.TopLeft);
        UIKit.Anchor(ad.rectTransform, UIKit.TC, UIKit.TC, new Vector2(0, 1), new Vector2(-540, -760), new Vector2(1080, 80));
        ad.enableAutoSizing = true; ad.fontSizeMin = 14; ad.fontSizeMax = 24;

        btn = UIKit.MakeButton("Go", rt, "", new Vector2(520, 72), new Color(0.6f, 0.85f, 0.6f), 28, out lbl);
        UIKit.Anchor((RectTransform)btn.transform, UIKit.BC, UIKit.BC, UIKit.BC, new Vector2(0, 26), new Vector2(520, 72));
        btn.onClick.AddListener(() => done = true);

        gameObject.SetActive(false);
    }

    public IEnumerator Show(int nightIndex, string date)
    {
        List<Headline> hs = Newspaper.For(nightIndex);
        if (hs.Count == 0) yield break;

        mast.text = Loc.T("KURIER NOCNY", "THE NIGHT COURIER");
        dateLine.text = date + "   " + Loc.T("Nr ", "No. ") + (1300 + nightIndex) + "   " + Loc.T("Cena 1 zł", "Price 1 zł");
        main.text = hs[0].Text;
        mainSub.text = hs[0].Sub;
        side1.text = hs.Count > 1 ? "<b>" + hs[1].Text + "</b>\n<size=85%>" + hs[1].Sub + "</size>" : "";
        side2.text = hs.Count > 2 ? "<b>" + hs[2].Text + "</b>\n<size=85%>" + hs[2].Sub + "</size>" : "";
        adHead.text = Loc.T("OGŁOSZENIA DROBNE", "CLASSIFIEDS");
        ad.text = Newspaper.Ad();
        lbl.text = Loc.T("DO PRACY", "TO WORK");
        done = false;

        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        UIState.Modal++;
        group.blocksRaycasts = true;
        if (SoundFX.I != null) SoundFX.I.Paper();
        sheet.localScale = Vector3.one * 0.8f;
        for (float e = 0f; e < 0.35f; e += Time.unscaledDeltaTime)
        {
            float k = e / 0.35f;
            group.alpha = k;
            sheet.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, 1f - (1f - k) * (1f - k));
            sheet.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-8f, -1.2f, k));
            yield return null;
        }
        group.alpha = 1f; sheet.localScale = Vector3.one;

        while (!done) yield return null;

        if (SoundFX.I != null) SoundFX.I.Paper();
        yield return UIAnim.Fade(group, 1f, 0f, 0.25f);
        group.blocksRaycasts = false;
        UIState.Modal = Mathf.Max(0, UIState.Modal - 1);
        gameObject.SetActive(false);
    }
}
