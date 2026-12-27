
using UnityEngine;
using UnityEngine.UI;

public class SatietyBar : StatusBarController
{
    [SerializeField] private StatusBar satiety;
    [SerializeField] private Gradient gradient;
    [SerializeField] private Image fill;

    public float speedIncrease { get; set; } = 3f;
    public float speedDecrease { get; set; } = 1f;

    public float timeWait { get; set; } = 6f;
    public float decreaseAmount { get; private set; } = 1f;

    public StatusBar StatusBar => satiety;

    protected override StatusBar TargetStatusBar => satiety;
    protected override float IncreaseSpeed => speedIncrease;
    protected override float DecreaseSpeed => speedDecrease;

    public static SatietyBar Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        return;
    }

    protected override void AutoUpdateStatusBar()
    {
        if (coroutine == null)
        {
            timer += Time.deltaTime;
        }

        if (timer >= timeWait)
        {
            BreakCoroutine();
            coroutine = StartCoroutine(
                RunCoroutineUpdateFix(new BarParams(-decreaseAmount, 0.1f))
            );
            timer = 0;
        }

        fill.color = gradient.Evaluate(satiety.Present.normalizedValue);

        if (CheckEmpty())
        {
            string[] frases = GameManager.Instance.losePhrases;
            string frase = frases[UnityEngine.Random.Range(0, frases.Length)];
            GameManager.Instance.Lose(frase);
        }

        return;
    }

    public override void Start()
    {
        satiety.SetThresholds(0, 100);
        satiety.SetValue(0);

        UpdateValue(satiety.Present.maxValue);
    }
}
