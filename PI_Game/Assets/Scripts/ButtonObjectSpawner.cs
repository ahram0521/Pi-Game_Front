using UnityEngine;
using UnityEngine.UI;

public class ButtonObjectSpawner : MonoBehaviour
{
    public GameObject objectPrefab; // 생성할 게임 오브젝트 프리팹
    public Transform parentTransform; // 부모 Transform
    public int numberOfObjects = 5; // 생성할 개수

    public Button spawnButton; // UI 버튼

    private void Start()
    {
        // 버튼에 클릭 이벤트 리스너 추가
        spawnButton.onClick.AddListener(SpawnObjects);
    }

    // 버튼 클릭 이벤트 핸들러 함수
    private void SpawnObjects()
    {
        for (int i = 0; i < numberOfObjects; i++)
        {
            // 프리팹을 복제하여 새로운 게임 오브젝트 생성
            GameObject spawnedObject = Instantiate(objectPrefab, parentTransform);

            // 생성된 게임 오브젝트를 원하는 위치로 이동 또는 설정
            spawnedObject.transform.position = new Vector3(i * 2.0f, 0, 0);
        }
    }
}
