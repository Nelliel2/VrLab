using UnityEngine;
using System;

public class TaskManager : MonoBehaviour
{
    public TextMesh textTask;
    public TextMesh textTime;
    private GameObject objCanvas;
    private Transform canvas;

    [Header("Задания")]
    public string[] taskTexts = new string[]
    {
        "Задание 1: Откройте левый ящик стола",
        "Задание 2: Возьмите кейс",
        "Задание 3: Эвакуируйтесь вместе с кейсом",
    };

    private int currentTaskIndex = 0;
    private bool[] tasksCompleted;
    private int completedTasksCount = 0;

    public static TaskManager instance;
    private DateTime startTime;
    private bool updateTime = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        objCanvas = GameObject.Find("Canvas");
        canvas = objCanvas.GetComponent<Transform>();
        textTask = GameObject.Find("TaskText").GetComponent<TextMesh>();
        textTime = GameObject.Find("TimeText").GetComponent<TextMesh>();

        objCanvas.SetActive(false);
        tasksCompleted = new bool[taskTexts.Length];
    }

    public void StartTaskManager()
    {
        objCanvas.SetActive(true);
        startTime = DateTime.Now;
        updateTime = true;

        currentTaskIndex = 0;
        ShowCurrentTask();
    }

    private void ShowCurrentTask()
    {
        if (textTask == null) return;

        if (currentTaskIndex < taskTexts.Length)
        {
            textTask.color = Color.white;
            textTask.text = taskTexts[currentTaskIndex];
        }
        else
        {
            updateTime = false;
            textTask.color = Color.green;
            textTask.text = "Поздравляем! Все задания выполнены!";
        }
    }

    /// <summary>
    /// Отмечает текущее задание выполненным и переключает на следующее.
    /// Возвращает true, если задание было засчитано.
    /// </summary>
    public bool CompleteCurrentTask()
    {
        if (currentTaskIndex >= taskTexts.Length) return false;
        if (tasksCompleted[currentTaskIndex]) return false;

        tasksCompleted[currentTaskIndex] = true;
        completedTasksCount++;

        currentTaskIndex++;
        ShowCurrentTask();

        if (currentTaskIndex >= taskTexts.Length)
        {
            if (canvas != null)
                canvas.position = new Vector3(canvas.position.x, 1.2f, canvas.position.z);
        }

        return true;
    }

    public int CurrentTaskIndex => currentTaskIndex;
    public int TotalTasks => taskTexts.Length;
    public int CompletedTasksCount => completedTasksCount;
    public bool AllTasksCompleted => completedTasksCount >= taskTexts.Length;

    public bool IsCurrentTask(int index)
    {
        return index == currentTaskIndex;
    }

    public bool IsTaskCompleted(int index)
    {
        if (index < 0 || index >= tasksCompleted.Length) return false;
        return tasksCompleted[index];
    }

    public void CompleteTask1()
    {
        if (IsCurrentTask(0))
            CompleteCurrentTask();
    }

    public void CompleteTask2()
    {
        if (IsCurrentTask(1))
            CompleteCurrentTask();
    }

    public void CompleteTask3()
    {
        if (IsCurrentTask(2))
            CompleteCurrentTask();
    }

    private void Update()
    {
        if (updateTime)
        {
            TimeSpan ts = DateTime.Now.Subtract(startTime);
            if (ts.Seconds < 10)
            {
                textTime.text = string.Format("Время: {0}:0{1}", ts.Minutes, ts.Seconds);
            }
            else
            {
                textTime.text = string.Format("Время: {0}:{1}", ts.Minutes, ts.Seconds);
            }
        }
    }
}