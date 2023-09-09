using UnityEngine;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPanel; // 팝업 창의 Panel GameObject
    public Text messageText; // 팝업 창에 표시될 메시지를 보여줄 Text UI

    // 팝업 창을 열기 위한 메서드
    public void OpenPopup(string message)
    {
        messageText.text = message;
        popupPanel.SetActive(true);
    }

    // 팝업 창을 닫기 위한 메서드
    public void ClosePopup()
    {
        popupPanel.SetActive(false);
    }
}
