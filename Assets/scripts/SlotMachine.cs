using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System.Globalization;

public class SlotMachine : MonoBehaviour
{
    [Header("Reels")]
    public Image[] reels;
    public Sprite[] symbols;

    [Header("Controls")]
    public Button spinButton;
    public Button bet10Button;
    public Button bet50Button;
    public Button bet100Button;
    public Image lever;          // click the lever to spin
    public Button musicButton;   // optional
    public Button sfxButton;     // optional

    [Header("Display")]
    public TMP_Text creditsText;
    public TMP_Text lastWinText;
    public TMP_Text statusText;  // "READY TO PLAY" strip under the reels

    [Header("Payout Symbols")]
    public Sprite cherry;
    public Sprite bell;
    public Sprite bar;
    public Sprite seven;

    [Header("Audio")]
    public AudioClip music;      // optional background loop

    [Header("Animation")]
    public float spinDuration = 2.5f;
    public float spinSpeed = 0.08f;
    public float stopDelay = 0.5f;

    const int CellsPerReel = 4;  // above, center, below, and one waiting off-screen

    private int credits = 1000;
    private int bet = 10;
    private int lastWin = 0;

    private bool isSpinning;
    private int completedReels;
    private Image[][] reelImages;
    private int[] results;

    private AudioSource sfx, spinLoop, musicSource;
    private AudioClip clickClip, latchClip, whirrClip, brakeClip, winClip;
    private bool sfxOn = true, musicOn = false;
    private Image leverBall, leverPole;

