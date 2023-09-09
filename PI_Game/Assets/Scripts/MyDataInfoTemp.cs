using UnityEngine;

//[System.Serializable]
//public class MainRank
//{
//    public string cntryCd;
//    public int score;
//}

public class MyDataInfoTemp : MonoBehaviour
{
    public string jsonArrayText = "[{\"cntryCd\":\"KR\",\"score\":10000},{\"cntryCd\":\"US\",\"score\":5000},{\"cntryCd\":\"JP\",\"score\":1000}]";

    void Start()
    {
        // JSON 데이터를 C# 객체로 변환
        MainRank[] mainRanks = JsonHelper.FromJson<MainRank>(jsonArrayText);

        MainRank first = mainRanks[0];

        Debug.Log("first ++ " + first.cntryCd);

        //foreach (MainRank rank in mainRanks)
        //{
        //    Debug.Log("Country Code: " + rank.cntryCd);
        //    Debug.Log("Score: " + rank.score);
        //}
    }
}
