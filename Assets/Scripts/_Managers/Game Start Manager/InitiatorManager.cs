using UnityEngine;

public class InitiatorManager : MonoBehaviour
{
    public static InitiatorManager Instance { get; private set; }

    [SerializeField] private GameObject _audioSystem;
    [SerializeField] private GameObject _settingsSystem;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Instantiate(_audioSystem, new Vector3(0,0,0), Quaternion.identity);

        Instantiate(_settingsSystem, new Vector3(0,0,0), Quaternion.identity) ;

        AudioSystem.Instance.PlayMusic(SoundType.MUSIC, 0);
    }
}
