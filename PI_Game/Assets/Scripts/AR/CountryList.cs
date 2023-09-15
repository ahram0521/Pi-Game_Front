using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MainRank
{
    public string cntryCd;
    public int score;
    public string userNm;
    public int? ranking;
    public int? userSeq;
}

[System.Serializable]
public class MainRankMy
{
    public string cntryCd;
    public int score;
    public string userNm;
    public int ranking;
    public int? userSeq;
}

[System.Serializable]
public class RankMy
{
    public string cntryCd;
    public int score;
    public string userNm;
    public int ranking;
    public int userSeq;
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
