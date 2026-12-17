using UnityEngine;
using UnityEngine.UI;
using System.Collections;

using TMPro;

public class ShopStatusPanelController : MonoBehaviour
{
    [Tooltip("������ �� GameObject ����� ������ ������� (��������, Canvas Group ��� Image ��������).")]
    private GameObject statusPanelGameObject;

    [Tooltip("������ �� ��������� Text (��� TextMeshProUGUI) ������ ����� ������ ��� ����������� ���������.")]
    public TMPro.TextMeshProUGUI statusText; 

    [Tooltip("������������ (� ��������), �� ������� ������ ����� ������.")]
    private float displayDuration = 3f; 

    private void Awake()
    {
        // ���������, ��������� �� ����������� ���������� � ����������.
        if (statusPanelGameObject == null)
        {
            Debug.LogError("StatusPanelController: 'Status Panel GameObject' �� �������� � ����������!", this);
        }
        if (statusText == null)
        {
            Debug.LogError("StatusPanelController: 'Status Text' ��������� �� �������� � ����������!", this);
        }

        if (statusPanelGameObject != null)
        {
            statusPanelGameObject.SetActive(false);
        }
    }

    public void ShowStatusPanel(string message)
    {
        // �������� �� null, ����� �������� ������, ���� ���������� �� ���������.
        if (statusPanelGameObject == null || statusText == null)
        {
            Debug.LogError("���������� ���������� ������ �������: ����������� ����������� ������. ��������� ���������� � ����������.", this);
            return;
        }

        statusText.text = message;

        statusPanelGameObject.SetActive(true);

        StartCoroutine(HidePanelAfterDelay(displayDuration));
    }


    private IEnumerator HidePanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (statusPanelGameObject != null)
        {
            statusPanelGameObject.SetActive(false);
        }
    }
}