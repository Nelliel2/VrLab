using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    [Tooltip("Префаб объекта для создания")]
    public GameObject prefab;

    [Tooltip("Точка появления (если не задана — используется позиция этого объекта)")]
    public Transform spawnPoint;

    [Header("Ограничение количества")]
    [Tooltip("Включить ограничение на количество объектов")]
    public bool useLimit = false;

    [Tooltip("Максимальное количество одновременно существующих объектов")]
    [Min(1)]
    public int maxObjects = 10;

    private int currentCount = 0;

    /// <summary>
    /// Текущее количество заспавненных объектов.
    /// </summary>
    public int CurrentCount => currentCount;

    /// <summary>
    /// Создаёт объект. Вызывайте этот метод откуда угодно.
    /// </summary>
    public void SpawnObject()
    {
        if (prefab == null)
        {
            Debug.LogError("Префаб не назначен!");
            return;
        }

        if (useLimit && currentCount >= maxObjects)
        {
            Debug.Log($"Достигнут лимит объектов ({maxObjects}).");
            return;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        GameObject spawned = Instantiate(prefab, position, rotation);
        currentCount++;

        // Уменьшаем счётчик, когда объект уничтожается
        var tracker = spawned.AddComponent<SpawnTracker>();
        tracker.onDestroyed = () => currentCount--;
    }
}