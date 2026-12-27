using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LeakClickerPuzzle : MonoBehaviour
{
    [SerializeField] private GameObject leakButtonPrefab; // ������ ������
    [SerializeField] private Transform leakContainer;     // ��������� ��� ������
    [SerializeField] private PipeLeakEvent pipeLeakEvent;

    [SerializeField] private int totalLeaks = 5; // ������� ����� ��������

    [SerializeField] private float minDistanceBetweenLeaks = 60f; // ����������� ���������� ����� ��������
    [SerializeField] private TextMeshProUGUI timerText; // ����� ��� ����������� ������� (������� � ����������)

    private List<Button> activeLeaks = new List<Button>();
    private int leaksClosed = 0;

    private float timeLeft = 10f; // ��������� �����
    private bool isTimerRunning = true;

    // ������� ����
    private Rect pipeArea = new Rect(-400, -200, 800, 400); // xMin, yMin, width, height

    void OnEnable()
    {
        timeLeft = 4f;
        isTimerRunning = true;
        GenerateRandomLeaks();
    }

    void Update()
    {
        if (isTimerRunning && timeLeft > 0)
        {
            timeLeft -= Time.unscaledDeltaTime; // �������� ���� ���� Time.timeScale = 0
            UpdateTimerUI();

            if (timeLeft <= 0)
            {
                OnTimeUp();
            }
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = Mathf.Ceil(timeLeft).ToString() + " �";
        }
    }

    private bool TryGetValidLeakPosition(out Vector2 position)
    {
        position = Vector2.zero;
        int attempts = 0;

        while (attempts < 100)
        {
            position = GetRandomPositionInPipeArea();
            
            if (!IsTooClose(position))
            {
                return true;
            }
            
            attempts++;
        }

        return false;
    }

    private void CreateAndSetupLeakButton(Vector2 position)
    {
        GameObject buttonGO = Instantiate(leakButtonPrefab, leakContainer);
        
        RectTransform rect = buttonGO.GetComponent<RectTransform>();
        rect.anchoredPosition = position;

        Button button = buttonGO.GetComponent<Button>();
        activeLeaks.Add(button);
        button.onClick.AddListener(() => CloseLeak(button));
    }

    void GenerateRandomLeaks()
    {
        for (int i = 0; i < totalLeaks; i++)
        {
            if (!TryGetValidLeakPosition(out Vector2 randomPosition))
            {
                Debug.LogWarning("�� ���� ����� ���������� ����� ��� ��������");
                continue;
            }

            CreateAndSetupLeakButton(randomPosition);
        }

        leaksClosed = 0;
    }

    Vector2 GetRandomPositionInPipeArea()
    {
        float x = Random.Range(pipeArea.xMin, pipeArea.xMax);
        float y = Random.Range(pipeArea.yMin, pipeArea.yMax);
        return new Vector2(x, y);
    }

    bool IsTooClose(Vector2 position)
    {
        foreach (Button existing in activeLeaks)
        {
            RectTransform rect = existing.GetComponent<RectTransform>();
            if (Vector2.Distance(position, rect.anchoredPosition) < minDistanceBetweenLeaks)
            {
                return true;
            }
        }
        return false;
    }

    void CloseLeak(Button clickedLeak)
    {
        clickedLeak.interactable = false;
        leaksClosed++;

        timeLeft += 0.5f; // ��������� ����� �� ������ �������� ��������
        UpdateTimerUI();

        if (leaksClosed >= totalLeaks)
        {
            Debug.Log("����������� ��������!");
            isTimerRunning = false;
            pipeLeakEvent.FinishPuzzle(0);

            // ������� ��� ������ ����� ����������
            foreach (Transform child in leakContainer)
            {
                Destroy(child.gameObject);
            }

            activeLeaks.Clear();
        }
    }

    void OnTimeUp()
    {
        Debug.Log("����� �����!");

        isTimerRunning = false;

        // ����� �������� ������� �� ��������
        // ��������: �������� ����� ��������� ��� ��������� �������

        pipeLeakEvent.FinishPuzzle(-1); // ��� ������� ��������� ����� GameOver()

        foreach (Transform child in leakContainer)
        {
            Destroy(child.gameObject);
        }

        activeLeaks.Clear();
    }
}