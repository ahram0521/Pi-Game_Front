using UnityEngine;
using System;
using TMPro;

public class MainDate : MonoBehaviour
{
    public TextMeshProUGUI dateText;

    void Start()
    {
        // Get the current date and time
        DateTime currentDate = DateTime.UtcNow;

        // UTC 시간을 원하는 지역의 시간대로 변환 (UTC+0 기준)
        TimeZoneInfo targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById("UTC");

        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(currentDate, targetTimeZone);

        string formattedDate = localTime.ToString("yyyy/MM/dd");

        dateText.text = formattedDate;
    }
}