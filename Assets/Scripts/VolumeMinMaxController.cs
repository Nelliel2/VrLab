using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeMinMaxController : MonoBehaviour
{
    [Header("UI")]
    public Slider volumeSlider;

    [Header("Audio")]
    public AudioMixer masterMixer;
    public string exposedParamName = "MasterVol";

    private void Start()
    {
        if (volumeSlider == null)
        {
            Debug.LogWarning("VolumeSliderController: volumeSlider не назначен");
            return;
        }

        // Подписываемся на изменение
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

        // Применяем начальное значение
        OnVolumeChanged(volumeSlider.value);
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        }
    }

    private void OnVolumeChanged(float linearVolume)
    {
        if (masterMixer == null) return;

        linearVolume = Mathf.Clamp(linearVolume, 0.0001f, 1f);
        float dB = Mathf.Log10(linearVolume) * 20f;

        bool success = masterMixer.SetFloat(exposedParamName, dB);
        if (!success)
        {
            Debug.LogWarning($"Параметр '{exposedParamName}' не найден в AudioMixer!");
        }
    }
}