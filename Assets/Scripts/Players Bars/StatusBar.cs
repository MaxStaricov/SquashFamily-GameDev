using System;
using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class StatusBar : MonoBehaviour
{
    [SerializeField] private Slider present;
    [SerializeField] private Slider future;

    public Slider Present => present;
    public Slider Future => future;

    public void SetThresholds(float min, float max) {
        present.minValue = future.minValue = min;
        present.maxValue = future.maxValue = max;

        return;
    }

    public bool SetValue(float newValue) {
        if((newValue < present.minValue) || (newValue > present.maxValue)) return false;
    
        present.value = future.value = newValue;
        return true;
    }

    public void UpdateValue(float delta) {
        present.value = Mathf.Clamp(present.value + delta, present.minValue, present.maxValue);
        future.value = Math.Clamp(future.value + delta, future.minValue, future.maxValue);

        return;
    }

    public float Capacity() {
        return Present.maxValue - Present.minValue;
    }

    public IEnumerator CoroutineUpdateFix(BarParams valueChangeParams)
    {
        float speed = valueChangeParams.speed;
        float delta = valueChangeParams.delta;
        if (speed <= 0 || delta == 0) yield break;

        float future = Mathf.Clamp(Future.value + delta, Future.minValue, Future.maxValue);
        Future.value = future;

        float volume = Mathf.Abs(future - Present.value);

        if (volume <= Mathf.Epsilon) yield break;

        // Скорость роста (ед/сек)
        float speedFill = Capacity() / speed;

        float elapsed = 0f;
        while (volume > Mathf.Epsilon)
        {
            if (!Mathf.Approximately(Future.value, future))
            {
                speedFill = Capacity() / speed;
                future = Future.value;
                volume = Mathf.Abs(future - Present.value);
                elapsed = 0f;
            }

            float deltaValue = Mathf.Min(speedFill * Time.deltaTime, volume);
            deltaValue *= Mathf.Sign(future - Present.value);

            Present.value += deltaValue;
            volume = Mathf.Abs(future - Present.value);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Present.value = future;
    }

}
