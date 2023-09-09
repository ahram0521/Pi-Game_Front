using UnityEngine;

public class MyDataInfo : MonoBehaviour
{
    private void Start()
    {
        // DataManager 싱글톤 인스턴스에 접근
        DataManager dataManager = DataManager.Instance;

        // 데이터 사용 예시
        //Debug.Log("Player Name: " + dataManager.playerName);
        //Debug.Log("Score: " + dataManager.score);

        // 데이터 변경
        dataManager.playerName = "NewPlayer";
        dataManager.score += 10;

        // 변경된 데이터 확인
        //Debug.Log("Updated Player Name: " + dataManager.playerName);
        //Debug.Log("Updated Score: " + dataManager.score);

        //Debug.Log("connection :: " + dataManager.isConnectionFail);
    }

    private void Update()
    {
        // DataManager 싱글톤 인스턴스에 접근
        DataManager dataManager = DataManager.Instance;

        dataManager.isConnectionFail = Application.internetReachability == NetworkReachability.NotReachable;
    }
}
