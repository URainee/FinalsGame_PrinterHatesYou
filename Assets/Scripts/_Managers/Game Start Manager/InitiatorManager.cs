using UnityEngine;

public class InitiatorManager : MonoBehaviour
{
    public static InitiatorManager Instance { get; private set; }

    [SerializeField] private GameObject _audioSystem;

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

        AudioSystem.Instance.PlayMusic(SoundType.MUSIC, 0);
    }
}
