using FMODUnity;
using UnityEngine;



public class EnvironmentManager: MonoBehaviour
{
    public static EnvironmentManager Instance;
    
    public GameState gameState;
    
    [SerializeField] private EventReference musicNormal;
    [SerializeField] private EventReference musicQte;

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
    
    public void AddCameramen()
    {
        countOfTurnedCameramen++;
    }
}
