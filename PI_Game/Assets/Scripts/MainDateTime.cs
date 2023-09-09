using UnityEngine;
using System;
using TMPro;

public class MainDateTime : MonoBehaviour
{
    public TextMeshProUGUI datetimeText;

    void Start()
    {
        ChangeDateTime();
    }

    void Update()
    {
        ChangeDateTime();
    }

    private void ChangeDateTime()
    {
        // 현재 UTC 시간 가져오기
        DateTime currentDate = DateTime.UtcNow;

        // UTC 시간을 원하는 지역의 시간대로 변환 (UTC+0 기준)
        TimeZoneInfo targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById("UTC");

        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(currentDate, targetTimeZone);

        string formattedTime = localTime.ToString("hh:mm tt");

        datetimeText.text = formattedTime;
    }
}