    void Start()
    {
        Canvas.ForceUpdateCanvases();

        reelImages = new Image[reels.Length][];
        results = new int[reels.Length];

        for (int i = 0; i < reels.Length; i++)
        {
            CreateReel(i);
        }

        SetupAudio();
        SetupLever();

        bet10Button.onClick.AddListener(() => SetBet(10));
        bet50Button.onClick.AddListener(() => SetBet(50));
        bet100Button.onClick.AddListener(() => SetBet(100));

        if (musicButton) musicButton.onClick.AddListener(ToggleMusic);
        if (sfxButton) sfxButton.onClick.AddListener(ToggleSfx);

        SetStatus("READY TO PLAY");
        UpdateUI();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Spin();
        }
    }

    // ---------- setup ----------

    void SetupAudio()
    {
        sfx = gameObject.AddComponent<AudioSource>();
        spinLoop = gameObject.AddComponent<AudioSource>();
        spinLoop.loop = true;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.34f;
        // the reference's music is the "swing" loop in Sounds/Resources
        if (music == null) music = Resources.Load<AudioClip>("swing");
        musicSource.clip = music;

        // the .wav files live in Sounds/Resources
        clickClip = Resources.Load<AudioClip>("click");
        latchClip = Resources.Load<AudioClip>("latch");
        whirrClip = Resources.Load<AudioClip>("whirr");
        brakeClip = Resources.Load<AudioClip>("brake");
        winClip = Resources.Load<AudioClip>("win");
        spinLoop.clip = whirrClip;
    }

    void SetupLever()
    {
        if (lever == null) return;

        // Split the lever sheet into a ball and a pole so the pull can tilt towards the player
        // like the reference: the ball drops past the hinge and grows as it comes closer.
        Texture2D tex = lever.sprite.texture;
        float k = tex.width / 816f;
        leverPole = LeverPart("lever pole", Sprite.Create(tex, new Rect(705 * k, 58 * k, 28 * k, 180 * k), new Vector2(0.5f, 0f)), new Vector2(0.5f, 0f));
        leverBall = LeverPart("lever ball", Sprite.Create(tex, new Rect(672 * k, 235 * k, 94 * k, 95 * k), new Vector2(0.5f, 0.5f)), new Vector2(0.5f, 0.5f));
        PoseLever(0);
        lever.color = Color.clear; // the original stays as the invisible click target

        // the lever sprite is mostly transparent; only its drawn pixels should be clickable
        if (lever.sprite != null && lever.sprite.texture.isReadable)
        {
            lever.alphaHitTestMinimumThreshold = 0.5f;
            Button b = lever.GetComponent<Button>();
            if (b == null) b = lever.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(Spin);
        }
        else
        {
            Debug.LogWarning("Lever click is off: tick Read/Write on the lever sprite's import settings and Apply.");
        }
    }

    void CreateReel(int index)
    {
        Image original = reels[index];
        RectTransform window = original.rectTransform;
        float cell = window.rect.height / 2f;

        Sprite initialSprite = original.sprite != null ? original.sprite : RandomSymbol();

        original.sprite = null;
        original.color = Color.clear;
        original.raycastTarget = false;

        if (window.GetComponent<RectMask2D>() == null)
        {
            window.gameObject.AddComponent<RectMask2D>();
        }

        reelImages[index] = new Image[CellsPerReel];

        for (int j = 0; j < CellsPerReel; j++)
        {
            GameObject obj = new GameObject(
                "Symbol_" + j,
                typeof(RectTransform),
                typeof(Image)
            );

            obj.transform.SetParent(window, false);

            RectTransform rect = obj.GetComponent<RectTransform>();

            // each cell is half the window tall, so the center symbol shows
            // whole and the ones above and below peek in, like the reference
            rect.anchorMin = new Vector2(0, 0.5f);
            rect.anchorMax = new Vector2(1, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(0, cell * 0.95f);
            rect.anchoredPosition = new Vector2(0, (j - 1) * cell);

            Image img = obj.GetComponent<Image>();
            img.sprite = j == 1 ? initialSprite : RandomSymbol();
            img.preserveAspect = true;
            img.raycastTarget = false;

            reelImages[index][j] = img;
        }
    }

    Sprite RandomSymbol()
    {
        return symbols[Random.Range(0, symbols.Length)];
    }

    // ---------- UI ----------

    public void SetBet(int amount)
    {
        if (isSpinning)
            return;

        if (amount != 10 && amount != 50 && amount != 100)
            return;

        bet = amount;
        Play(clickClip);

        UpdateUI();
    }

    static string Fmt(int n)
    {
        return n.ToString("#,0", CultureInfo.InvariantCulture);
    }

    static string Label(string s)
    {
        return "<size=44%><color=#D8B4BE>" + s + "</color></size>\n";
    }

    void SetStatus(string message)
    {
        if (statusText) statusText.text = message;
    }

    void UpdateUI()
    {
        creditsText.text = Label("CREDITS") + "<b>" + Fmt(credits) + "</b>";
        lastWinText.text = Label("LAST WIN") + "<b><color=#F2C15A>" + Fmt(lastWin) + "</color></b>";

        spinButton.interactable = !isSpinning && credits >= bet;

        StyleBet(bet10Button, bet == 10);
        StyleBet(bet50Button, bet == 50);
        StyleBet(bet100Button, bet == 100);

        if (musicButton) SetButtonText(musicButton, musicOn ? "MUSIC ON" : "MUSIC OFF");
        if (sfxButton) SetButtonText(sfxButton, sfxOn ? "SFX ON" : "SFX OFF");
    }

    void StyleBet(Button b, bool selected)
    {
        b.interactable = !isSpinning;
        b.image.color = selected ? ArcadeLayout.BetOn : ArcadeLayout.ButtonColor;
        TMP_Text t = b.GetComponentInChildren<TMP_Text>();
        if (t) t.color = selected ? ArcadeLayout.BetOnText : Color.white;
    }

    static void SetButtonText(Button b, string text)
    {
        TMP_Text t = b.GetComponentInChildren<TMP_Text>();
        if (t) t.text = text;
    }

    void ToggleSfx()
    {
        sfxOn = !sfxOn;
        if (!sfxOn) spinLoop.Stop();
        Play(clickClip);
        UpdateUI();
    }

    void ToggleMusic()
    {
        musicOn = !musicOn;
        if (musicOn && music) musicSource.Play(); else musicSource.Stop();
        Debug.Log("Music " + (musicOn ? "on" : "off") + ", clip: " + (music ? music.name : "none"));
        Play(clickClip);
        UpdateUI();
    }

    void Play(AudioClip clip)
    {
        if (sfxOn && clip) sfx.PlayOneShot(clip);
    }

    // ---------- spin ----------

    public void Spin()
    {
        if (isSpinning || symbols.Length == 0)
            return;

        if (credits < bet)
        {
            SetStatus("NOT ENOUGH CREDITS");
            return;
        }

        isSpinning = true;
        completedReels = 0;

        credits -= bet;

        SetStatus("SPINNING...");
        UpdateUI();

        StartCoroutine(PullLever());
        Play(latchClip);
        if (sfxOn && whirrClip) spinLoop.Play();

        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(0, symbols.Length);

            StartCoroutine(AnimateReel(
                i,
                spinDuration + i * stopDelay
            ));
        }
    }

    Image LeverPart(string name, Sprite sprite, Vector2 pivot)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(lever.transform.parent, false);
        go.transform.SetSiblingIndex(lever.transform.GetSiblingIndex());
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = pivot;
        return img;
    }

    // p = 0 up, 1 fully pulled. Same perspective maths as the reference (art pixels, y down).
    void PoseLever(float p)
    {
        const float x = 718.5f, hinge = 530f, poleBottom = 566f;
        float a = (32f + 61f * p) * Mathf.Deg2Rad;
        float s = 0.72444f / (1f - 0.52f * Mathf.Sin(a));
        float ballY = hinge - 221.7f * Mathf.Cos(a) * s;

        RectTransform pole = leverPole.rectTransform;
        pole.anchoredPosition = new Vector2(x - 408f, 312f - poleBottom);
        pole.sizeDelta = new Vector2(28f * s, poleBottom - ballY);

        RectTransform ball = leverBall.rectTransform;
        ball.anchoredPosition = new Vector2(x - 408f, 312f - ballY);
        ball.sizeDelta = new Vector2(94f * s, 95f * s);
    }

    IEnumerator PullLever()
    {
        if (lever == null) yield break;

        for (float t = 0; t < 0.18f; t += Time.deltaTime)
        {
            PoseLever(t / 0.18f);
            yield return null;
        }
        PoseLever(1);
        yield return new WaitForSeconds(0.08f);
        for (float t = 0; t < 0.35f; t += Time.deltaTime)
        {
            PoseLever(Mathf.Pow(1 - t / 0.35f, 3)); // springs back, fast then slow
            yield return null;
        }
        PoseLever(0);
    }

    IEnumerator AnimateReel(int index, float duration)
    {
        Image[] cells = reelImages[index];

        float cell = reels[index].rectTransform.rect.height / 2f;

        int steps = Mathf.Max(
            8,
            Mathf.RoundToInt(
                duration / Mathf.Max(0.03f, spinSpeed)
            )
        );

        float elapsed = 0f;
        int previousStep = 0;

        foreach (Image c in cells) c.color = Color.white;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float progress = t * t * (3f - 2f * t);

            float travel = progress * steps;

            int step = Mathf.Min(
                Mathf.FloorToInt(travel),
                steps
            );

            // every step, each symbol moves down one cell and a new one enters at the top
            while (previousStep < step)
            {
                for (int k = 0; k < CellsPerReel - 1; k++)
                    cells[k].sprite = cells[k + 1].sprite;

                previousStep++;

                // the result enters two steps early so it lands in the center (cell 1)
                cells[CellsPerReel - 1].sprite = previousStep == steps - 2
                    ? symbols[results[index]]
                    : RandomSymbol();
            }

            float offset = (travel - step) * cell;

            for (int k = 0; k < CellsPerReel; k++)
                cells[k].rectTransform.anchoredPosition =
                    new Vector2(0, (k - 1) * cell - offset);

            yield return null;
        }

        cells[1].sprite = symbols[results[index]];

        for (int k = 0; k < CellsPerReel; k++)
            cells[k].rectTransform.anchoredPosition =
                new Vector2(0, (k - 1) * cell);

        Play(brakeClip);

        completedReels++;

        if (completedReels == reels.Length)
        {
            spinLoop.Stop();

            yield return StartCoroutine(CheckResult());

            isSpinning = false;

            UpdateUI();
        }
    }

    IEnumerator CheckResult()
    {
        bool jackpot = results.Length == 3;

        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != results[0])
                jackpot = false;
        }

        int multiplier = 0;

        if (jackpot)
        {
            Sprite winner = symbols[results[0]];

            if (winner == cherry)
                multiplier = 5;
            else if (winner == bell)
                multiplier = 10;
            else if (winner == bar)
                multiplier = 15;
            else if (winner == seven)
                multiplier = 30;
        }

        if (multiplier > 0)
        {
            lastWin = bet * multiplier;
            credits += lastWin;

            SetStatus("YOU WIN  +" + Fmt(lastWin));
            UpdateUI();
            Play(winClip);

            yield return StartCoroutine(JackpotEffect());
        }
        else
        {
            SetStatus("TRY AGAIN");
        }

        if (credits == 0)
        {
            yield return new WaitForSeconds(1f);

            credits = 1000;
            bet = 10;

            SetStatus("CREDITS REFILLED");
        }
    }

    IEnumerator JackpotEffect()
    {
        for (int flash = 0; flash < 3; flash++)
        {
            foreach (Image[] reel in reelImages)
                reel[1].color = new Color(1f, 0.85f, 0.3f);

            yield return new WaitForSeconds(0.15f);

            foreach (Image[] reel in reelImages)
                reel[1].color = Color.white;

            yield return new WaitForSeconds(0.15f);
        }
    }
}
