using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

// ResourceButton.cs
public class ResourceButton : MonoBehaviour
{
    [SerializeField] private ResourceType resourceType;

    private Button button;
    private Image image;
    private ResourceTimingData timingData;

    private bool isActive = true;
    private bool isGameRunning = true;

    private void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();

        // Получаем данные через сервис
        timingData = ResourceDataService.Instance.GetTimingData(resourceType);

        if (timingData == null)
        {
            Debug.LogError($"Timing data for {resourceType} not found!");
            return;
        }

        button.onClick.AddListener(OnButtonClicked);
    }

    private void Start()
    {
        // Устанавливаем активный спрайт
        ResourceIconService.Instance.SetActiveSprite(resourceType, image);

        // Запускаем таймер распада
        StartDecayTimer();
    }

    private void OnButtonClicked()
    {
        if (!isActive || !isGameRunning) return;

        // Останавливаем предыдущий таймер и запускаем обогащение
        StopAllCoroutines();
        StartEnrichment();
    }

    private void StartDecayTimer()
    {
        TimerService.Instance.StartTimer(timingData.decayTime, () =>
        {
            if (isActive && isGameRunning)
            {
                Game.Instance.GameOver();
            }
        });
    }

    private void StartEnrichment()
    {
        isActive = false;
        ResourceIconService.Instance.SetInactiveSprite(resourceType, image);
        button.interactable = false;

        TimerService.Instance.StartTimer(timingData.enrichmentTime, () =>
        {
            if (isGameRunning)
            {
                CompleteEnrichment();
            }
        });
    }

    private void CompleteEnrichment()
    {
        isActive = true;
        button.interactable = true;
        ResourceIconService.Instance.SetActiveSprite(resourceType, image);
        StartDecayTimer();
    }

    public void SetGameRunning(bool running)
    {
        isGameRunning = running;
        if (!running)
        {
            StopAllCoroutines();
        }
    }
}
