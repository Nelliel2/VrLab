using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EmissionController : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Материал (если пусто, возьмется с Renderer)")]
    public Material targetMaterial;

    [Header("Объекты для показа/скрытия")]
    [Tooltip("Объекты, которые будут появляться при включении")]
    public GameObject[] objectsToShow;

    [Header("Настройки свечения")]
    public float maxEmissionStrength = 50f;

    [Header("Настройки мигания")]
    public Color colorA = Color.red;
    public Color colorB = Color.blue;
    public float blinkInterval = 0.15f;

    [Header("Задержка перед включением")]
    public float turnOnDelay = 2f;

    [Header("Состояние")]
    public bool isEmitting = false;

    private Renderer rend;
    private float timer = 0f;
    private bool useColorA = true;
    private Coroutine delayCoroutine;

    private readonly string propUseEmission = "_Use_Emission";
    private readonly string propEmissionColor = "_Emission_Color";
    private readonly string propEmissionStrength = "_Emission_Strength";

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        if (targetMaterial == null && rend != null)
        {
            targetMaterial = rend.material;
        }

        if (targetMaterial != null)
        {
            targetMaterial.SetFloat(propUseEmission, 1f);
        }

        HideObjects();
    }

    private void Start()
    {
        ApplyEmission();
    }

    private void Update()
    {
        if (!isEmitting) return;

        timer += Time.deltaTime;
        if (timer >= blinkInterval)
        {
            timer = 0f;
            useColorA = !useColorA;
            ApplyEmission();
        }
    }

    private void ApplyEmission()
    {
        if (targetMaterial == null) return;

        float strength = isEmitting ? maxEmissionStrength : 0f;
        targetMaterial.SetFloat(propEmissionStrength, strength);

        Color currentColor = useColorA ? colorA : colorB;
        targetMaterial.SetColor(propEmissionColor, currentColor);
    }

    /// <summary>
    /// Назначить массив объектов.
    /// </summary>
    public void SetObjectsToShow(params GameObject[] objs)
    {
        objectsToShow = objs;
    }

    /// <summary>
    /// Добавить объект в список.
    /// </summary>
    public void AddObjectToShow(GameObject obj)
    {
        if (obj == null) return;
        if (objectsToShow == null || objectsToShow.Length == 0)
        {
            objectsToShow = new GameObject[] { obj };
            return;
        }
        List<GameObject> list = new List<GameObject>(objectsToShow);
        if (!list.Contains(obj))
        {
            list.Add(obj);
            objectsToShow = list.ToArray();
        }
    }

    /// <summary>
    /// Очистить список объектов.
    /// </summary>
    public void ClearObjectsToShow()
    {
        objectsToShow = new GameObject[0];
    }

    /// <summary>
    /// Показать все объекты.
    /// </summary>
    public void ShowObjects()
    {
        if (objectsToShow == null) return;
        foreach (var obj in objectsToShow)
        {
            if (obj != null) obj.SetActive(true);
        }
    }

    /// <summary>
    /// Скрыть все объекты.
    /// </summary>
    public void HideObjects()
    {
        if (objectsToShow == null) return;
        foreach (var obj in objectsToShow)
        {
            if (obj != null) obj.SetActive(false);
        }
    }
    public void TurnOnEmission()
    {
        if (delayCoroutine != null)
            StopCoroutine(delayCoroutine);

        delayCoroutine = StartCoroutine(DelayedTurnOn());
    }

    private IEnumerator DelayedTurnOn()
    {
        isEmitting = false;
        ApplyEmission();
        HideObjects();

        yield return new WaitForSeconds(turnOnDelay);

        isEmitting = true;
        timer = 0f;
        useColorA = true;
        ApplyEmission();
        ShowObjects();

        delayCoroutine = null;
    }

    public void TurnOnEmissionImmediate()
    {
        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
            delayCoroutine = null;
        }

        isEmitting = true;
        timer = 0f;
        useColorA = true;
        ApplyEmission();
        ShowObjects();
    }

    public void TurnOffEmission()
    {
        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
            delayCoroutine = null;
        }

        isEmitting = false;
        ApplyEmission();
        HideObjects();
    }

    public void ToggleEmission()
    {
        if (isEmitting || delayCoroutine != null)
            TurnOffEmission();
        else
            TurnOnEmission();
    }
}