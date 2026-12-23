using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Lays out the screen like the "Neon / Arcade" reference.
// Numbers are positions on the 1920x1080 canvas (Canvas Scaler reference resolution).
public static class ArcadeLayout
{
    // Burgundy & gold theme
    public static readonly Color BgColor = Hex("320B18");
    public static readonly Color PanelColor = Hex("22070F");
    public static readonly Color TileColor = Hex("3D1220");
    public static readonly Color LineColor = Hex("5A2233");
    public static readonly Color Gold = Hex("F2C15A");
    public static readonly Color Muted = Hex("D8B4BE");
    public static readonly Color ButtonColor = Hex("4A1626");
    public static readonly Color BetOn = Hex("E2B65A");
    public static readonly Color BetOnText = Hex("2A0A12");
    static readonly Color SpinColor = Hex("F2C15A");
    static readonly Color SpinShadow = Hex("8A5A12");
    static readonly Color SpinText = Hex("3A0D18");

    public static void Apply(SlotMachine m)
    {
        Transform canvas = m.transform.parent;

        // the footer line was taken out; remove it from scenes that already have it
        Transform footer = canvas.Find("footer");
        if (footer != null) Object.DestroyImmediate(footer.gameObject);

        if (canvas.Find("title") == null) // not built yet (the Arcade menu builds it into the scene)
        {
            Sprite rounded = m.bet10Button.image.sprite;
            LayoutMachine(m);
            LayoutPanel(m, rounded);
            LayoutHeaderAndFooter(m, canvas, rounded);
        }
        Theme(m, canvas);
    }

    // Colours only, found by name, so the theme can change without rebuilding the layout
    static void Theme(SlotMachine m, Transform canvas)
    {
        Transform panel = m.spinButton.transform.parent;

        SetColor(canvas, "background", BgColor);
        Transform bg = canvas.Find("background");
        if (bg != null) bg.GetComponent<Image>().sprite = null; // the blue gradient art can't be tinted to burgundy
        // burgundy & gold copy of the machine art (slot-machine4) in UI/Resources
        Sprite machine = Resources.Load<Sprite>("slot-machine4-burgundy");
        Image machineImage = m.GetComponent<Image>();
        if (machine != null) machineImage.sprite = machine;
        machineImage.color = Color.white;

        panel.GetComponent<Image>().color = PanelColor;
        SetColor(panel, "top border", Gold);
        SetColor(panel, "divider 1", LineColor);
        SetColor(panel, "divider 2", LineColor);
        SetColor(panel, "spin shadow", SpinShadow);
        SetColor(canvas, "header line", LineColor);
        SetColor(canvas, "music button", ButtonColor);
        SetColor(canvas, "sfx button", ButtonColor);
        foreach (string pay in new[] { "pay 5x", "pay 10x", "pay 15x", "pay 30x" }) SetColor(panel, pay, TileColor);

        m.spinButton.image.color = SpinColor;
        TMP_Text spinText = m.spinButton.GetComponentInChildren<TMP_Text>();
        if (spinText != null) spinText.color = SpinText;

        foreach (string label in new[] { "Text (TMP)", "bet label", "hint", "pays label" })
        {
            Transform t = panel.Find(label);
            if (t != null) t.GetComponent<TMP_Text>().color = Muted;
        }
        Transform title = canvas.Find("title");
        if (title != null) title.GetComponent<TMP_Text>().color = Gold;
    }

    static void SetColor(Transform parent, string name, Color c)
    {
        Transform t = parent.Find(name);
        if (t != null) t.GetComponent<Image>().color = c;
    }

    // What the panel shows before the first spin, so the Scene view looks right in edit mode too
    public static void PreviewStartState(SlotMachine m)
    {
        m.creditsText.text = "<size=44%><color=#D8B4BE>CREDITS</color></size>\n<b>1,000</b>";
        m.lastWinText.text = "<size=44%><color=#D8B4BE>LAST WIN</color></size>\n<b><color=#F2C15A>0</color></b>";
        m.bet10Button.image.color = BetOn;
        TMP_Text bet10Text = m.bet10Button.GetComponentInChildren<TMP_Text>();
        if (bet10Text != null) bet10Text.color = BetOnText;
        m.bet50Button.image.color = ButtonColor;
        m.bet100Button.image.color = ButtonColor;
        if (m.statusText != null) m.statusText.text = "READY TO PLAY";
    }

