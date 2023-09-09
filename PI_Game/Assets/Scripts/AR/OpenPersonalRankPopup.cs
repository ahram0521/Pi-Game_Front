using UnityEngine;
using UnityEngine.UI;

public class OpenPersonalRankPopup : MonoBehaviour
{
    public Button button;
    public GameObject popupPanel; // 팝업을 관리하는 스크립트를 가리키는 변수
    public string popupMessage = "";

    void Start()
    {
        Debug.Log("click button");

        // 버튼 클릭 시 팝업 창을 열기 
        button.onClick.AddListener(() => OpenPopup(popupMessage));
    }

    // 팝업 창을 열기 위한 메서드
    public void OpenPopup(string message)
    {
        // .activeSelf => 팝업창의 현재 활성화 여부 체크

        Debug.Log(popupPanel.activeSelf);

        popupMessage = message;

        popupPanel.SetActive(true);
    }

    // 팝업 창을 닫기 위한 메서드
    public void ClosePopup()
    {
        popupPanel.SetActive(false);
    }
}
