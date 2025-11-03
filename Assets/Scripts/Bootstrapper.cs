using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Bootstrapper.cs
public class Bootstrapper : MonoBehaviour
{
    private void Awake()
    {
        // Инициализируем сервисы при запуске
        var iconService = ResourceIconService.Instance;
        var dataService = ResourceDataService.Instance;
        var timerService = TimerService.Instance;

        // Убеждаемся, что Game instance создана
        var game = Game.Instance;
    }
}