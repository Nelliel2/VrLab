using UnityEngine;

public class ZoneDetectorWithObject : MonoBehaviour
{
    [Header("Голова пользователя")]
    public Transform playerHead;

    [Header("Тег объекта, который нужно отслеживать в зоне")]
    public string targetTag = "Target";

    [Header("События")]
    public UnityEngine.Events.UnityEvent onUserAndObjectInside;
    public UnityEngine.Events.UnityEvent onUserInsideWithoutObject; 

    public bool IsPlayerInside { get; private set; }
    public bool IsTargetInside { get; private set; }

    private bool wasUserAndObjectMet = false;
    private bool wasUserWithoutObjectMet = false;

    private void Start()
    {
        if (playerHead == null && Camera.main != null)
            playerHead = Camera.main.transform;
    }

    private void OnTriggerEnter(Collider other) => UpdateState(other, true);
    private void OnTriggerExit(Collider other) => UpdateState(other, false);

    private void UpdateState(Collider other, bool entered)
    {
        if (playerHead != null && IsPlayerPoint(other.transform))
        {
            IsPlayerInside = entered;
            CheckConditions();
            return;
        }

        if (HasTagInParents(other.transform, targetTag))
        {
            IsTargetInside = entered;
            CheckConditions();
        }
    }

    private void CheckConditions()
    {
        bool userAndObjectMet = IsPlayerInside && IsTargetInside;
        if (userAndObjectMet && !wasUserAndObjectMet)
        {
            onUserAndObjectInside?.Invoke();
        }
        wasUserAndObjectMet = userAndObjectMet;

        bool userWithoutObjectMet = IsPlayerInside && !IsTargetInside;
        if (userWithoutObjectMet && !wasUserWithoutObjectMet)
        {
            onUserInsideWithoutObject?.Invoke();
        }
        wasUserWithoutObjectMet = userWithoutObjectMet;
    }

    private bool IsPlayerPoint(Transform t)
    {
        return t == playerHead || t.IsChildOf(playerHead) || playerHead.IsChildOf(t);
    }

    private bool HasTagInParents(Transform t, string tag)
    {
        while (t != null)
        {
            if (t.CompareTag(tag)) return true;
            t = t.parent;
        }
        return false;
    }
}