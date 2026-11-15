using UnityEngine;

public class TrashBinBottom : MonoBehaviour
{
    public float destroyTime = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<SpawnTracker>(out _)) return;
        other.enabled = false;

        Destroy(other.gameObject, destroyTime); 
    }
}
