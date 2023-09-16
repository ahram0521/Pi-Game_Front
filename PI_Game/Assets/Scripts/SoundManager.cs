using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance; // 싱글톤 인스턴스

    private Slider bgm_slider; // BGM 음량 조절 슬라이더
    private Slider sfx_slider; // SFX 음량 조절 슬라이더

    private AudioSource bgm_player; // BGM 플레이어
    private AudioSource sfx_player; // 효과음 플레이어

    public AudioClip main_clip; // 메인 씬 BGM
    public AudioClip ingame_clip; // 인게임 씬 BGM
    public AudioClip keypad_clip; // keypad 효과음

    void Awake()
    {
        // 싱글톤 패턴 구현
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject); // 씬 전환 시 파괴되지 않도록 설정
            SceneManager.sceneLoaded += OnSceneLoaded; // 씬 로드 이벤트에 핸들러 추가
        }
        else
        {
            Destroy(this.gameObject);
        }

        InitSoundManager();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬이 바뀌었을 때 SoundManager를 초기화
        InitSoundManager();

        // BGM 슬라이더의 값을 BGM 플레이어의 볼륨 값으로 설정
        if (bgm_slider && bgm_player)
        {
            bgm_slider.value = bgm_player.volume;
        }

        if (sfx_slider && sfx_player)
        {
            sfx_slider.value = sfx_player.volume;
        }
    }

    void InitSoundManager()
    {
        // 오디오 소스 컴포넌트 참조
        bgm_player = GameObject.Find("BGM Player").GetComponent<AudioSource>();
        sfx_player = GameObject.Find("Sfx Player").GetComponent<AudioSource>();

        ChangeBgmSound(bgm_player.volume);

        GameObject canvas = GameObject.Find("MainStageCanvas");

        if (canvas)
        {
            bgm_slider = canvas.transform.Find("NewPopup/popup/BGM Slider").GetComponent<Slider>();
            sfx_slider = canvas.transform.Find("NewPopup/popup/SE Slider").GetComponent<Slider>();

            // 슬라이더 이벤트 리스너 설정
            bgm_slider.onValueChanged.AddListener(ChangeBgmSound);
            sfx_slider.onValueChanged.AddListener(ChangeSfxSound);

            // 초기 설정: BGM 슬라이더의 값을 BGM 플레이어의 볼륨 값으로 설정
            bgm_slider.value = bgm_player.volume;
            sfx_slider.value = sfx_player.volume;
        }
    }


    // 씬 이름에 따라 BGM 재생
    public void PlayBGM(string sceneName = "main")
    {
        bgm_player.clip = sceneName == "ingame" ? ingame_clip : main_clip;

        bgm_player.Play();
    }

    // SFX 이름에 따라 효과음 재생
    public void PlaySFX(string sfxName)
    {
        if (sfxName == "keypad")
        {
            sfx_player.clip = keypad_clip;
            sfx_player.Play();
        }
    }

    // BGM 음량 조절 함수
    public void ChangeBgmSound(float value)
    {
        bgm_player.volume = value;
    }

    // SFX 음량 조절 함수
    public void ChangeSfxSound(float value)
    {
        sfx_player.volume = value;
    }

    public AudioClip keypadClip; // keypad 효과음 (이중으로 추가된 것 같아서 필요하면 삭제해야 합니다.)

    // keypad 효과음 재생 함수
    public void PlayKeypadSound()
    {
        sfx_player.clip = keypadClip;
        sfx_player.Play();
    }
}