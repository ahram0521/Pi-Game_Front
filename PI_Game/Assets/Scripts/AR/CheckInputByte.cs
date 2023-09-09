using UnityEngine;
using UnityEngine.UI;

public class CheckInputByte : MonoBehaviour
{
    public InputField inputField;
    public int maxBytes = 6; // 6바이트 제한 

    private void Start()
    {
        // Add a listener to the input field's value changed event
        inputField.onValueChanged.AddListener(OnInputValueChanged);
    }

    private void OnInputValueChanged(string newText)
    {
        // Convert the input string to bytes using UTF-8 encoding
        byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(newText);

        // If the byte length exceeds the limit, truncate the input
        if (utf8Bytes.Length > maxBytes)
        {
            string truncatedText = System.Text.Encoding.UTF8.GetString(utf8Bytes, 0, maxBytes);
            inputField.text = truncatedText;
        }
    }
}
