
using UnityEngine;

public class Door : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneLoader.Instance.CargarSiguienteEscena();
            PlayerStatsManager.Instance.EndRun();
        }
    }
}
