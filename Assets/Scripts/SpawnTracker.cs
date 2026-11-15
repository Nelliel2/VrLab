using UnityEngine;

public class SpawnTracker : MonoBehaviour
{
    public System.Action onDestroyed;

    private void OnDestroy()
    {
        onDestroyed?.Invoke();
    }
}
