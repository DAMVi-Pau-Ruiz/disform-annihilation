using UnityEngine;

public class BossRoom : MonoBehaviour
{
    [SerializeField] private bool isFinalLevelBoss;
    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private Transform portalSpawnPosition;

    [SerializeField] private RoomCombatController roomCombat;

    private void OnEnable()
    {
        if (roomCombat != null)
        {
            roomCombat.OnRoomCompleted += HandleBossRoomCompleted;
        }
    }

    private void OnDisable()
    {
        if (roomCombat != null)
        {
            roomCombat.OnRoomCompleted -= HandleBossRoomCompleted;
        }
    }

    private void HandleBossRoomCompleted()
    {
        if (isFinalLevelBoss && portalPrefab != null && portalSpawnPosition != null)
        {
            Debug.Log("El portal se ha generado, se puede ir al siguiente nivel");
            GameObject newPortal = Instantiate(portalPrefab, portalSpawnPosition);
        }
    }
}