    static void LayoutMachine(SlotMachine m)
    {
        RectTransform machine = (RectTransform)m.transform;
        machine.anchoredPosition = new Vector2(-344, -15);
        machine.localScale = Vector3.one * 1.155f;

        // reelbg is drawn on the same 816x624 sheet as the machine, so it must match it
        Transform reelbg = m.transform.Find("reelbg");
        if (reelbg != null) Center((RectTransform)reelbg, Vector2.zero, new Vector2(816, 624));

        // the three windows in the art are 108x210, centred at x -125 / 5 / 135, y -39
        foreach (Image r in m.reels)
        {
            float x = r.rectTransform.anchoredPosition.x;
            float windowX = x < -50 ? -125 : (x > 50 ? 135 : 5);
            Center(r.rectTransform, new Vector2(windowX, -39), new Vector2(108, 210));
        }

        // small gold payline marks either side of the reels
        Center(NewImage(m.transform, "payline L", Gold).rectTransform, new Vector2(-210, -39), new Vector2(26, 5));
        Center(NewImage(m.transform, "payline R", Gold).rectTransform, new Vector2(220, -39), new Vector2(26, 5));

        if (m.statusText != null)
        {
            Center(m.statusText.rectTransform, new Vector2(0, -296), new Vector2(420, 50));
            m.statusText.fontSize = 24;
            m.statusText.fontStyle = FontStyles.Bold;
            m.statusText.color = Hex("FFD166");
            m.statusText.alignment = TextAlignmentOptions.Center;
        }
    }

    static void LayoutPanel(SlotMachine m, Sprite rounded)
    {
        RectTransform panel = (RectTransform)m.spinButton.transform.parent;
        Center(panel, new Vector2(395, -14), new Vector2(576, 750));
        panel.GetComponent<Image>().color = PanelColor;

        // lilac strip along the top edge
        RectTransform top = NewImage(panel, "top border", Gold).rectTransform;
        top.anchorMin = new Vector2(0, 1);
        top.anchorMax = new Vector2(1, 1);
        top.pivot = new Vector2(0.5f, 1);
        top.anchoredPosition = Vector2.zero;
        top.sizeDelta = new Vector2(0, 6);

        TopLeft(m.creditsText.rectTransform, 34, 34, 260, 110);
        m.creditsText.fontSize = 46;
        m.creditsText.color = Color.white;
        m.creditsText.alignment = TextAlignmentOptions.TopLeft;

        TopLeft(m.lastWinText.rectTransform, 282, 34, 260, 110);
        m.lastWinText.fontSize = 46;
        m.lastWinText.color = Color.white;
        m.lastWinText.alignment = TextAlignmentOptions.TopRight;

        TopLeft(NewImage(panel, "divider 1", LineColor).rectTransform, 34, 155, 509, 2);

        // the old "BET PER SPIN" text in the panel, if it's there
        Transform oldLabel = panel.Find("Text (TMP)");
        TMP_Text betLabel = oldLabel != null ? oldLabel.GetComponent<TMP_Text>() : NewText(panel, "bet label", "", 20, Muted, TextAlignmentOptions.Left);
        betLabel.text = "BET PER SPIN";
        Label(betLabel, 20, Muted, TextAlignmentOptions.Left);
        TopLeft(betLabel.rectTransform, 34, 176, 400, 30);

        Button[] bets = { m.bet10Button, m.bet50Button, m.bet100Button };
        string[] betNames = { "10", "50", "100" };
        for (int i = 0; i < bets.Length; i++)
        {
            TopLeft((RectTransform)bets[i].transform, 34 + i * 176, 221, 157, 69);
            TMP_Text t = bets[i].GetComponentInChildren<TMP_Text>();
            if (t != null)
            {
                t.text = betNames[i];
                Label(t, 26, Color.white, TextAlignmentOptions.Center);
            }
        }

        // SPIN with a darker strip under it, like a pressed-down arcade button
        TopLeft(NewImage(panel, "spin shadow", SpinShadow, rounded).rectTransform, 34, 328, 509, 100);
        RectTransform spin = (RectTransform)m.spinButton.transform;
        spin.SetAsLastSibling();
        TopLeft(spin, 34, 320, 509, 100);
        m.spinButton.image.sprite = rounded;
        m.spinButton.image.type = Image.Type.Sliced;
        m.spinButton.image.color = SpinColor;
        TMP_Text spinText = m.spinButton.GetComponentInChildren<TMP_Text>();
        if (spinText != null)
        {
            spinText.text = "SPIN";
            Label(spinText, 44, SpinText, TextAlignmentOptions.Center);
            spinText.characterSpacing = 8;
        }

        TMP_Text hint = NewText(panel, "hint", "SPACE   /   PULL THE LEVER", 17, Muted, TextAlignmentOptions.Center);
        TopLeft(hint.rectTransform, 34, 446, 509, 30);

        TopLeft(NewImage(panel, "divider 2", LineColor).rectTransform, 34, 493, 509, 2);

        TMP_Text paysLabel = NewText(panel, "pays label", "TRIPLE MATCH PAYS", 20, Muted, TextAlignmentOptions.Left);
        TopLeft(paysLabel.rectTransform, 34, 515, 400, 30);

        Sprite[] icons = { m.cherry, m.bell, m.bar, m.seven };
        string[] pays = { "5x", "10x", "15x", "30x" };
        for (int i = 0; i < icons.Length; i++)
        {
            Image tile = NewImage(panel, "pay " + pays[i], TileColor, rounded);
            TopLeft(tile.rectTransform, 34 + i * 130.3f, 559, 118, 129);

            Image icon = NewImage(tile.transform, "icon", Color.white);
            icon.sprite = icons[i];
            icon.preserveAspect = true;
            RectTransform ir = icon.rectTransform;
            ir.anchorMin = ir.anchorMax = ir.pivot = new Vector2(0.5f, 1);
            ir.anchoredPosition = new Vector2(0, -12);
            ir.sizeDelta = new Vector2(84, 72);

            TMP_Text pay = NewText(tile.transform, "pays", pays[i], 26, Gold, TextAlignmentOptions.Center);
            RectTransform pr = pay.rectTransform;
            pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(0.5f, 0);
            pr.anchoredPosition = new Vector2(0, 10);
            pr.sizeDelta = new Vector2(110, 34);
        }
    }

