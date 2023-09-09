using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

public class LoadCountryList : MonoBehaviour
{
    public GameObject imagePrefab; // 이미지를 담을 프리팹
    public Transform parentTransform; // 생성한 오브젝트의 부모 Transform

    private GameObject[] images;
    private int boxPerLine = 4;
    private int startX = -315;
    private int flagIdx = 1;
    private int lineNumber = 1;

    private void Start()
    {
        // 이미지 URL 배열 순회
        foreach (Constants.CountryData obj in Constants.CountryConstants)
        {
            string imageUrl = Constants.FlagImagePath + obj.code;
            Debug.Log("Image :: " + imageUrl);
            StartCoroutine(LoadImage(imageUrl));

            flagIdx++;
        }
    }

    private IEnumerator LoadImage(string imageUrl)
    {
        if (imagePrefab == null)
        {
            Debug.LogWarning("Prefab, sprites, and positions must be set.");
            yield break;
        }


        // Resource 폴더에서 이미지 로드
        Sprite sprite = Resources.Load<Sprite>(imageUrl);

        // 이미지를 담을 프리팹을 복제
        GameObject imageGO = Instantiate(imagePrefab, parentTransform);

        // UI Image 컴포넌트 가져오기
        Image imageComponent = imageGO.GetComponent<Image>();

        RectTransform transform = imageGO.GetComponent<RectTransform>();

        // 이미지 설정
        imageComponent.sprite = sprite;

        int rectWidth = (int) transform.rect.width;
        int rectHeight = (int) transform.rect.height;

        float line = (float)flagIdx / (float) boxPerLine;
        int flagLine = (int) Mathf.Ceil(line);
        int boxSpace = (80 * (flagLine - 1));
        int addHeightSize = flagLine;

        int posX = startX + (210 * (lineNumber - 1));
        int posY = (rectHeight * addHeightSize + boxSpace) * -1;
        Debug.Log("rectHeight : " + rectHeight + " // flagLine : " + flagLine + " // boxSpace : " + boxSpace);

        Vector2 imagePos = new Vector2(posX, posY);

        // 이미지 위치 설정
        RectTransform rectTransform = imageGO.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = imagePos;

        lineNumber++;
        if ((float)flagIdx % (float)boxPerLine == 0)
        {
            lineNumber = 1;
        }

        // 이미지 GameObject를 배열에 저장
        //images[i] = imageGO;
    }
}
