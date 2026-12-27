using System;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerRaycastInteract : MonoBehaviour
{
    private CinemachineCamera _playerCamera;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private float _raycastdistance = 2f;
    [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject aim;
    private Boolean isActive = true;
    private Boolean isActiveWithLongIntecat = true;

    private Interactable currentInteractable;

    void Start()
    {
        _playerCamera = GetComponentInChildren<CinemachineCamera>();
    }


    private bool TryGetInteractable(out RaycastHit hit, out Interactable interactable)
    {
        interactable = null;

        if (!Physics.Raycast(
            _playerCamera.transform.position,
            _playerCamera.transform.forward,
            out hit,
            _raycastdistance,
            interactableLayer))
        {
            return false;
        }

        interactable = hit.collider.GetComponent<Interactable>();
        return true;
    }

    private void HandleUIVisibility(RaycastHit hit)
    {
        if (hit.collider.CompareTag("InteractonUI"))
        {
            canvas.SetActive(isActiveWithLongIntecat);
        }
        else
        {
            canvas.SetActive(true);
        }
    }

    private void HandleInteractionInput(RaycastHit hit, Interactable interactable)
    {
        if (!Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        isActive = !isActive;

        if (hit.collider.CompareTag("InteractonUI"))
        {
            isActiveWithLongIntecat = !isActiveWithLongIntecat;
            aim.SetActive(isActiveWithLongIntecat);
        }

        interactable.OnInteract();
    }

    void Update()
    {
        if (!TryGetInteractable(out RaycastHit hit, out Interactable interactable))
        {
            canvas.SetActive(false);
            return;
        }

        if (interactable == null)
        {
            currentInteractable = null;
            return;
        }

        HandleUIVisibility(hit);
        currentInteractable = interactable;
        HandleInteractionInput(hit, interactable);
    }

}