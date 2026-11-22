using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable))]
public class HoverScaleChanger : MonoBehaviour
{
    [Header("Настройки масштабирования")]
    [Tooltip("Во сколько раз увеличивать объект при наведении")]
    public float hoverScaleMultiplier = 1.3f;

    [Tooltip("Скорость плавного изменения масштаба")]
    public float lerpSpeed = 8f;

    private XRBaseInteractable interactable;
    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        originalScale = transform.localScale;
        targetScale = originalScale;

        interactable.hoverEntered.AddListener(OnHoverEnter);
        interactable.hoverExited.AddListener(OnHoverExit);
    }

    private void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEnter);
            interactable.hoverExited.RemoveListener(OnHoverExit);
        }
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        targetScale = originalScale * hoverScaleMultiplier;
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        targetScale = originalScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * lerpSpeed
        );
    }
}