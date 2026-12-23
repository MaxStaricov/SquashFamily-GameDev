using UnityEngine;

public class InteractableMenu : MonoBehaviour, Interactable
{

    [SerializeField] private GameObject List;
    private bool IsEnabled = false;
    [SerializeField] private PlayerController _playerController;
    public void OnInteract()
    {
        IsEnabled = !IsEnabled;
        List.SetActive(IsEnabled);
        _playerController.lockMove();
    }
}