    static void LayoutHeaderAndFooter(SlotMachine m, Transform canvas, Sprite rounded)
    {
        TMP_Text title = NewText(canvas, "title", "NEON / ARCADE", 24, Gold, TextAlignmentOptions.Left);
        title.characterSpacing = 18;
        RectTransform tr = title.rectTransform;
        tr.pivot = new Vector2(0, 0.5f);
        tr.anchoredPosition = new Vector2(-694, 430);
        tr.sizeDelta = new Vector2(600, 40);

        Center(NewImage(canvas, "header line", LineColor).rectTransform, new Vector2(-2, 390), new Vector2(1383, 2));

        if (m.musicButton == null) m.musicButton = NewButton(canvas, "music button", "MUSIC OFF", rounded, new Vector2(493, 432), new Vector2(139, 49));
        if (m.sfxButton == null) m.sfxButton = NewButton(canvas, "sfx button", "SFX ON", rounded, new Vector2(633, 432), new Vector2(111, 49));
    }

    // ---------- helpers ----------

    static Button NewButton(Transform parent, string name, string text, Sprite sprite, Vector2 pos, Vector2 size)
    {
        Image img = NewImage(parent, name, ButtonColor, sprite);
        img.raycastTarget = true;
        Center(img.rectTransform, pos, size);
        Button b = img.gameObject.AddComponent<Button>();

        TMP_Text t = NewText(img.transform, "text", text, 17, Color.white, TextAlignmentOptions.Center);
        RectTransform r = t.rectTransform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.sizeDelta = Vector2.zero;
        return b;
    }

    static Image NewImage(Transform parent, string name, Color color, Sprite sprite = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        return img;
    }

    static TMP_Text NewText(Transform parent, string name, string text, float size, Color color, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        Label(t, size, color, align);
        t.characterSpacing = 4;
        return t;
    }

    static void Label(TMP_Text t, float size, Color color, TextAlignmentOptions align)
    {
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.fontStyle = FontStyles.Bold;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
    }

    static void Center(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void TopLeft(RectTransform rt, float left, float top, float width, float height)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(left, -top);
        rt.sizeDelta = new Vector2(width, height);
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}
