
using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour, IHealthSystem
{
    [Header("Health")]
    [SerializeField] private int totalHealth = 10;
    [SerializeField] private float invincibleTime = 1f;

    [Header("Movement")]
    [SerializeField] private float baseSpeed = 10f;
    [SerializeField] private float slowMultiplier = 0.5f;

    [Header("Combat")]
    [SerializeField] private float  damage = 1;
    [SerializeField] private float damageMultiplier = 1;
    [SerializeField] private float bulletsPerSecond = 2f;
    [SerializeField] private float bulletSpeed = 15;

    private float currentHealth;
    private bool isInvincible;
    private PlayerSaveable playerSaveable;

    private void Awake()
    {
        playerSaveable = GetComponent<PlayerSaveable>();

        if (!PlayerStatsManager.Instance.IsInitialized())
        {
            currentHealth = totalHealth;

            PlayerStatsData initialStats = new PlayerStatsData
            {
                totalHealth = totalHealth,
                currentHealth = currentHealth,
                invincibleTime = invincibleTime,
                baseSpeed = baseSpeed,
                slowMultiplier = slowMultiplier,
                damage = damage,
                damageMultiplier = damageMultiplier,
                bulletsPerSecond = bulletsPerSecond,
                bulletSpeed = bulletSpeed
            };

            PlayerStatsManager.Instance.InitializeStats(initialStats);
        }
        else
        {
            LoadManagerStats();
        }
    }
    //#####################################################
    //Sistema de vida
    //#####################################################
    
    //Getter de la vida actual
    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    //Getter de la vida total del player
    public int GetTotalHealth()
    {
        return totalHealth;
    }

    //#####################################################
    //Movimiento
    //#####################################################

    //Getter de la velocidad base
    public float GetBaseSpeed()
    {
        return baseSpeed;
    }

    //Getter de la velocidad reducida
    public float GetSlowSpeed()
    {
        return baseSpeed * slowMultiplier;
    }

    //#####################################################
    //Daño
    //#####################################################

    //Getter de daño total
    public float GetTotalDamage()
    {
        return CalculateTotalDamage();
    }
    
    //Calculo de daño * multi
    private float CalculateTotalDamage()
    {
        return damage * damageMultiplier;
    }

    //Getter del multi de daño
    public float GetDamageMultiplier()
    {
        return damageMultiplier;
    }

    //Getter del daño base
    public float GetBaseDamage()
    {
        return damage;
    }

    //Añade daño base
    public void AddBaseDamage(float amount)
    {
        damage += amount;

        if (damage <= 0)
        {
            damage = 1;
        }

        NotifySaveChange();
    }

    //Añade multi
    public void AddDamageMultiplier(float amount)
    {
        damageMultiplier += amount;

        if (damageMultiplier <= 0)
        {
            damageMultiplier = 1;
        }

        NotifySaveChange();
    }

    //Getter de cadencia de disparo
    public float GetBulletsPerSecond()
    {
        return bulletsPerSecond;
    }

    //Añade balas por segundo
    public void AddBulletsPerSecond(float amount)
    {
        bulletsPerSecond += amount;
        NotifySaveChange();
    }

    //Quita balas por segnudo
    public void SubsBulletsPerSecond(float amount)
    {
        bulletsPerSecond -= amount;
        NotifySaveChange();
    }

    //Getter de la velocidad de la bala
    public float GetBulletSpeed()
    {
        return bulletSpeed;
    }

    //Añade velocidad a la bala
    public void AddBulletSpeed(float amount)
    {
        bulletSpeed += amount;
        NotifySaveChange();
    }

    //Quita velocidad a la bala
    public void SubsBulletSpeed(float amount)
    {
        bulletSpeed -= amount;
        NotifySaveChange();
    }

    //GetHurt de la interfaz de combate
    public void GetHurt(float quantity)
    {
        if (isInvincible || currentHealth <= 0)
        {
            return;
        }

        currentHealth -= quantity;
        currentHealth = Mathf.Max(0, currentHealth);

        NotifySaveChange();

        Debug.Log("Te has hecho daño. Vida: " + currentHealth);

        if (currentHealth > 0)
        {
            StartCoroutine(CooldownCoroutine());
        }
        else
        {
            PlayerDeath();
        }
    }

    private void PlayerDeath()
    {
        PlayerStatsManager.Instance.EndRun();

        SceneLoader.Instance.CargarEscena(0); //Por ahora esto funciona y 0 es el main menu
    }

    //Cura al player
    public void AddHealth(float health)
    {
        currentHealth = Mathf.Clamp(currentHealth + health, 0, totalHealth);
        NotifySaveChange();
    }

    //Invulnerabilidad al recibir daño
    private IEnumerator CooldownCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(invincibleTime);

        isInvincible = false;
    }

    //#####################################################
    // Sistema de guardado
    //#####################################################

    public void LoadSaveStats(
        float health,
        float damage,
        float damageMultiplier,
        float bulletsPerSecond,
        float bulletSpeed)
    {
        currentHealth = Mathf.Clamp(health, 0, totalHealth);

        this.damage = damage;
        this.damageMultiplier = damageMultiplier;
        this.bulletsPerSecond = bulletsPerSecond;
        this.bulletSpeed = bulletSpeed;

        isInvincible = false;
    }

    private void LoadManagerStats()
    {
        PlayerStatsData savedStats = PlayerStatsManager.Instance.GetStats();

        totalHealth = savedStats.totalHealth;
        currentHealth = savedStats.currentHealth;
        invincibleTime = savedStats.invincibleTime;
        baseSpeed = savedStats.baseSpeed;
        slowMultiplier = savedStats.slowMultiplier;
        damage = savedStats.damage;
        damageMultiplier = savedStats.damageMultiplier;
        bulletsPerSecond = savedStats.bulletsPerSecond;
        bulletSpeed = savedStats.bulletSpeed;

        isInvincible = false;
    }

    private void SaveManagerStats()
    {
        PlayerStatsData currentStats = new PlayerStatsData
        {
            totalHealth = totalHealth,
            currentHealth = currentHealth,
            invincibleTime = invincibleTime,

            baseSpeed = baseSpeed,
            slowMultiplier = slowMultiplier,

            damage = damage,
            damageMultiplier = damageMultiplier,
            bulletsPerSecond = bulletsPerSecond,
            bulletSpeed = bulletSpeed
        };

        PlayerStatsManager.Instance.SaveStats(currentStats);
    }


    private void NotifySaveChange()
    {
        SaveManagerStats();

        if (playerSaveable != null)
        {
            playerSaveable.NotifySaveChange();
        }
    }
}