using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;

    [SerializeField] int loadingSceneIndex;

    [Header("UI Panels")]
    [SerializeField] GameObject SettingsPanel;
    [SerializeField] GameObject MainCanvasPanel;

    [Header("Audio")]
    [SerializeField] AudioSource Bgm;
    [SerializeField] AudioMixer SfxMixer;

    [Header("Sliders")]
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider bgmSlider;


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }


    private void Start()
    {
        // Default UI State
        SettingsPanel.SetActive(false);
        MainCanvasPanel.SetActive(true);

        // Load saved audio values
        sfxSlider.value = PlayerPrefs.GetFloat("SfxVolume", 20);
        bgmSlider.value = PlayerPrefs.GetFloat("BgmVolume", 1);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SettingsPanel != null)
            {
                Settings();
            }
        }
    }


    public void Play()
    {
        SceneManager.LoadScene(loadingSceneIndex);
    }


    public void Settings()
    {
        bool openSettings = !SettingsPanel.activeInHierarchy;

        // Enable / Disable Settings Panel
        SettingsPanel.SetActive(openSettings);

        // Disable Main Canvas when Settings is open
        if (MainCanvasPanel != null)
        {
            MainCanvasPanel.SetActive(!openSettings);
        }
    }


    public void CloseSettings()
    {
        SettingsPanel.SetActive(false);

        if (MainCanvasPanel != null)
        {
            MainCanvasPanel.SetActive(true);
        }
    }


    public void SfxVolume()
    {
        SfxMixer.SetFloat("SfxVolume", sfxSlider.value);
        PlayerPrefs.SetFloat("SfxVolume", sfxSlider.value);
    }


    public void BgmVolume()
    {
        Bgm.volume = bgmSlider.value;
        PlayerPrefs.SetFloat("BgmVolume", bgmSlider.value);
    }
}