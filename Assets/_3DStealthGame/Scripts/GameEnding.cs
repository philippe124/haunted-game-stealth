using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameEnding : MonoBehaviour
{
    private float m_Demo_GameTimer = 0f;
    private bool m_Demo_GameTimerIsTicking = false;
    private Label m_Demo_GameTimerLabel;

    public AudioSource exitAudio;
    public AudioSource caughtAudio;
    float m_Timer;
    public float fadeDuration = 1.0f;
    public float displayImageDuration = 1.0f;
    public string mainScene = "Main";
    public GameObject player;
    public UIDocument uIDocument;

    bool m_HasAudioPlayed;
    bool m_IsPlayerAtExit;
    bool m_IsPlayerCaught;

    private VisualElement m_EndScreen;
    private VisualElement m_CaughtScreen;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {        
        m_Demo_GameTimerLabel = uIDocument.rootVisualElement.Q<Label>("TimerLabel");
        m_Demo_GameTimer = 0.0f;
        m_Demo_GameTimerIsTicking = true;
        Demo_UpdateTimerLabel();
        m_EndScreen = uIDocument.rootVisualElement.Q<VisualElement>("EndScreen");
        m_CaughtScreen = uIDocument.rootVisualElement.Q<VisualElement>("CaughtScreen");
    }
    

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            m_IsPlayerAtExit = true;
        }
    }

    public void CaughtPlayer()
    {
        m_IsPlayerCaught = true;
    }

    void Update()
    {
        if (m_Demo_GameTimerIsTicking)
        {
            m_Demo_GameTimer += Time.deltaTime;
            Demo_UpdateTimerLabel();
        }
        if (m_IsPlayerAtExit)
        {
            EndLevel(m_EndScreen, false, exitAudio);
        }
        else if (m_IsPlayerCaught)
        {
            EndLevel(m_CaughtScreen, true, caughtAudio);
        }
    }

    void EndLevel(VisualElement element, bool doRestart, AudioSource audioSource)
    {
        if (!m_HasAudioPlayed)
        {
            audioSource.Play();
            m_HasAudioPlayed = true;    
        }

        m_Timer += Time.deltaTime;
        element.style.opacity = m_Timer / fadeDuration;

        if (m_Timer > fadeDuration + displayImageDuration)
        {
            if (doRestart)
            {
                SceneManager.LoadScene(mainScene);
            }
            else 
            {
                Application.Quit();
                Time.timeScale = 0;
            }
        }
    }

    void Demo_UpdateTimerLabel()
    {
        m_Demo_GameTimerLabel.text = m_Demo_GameTimer.ToString("0.00");
    }
}
