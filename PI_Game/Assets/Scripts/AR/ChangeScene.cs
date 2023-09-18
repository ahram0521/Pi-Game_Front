using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// 버튼 클릭 시 이동할 씬 파일명을 받아와서 화면 변경해주는 함수
public class ChangeScene : MonoBehaviour
{
    public Button button;
    public string sceneName;
    public int useKeypadSound = 0;

    // Start is called before the first frame update
    void Start()
    {
        // 버튼의 클릭 이벤트에 메서드를 추가
        button.onClick.AddListener(() => ChangeSceneWithParameter(sceneName, useKeypadSound));
    }

    // 파라미터를 받아서 씬을 변경하는 메서드
    public void ChangeSceneWithParameter(string parameter, int useSound)
    {
        Debug.Log("Parameter: " + parameter);

        if (useSound > 0)
        {
            SoundManager.instance.PlaySFX("keypad");
        }

        SceneManager.LoadScene(sceneName);
    }
}
