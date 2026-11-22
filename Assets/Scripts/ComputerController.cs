using UnityEngine;
using UnityEngine.Events; 
using System.Collections;
using LightMaster;

public class ComputerController : MonoBehaviour
{
    [Header("Настройки звука")]
    public AudioSource audioSource;
    public AudioClip powerOnSound;
    public AudioClip powerOffSound;

    [Header("Настройки экрана")]
    public GameObject screenContent;

    [Header("Событие первого включения")]

    public UnityEvent onFirstTimeOn;

    [Header("Состояние")]
    public bool isOn = false;
    private bool isFirstTimeOn = true;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (screenContent != null)
            screenContent.SetActive(false);
    }

    public void TurnOnComputer()
    {
        if (isOn) return;
        isOn = true;

        if (audioSource != null && powerOnSound != null)
            audioSource.PlayOneShot(powerOnSound);

        if (screenContent != null)
            screenContent.SetActive(true);

        if (isFirstTimeOn)
        {
            isFirstTimeOn = false;

            onFirstTimeOn?.Invoke();
        }
    }

    public void TurnOffComputer()
    {
        if (!isOn) return;
        isOn = false;

        if (audioSource != null && powerOffSound != null)
            audioSource.PlayOneShot(powerOffSound);

        if (screenContent != null)
            screenContent.SetActive(false);
    }

    public void ToggleComputer()
    {
        if (isOn) TurnOffComputer();
        else TurnOnComputer();
    }
}