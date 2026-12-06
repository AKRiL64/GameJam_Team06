using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;



public class EnvironmentManager: MonoBehaviour
{
    public static EnvironmentManager Instance;
    
    public GameState gameState;

    public GameObject[] cameramenToRotate;
    public Animator ElephantAnimator;
    public GameObject EndScreen;
    
    public bool isSecond = false;
    
    [SerializeField] private EventReference musicNormal;
    [SerializeField] private EventReference musicQte;
    [SerializeField] private EventReference crowd;
    [SerializeField] private EventReference elephantAppearSound;
    EventInstance music;
    private EventInstance ambient;

    public void EndMusic()
    {
        music.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        ambient.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        music.release();
        music.release();
    }

    [SerializeField] private GameObject ElephantToAppear;

    private int countOfTurnedCameramen = 0;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartCoroutine(OnEnterScene());
    }
    
    public void AddCameramen()
    {
        countOfTurnedCameramen++;
    }

    private IEnumerator OnEnterScene()
    {
        if (!isSecond)
        {
            gameState = GameState.Cutscene;
            music = RuntimeManager.CreateInstance(musicNormal);
            ambient = RuntimeManager.CreateInstance(crowd);
            ambient.start();
            music.start();
            yield return new WaitForSeconds(3f);
            ElephantToAppear.SetActive(true);
            RuntimeManager.PlayOneShot(elephantAppearSound);

            Debug.Log("gameStarted");
            gameState = GameState.Gameplay;
        }
        else
        {
            ElephantToAppear.SetActive(true);
            gameState = GameState.Cutscene;
            music = RuntimeManager.CreateInstance(musicNormal);
            ambient = RuntimeManager.CreateInstance(crowd);
            ambient.start();
            music.start();
            yield return new WaitForSeconds(2f);
            foreach (var c in cameramenToRotate)
            {
                c.transform.localScale = new Vector3(1f, 1f, -1f);
            }
            yield return new WaitForSeconds(3f);
            ElephantAnimator.SetTrigger("roar");
            RuntimeManager.PlayOneShot(elephantAppearSound);
            yield return new WaitForSeconds(4f);
            ElephantAnimator.SetTrigger("stopRoar");
            foreach (var c in cameramenToRotate)
            {
                c.transform.localScale =  new Vector3(1f, 1f, 1f);
            }
            yield return new WaitForSeconds(5f);
            EndScreen.SetActive(true);
        }
        //TODO: Shake screen
    }
}
