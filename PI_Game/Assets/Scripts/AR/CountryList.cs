using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MainRank
{
    public string cntryCd;
    public int score;
    public string userNm;
}

[System.Serializable]
public class MainRankMy
{
    public string cntryCd;
    public int score;
    public string userNm;
}

[System.Serializable]
public class AllCountryList
{
    public int cdSeq;
    public string cdGrp;
    public string cdNm;
    public string code;
}

public class CountryList : MonoBehaviour
{
    
}
