using UnityEngine;

public class DeadCockroach : MonoBehaviour
{
    [SerializeField] private GameObject deadedPrefab;
    private float prefabLifeTime = 10f;





    public void Spawn(Vector3 position) {
        GameObject prefab = Instantiate(deadedPrefab, position, Quaternion.identity);

        Destroy(prefab, prefabLifeTime);
    }
}
