using UnityEngine;

public class CockroachOnInteracteble : MonoBehaviour, Interactable
{
    private CockroachNavigation cockroachNavigation;
    private DeadedCockroach deadedCockroachPrefab;
    private float coastKill = 1f;
    private void Awake() {
        CockroachController.Increase(1);

        cockroachNavigation = GetComponentInParent<CockroachNavigation>();
        deadedCockroachPrefab = GetComponentInParent<DeadedCockroach>();

        return;
    }
    public void OnInteract() {
        if(!StaminaBar.Instance.CheckUpdate(-coastKill)) return;
        
        StaminaBar.Instance.UpdateValue(-coastKill);
        CockroachController.Decrease(1);

        cockroachNavigation.BreakCoroutine();

        deadedCockroachPrefab.SpawnDeadedPrefab(cockroachNavigation.agent.transform.position);
        Destroy(cockroachNavigation.gameObject);
    }
}
