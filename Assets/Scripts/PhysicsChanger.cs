using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRBaseInteractable))]
public class PhysicsChanger : MonoBehaviour
{
    [Header("Параметры изменения физики")]
    [Tooltip("Масса, которая установится при захвате")]
    public float newMass = 5f;

    [Tooltip("Сила, которая применится к объекту при отпускании")]
    public float throwForce = 10f;

    private XRGrabInteractable interactable;
    private Rigidbody rb;
    private float originalMass;

    private void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        if (rb != null)
            originalMass = rb.mass;

        interactable.selectEntered.AddListener(OnGrabbed);
        interactable.selectExited.AddListener(OnReleased);
    }

    private void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnGrabbed);
            interactable.selectExited.RemoveListener(OnReleased);
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (rb != null)
            rb.mass = newMass;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (rb != null)
        {
            rb.mass = originalMass;

            if (args.interactorObject is XRBaseInteractor controllerInteractor)
            {
                Transform controller = controllerInteractor.transform;
                rb.AddForce(controller.forward * throwForce, ForceMode.Impulse);
            }
        }
    }
}