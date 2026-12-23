
using System.Collections;
using UnityEngine;

public abstract class StatusBarController : MonoBehaviour
{
    protected Coroutine coroutine = null;
    protected float timer = 0f;

    protected abstract StatusBar TargetStatusBar { get; }
    protected abstract float IncreaseSpeed { get; }
    protected abstract float DecreaseSpeed { get; }

    protected IEnumerator RunCoroutineUpdateFix(float delta, float speed)
    {
        yield return BarUtilities.CoroutineUpdateFix(TargetStatusBar, delta, speed);

        coroutine = null;
    }

    public void UpdateValue(float delta, float speed)
    {
        if (coroutine != null)
        {
            float signDelta = Mathf.Sign(delta);
            float signAnimation = Mathf.Sign(
                TargetStatusBar.Future.value - TargetStatusBar.Present.value
            );

            if (signDelta == signAnimation)
                TargetStatusBar.Future.value += delta;
            else if (signDelta < 0 && signAnimation > 0)
                TargetStatusBar.UpdateValue(delta);
            else if (signDelta > 0 && signAnimation < 0)
            {
                BreakCoroutine();
                coroutine = StartCoroutine(RunCoroutineUpdateFix(delta, speed));
            }

            return;
        }

        BreakCoroutine();
        coroutine = StartCoroutine(RunCoroutineUpdateFix(delta, speed));

        timer = 0f;

        return;
    }

    public void UpdateValue(float delta)
    {
        if (coroutine != null)
        {
            float signDelta = Mathf.Sign(delta);
            float signAnimation = Mathf.Sign(
                TargetStatusBar.Future.value - TargetStatusBar.Present.value
            );

            if (signDelta == signAnimation)
                TargetStatusBar.Future.value += delta;
            else if (signDelta < 0 && signAnimation > 0)
                TargetStatusBar.UpdateValue(delta);
            else if (signDelta > 0 && signAnimation < 0)
            {
                BreakCoroutine();
                coroutine = StartCoroutine(
                    RunCoroutineUpdateFix(delta, IncreaseSpeed)
                );
            }

            return;
        }

        float speed = delta > 0 ? IncreaseSpeed : DecreaseSpeed;

        BreakCoroutine();
        coroutine = StartCoroutine(RunCoroutineUpdateFix(delta, speed));

        timer = 0f;

        return;
    }

    public void BreakCoroutine()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        coroutine = null;
        return;
    }

    public bool CheckEmpty()
    {
        return TargetStatusBar.Present.value <= TargetStatusBar.Present.minValue;
    }

    protected abstract void AutoUpdateStatusBar();
    public abstract void Start();


    void Update()
    {
        AutoUpdateStatusBar();
    }
}
