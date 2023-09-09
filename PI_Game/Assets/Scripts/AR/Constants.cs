using UnityEngine;
using System.Collections.Generic;

public class Constants : MonoBehaviour
{
    // 상수 데이터 선언

    // 국기 이미지 기본 경로 
    public const string FlagImagePath = "CountryFlag/Icon_Flag_";

    public const int MaxPlayerHealth = 100;
    public const float PlayerSpeed = 5.0f;
    public const string GameTitle = "My Awesome Game";

    // 다른 상수 데이터들도 추가할 수 있습니다.

    // 국가 코드 / 국가명 / 국가명(한글)
    public static readonly List<CountryData> CountryConstants = new List<CountryData>
    {
        new CountryData { code = "AR", name = "ARGENTINA", nameKr = "아르헨티나"},
        new CountryData { code = "AU", name = "AUSTRALIA", nameKr = "호주"},
        new CountryData { code = "BR", name = "BRAZIL", nameKr = "브라질"},
        new CountryData { code = "CA", name = "CANADA", nameKr = "캐나다"},
        new CountryData { code = "CN", name = "CHINA", nameKr = "중국"},
        new CountryData { code = "FR", name = "FRENCH REPUBLIC", nameKr = "프랑스"},
        new CountryData { code = "DE", name = "GERMANY", nameKr = "독일"},
        new CountryData { code = "HK", name = "HONG KONG", nameKr = "홍콩"},
        new CountryData { code = "IN", name = "INDIA", nameKr = "인도"},
        new CountryData { code = "ID", name = "INDONESIA", nameKr = "인도네시아"},
        new CountryData { code = "IT", name = "ITALY", nameKr = "이탈리아"},
        new CountryData { code = "JP", name = "JAPAN", nameKr = "일본"},
        new CountryData { code = "KR", name = "KOREA", nameKr = "대한민국"},
        new CountryData { code = "MX", name = "MEXICO", nameKr = "멕시코"},
        new CountryData { code = "MN", name = "MONGOLIA", nameKr = "몽골"},
        new CountryData { code = "NG", name = "NIGERIA", nameKr = "나이지리아"},
        new CountryData { code = "PK", name = "PAKISTAN", nameKr = "파키스탄"},
        new CountryData { code = "PH", name = "PHILIPPINES", nameKr = "필리핀"},
        new CountryData { code = "TR", name = "REPUBLIC OF TURKIYE", nameKr = "튀르키예"},
        new CountryData { code = "RU", name = "RUSSIAN FEDERATION", nameKr = "러시아"},
        new CountryData { code = "SA", name = "SAUDI ARABIA", nameKr = "사우디아라비아"},
        new CountryData { code = "ZA", name = "SOUTH AFRICA", nameKr = "남아프리카공화국"},
        new CountryData { code = "TW", name = "TAIWAN", nameKr = "대만"},
        new CountryData { code = "TH", name = "THAILAND", nameKr = "태국"},
        new CountryData { code = "GB", name = "UNITED KINGDOM", nameKr = "영국"},
        new CountryData { code = "US", name = "UNITED STATES", nameKr = "미국"},
        new CountryData { code = "KP", name = "NORTH KOREA", nameKr = "북한"}
    };

    public class CountryData
    {
        public string code;
        public string name;
        public string nameKr;
        public int rank;
    }
}