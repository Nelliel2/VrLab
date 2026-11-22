using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabMaterialSwitcher : MonoBehaviour
{
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material grabbedMaterial;

    private XRGrabInteractable grabInteractable;
    private Renderer rend;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rend = GetComponent<Renderer>();
        if (normalMaterial == null)
            normalMaterial = rend.material;
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        rend.material = grabbedMaterial;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        rend.material = normalMaterial;
    }
}