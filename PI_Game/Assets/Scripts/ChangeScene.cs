using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// 버튼 클릭 시 이동할 씬 파일명을 받아와서 화면 변경해주는 함수
public class ChangeScene : MonoBehaviour
{
    public Button button;
    public string sceneName;

    // Start is called before the first frame update
    void Start()
    {
        // 버튼의 클릭 이벤트에 메서드를 추가
        button.onClick.AddListener(() => ChangeSceneWithParameter(sceneName));
    }

    // 파라미터를 받아서 씬을 변경하는 메서드
    public void ChangeSceneWithParameter(string parameter)
    {
        Debug.Log("Parameter: " + parameter);
        SceneManager.LoadScene(sceneName);
    }
}
