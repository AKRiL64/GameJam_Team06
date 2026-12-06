using System.Collections;
using FMODUnity;
using UnityEngine;



public class EnvironmentManager: MonoBehaviour
{
    public static EnvironmentManager Instance;
    
    public GameState gameState;
    
    [SerializeField] private EventReference musicNormal;
    [SerializeField] private EventReference musicQte;
    [SerializeField] private EventReference elephantAppearSound;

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
        gameState = GameState.Cutscene;
        yield return new WaitForSeconds(3f);
        ElephantToAppear.SetActive(true);
        //RuntimeManager.PlayOneShot(elephantAppearSound);
        Debug.Log("gameStarted");
        gameState = GameState.Gameplay;
        //TODO: Shake screen
    }
}
