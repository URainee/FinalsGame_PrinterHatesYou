using UnityEngine;
using UnityEngine.UI;

public class SettingsSystem : MonoBehaviour
{
    public static SettingsSystem Instance { get; private set; }

    [Header("Sliders")]

    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Slider _musicSlider;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;

        // DontDestroyOnLoad(this.gameObject);
    }

    private void Start()
    {
        _musicSlider.onValueChanged.AddListener(OnMusicChange);

        _sfxSlider.onValueChanged.AddListener(OnSFXChange);
    }

    private void OnMusicChange(float _sliderValue)
    {
        AudioSystem.Instance.MusicAudioSource.volume = _sliderValue;
    }

    private void OnSFXChange(float _sliderValue)
    {
        AudioSystem.Instance.SFXAudioSource.volume = _sliderValue;
        AudioSystem.Instance.LoopAudioSource.volume = _sliderValue;
    }
}
