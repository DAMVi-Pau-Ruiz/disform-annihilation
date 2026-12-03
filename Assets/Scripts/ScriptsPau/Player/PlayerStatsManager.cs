using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;


[System.Serializable]
public struct PlayerStatsData
{
    public int totalHealth;
    public float currentHealth;
    public float invincibleTime;
    
    public float baseSpeed;
    public float slowMultiplier;

    public float damage;
    public float damageMultiplier;
    public float bulletsPerSecond;
    public float bulletSpeed;
}

public class PlayerStatsManager : MonoBehaviour
{
    public static PlayerStatsManager Instance {  get; private set; }

    private PlayerStatsData stats;
    private bool isInitialized;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void InitializeStats(PlayerStatsData initialStats)
    {
        stats = initialStats;
        isInitialized = true;
    }

    public void SaveStats(PlayerStatsData newStats)
    {
        if (!isInitialized)
        {
            Debug.Log("PlayerStatsManager todavia no esta inicializado");
            return;
        }

        stats = newStats;
    }

    public PlayerStatsData GetStats()
    {
        return stats;
    }

    public bool IsInitialized()
    {
        return isInitialized;
    }

    private void DestroyInstance()
    {
        if (Instance != null && Instance == this)
        {
            Destroy(gameObject);
        }
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void EndRun()
    {
        DestroyInstance();
    }
}
