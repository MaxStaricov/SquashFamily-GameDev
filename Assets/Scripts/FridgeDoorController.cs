using UnityEngine;

public class FridgeDoorController : MonoBehaviour,Interactable
{

    [SerializeField] private Animator animator;
    private bool isOpen = false;
    [SerializeField] private Light fridgeLight;

    public void OnInteract()
    {
        isOpen = !isOpen;
        if (isOpen)
        {
            fridgeLight.gameObject.SetActive(true);
            animator.SetBool("isOpen", true);
        }
        else
        {
            fridgeLight.gameObject.SetActive(false);
            animator.SetBool("isOpen", false);
        }
    }

}
