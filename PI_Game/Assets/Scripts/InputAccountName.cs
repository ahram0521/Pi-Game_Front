using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;

public class InputAccountName : MonoBehaviour
{
    public TMP_InputField inputField; // InputField 오브젝트를 Inspector에서 할당해주세요
    private Regex alphanumericRegex;

    private void Start()
    {
        // 영문과 숫자만 포함하는 정규식 패턴
        alphanumericRegex = new Regex("[^a-zA-Z0-9]");

        // InputField의 값이 변경되면 처리할 이벤트 함수를 등록합니다.
        inputField.onValueChanged.AddListener(ValidateInput);
    }

    private void ValidateInput(string newText)
    {
        string sanitizedText = RemoveNonAlphanumeric(newText);
        inputField.text = sanitizedText;
    }

    private string RemoveNonAlphanumeric(string input)
    {
        return alphanumericRegex.Replace(input, "");
    }
}