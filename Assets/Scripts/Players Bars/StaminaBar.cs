
using UnityEngine;

public class StaminaBar : StatusBarController
{
    [SerializeField] private StatusBar stamina;
    private SatietyBar satiety;

    public float speedIncrease = 60f;
    public float speedDecrease = 1f;
    public float wait = 10f;

    public StatusBar StatusBar => stamina;

    protected override StatusBar TargetStatusBar => stamina;
    protected override float IncreaseSpeed => speedIncrease;
    protected override float DecreaseSpeed => speedDecrease;

    public static StaminaBar Instance { get; private set; }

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

    public bool CheckUpdate(float delta)
    {
        return stamina.Present.value + delta >= stamina.Present.minValue;
    }

    protected override void AutoUpdateStatusBar()
    {
        if (coroutine == null)
        {
            timer += Time.deltaTime;
        }

        if (timer >= wait && stamina.Present.value < satiety.StatusBar.Present.value)
        {
            BreakCoroutine();

            float delta = satiety.StatusBar.Present.value - stamina.Present.value;

            coroutine = StartCoroutine(
                RunCoroutineUpdateFix(new BarParams(delta, speedIncrease))
            );
        }

        if (timer >= wait)
        {
            timer = 0;
        }

        return;
    }

    public override void Start()
    {
        satiety = SatietyBar.Instance;

        stamina.SetThresholds(0, 100);
        stamina.SetValue(0);

        UpdateValue(new BarParams(stamina.Present.maxValue, SatietyBar.Instance.speedIncrease));
    }
}
