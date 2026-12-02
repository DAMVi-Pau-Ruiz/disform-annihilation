
using UnityEngine;
using UnityEngine.AI;

public class Radial_Shoot_Enemy_Movement : MonoBehaviour, IEnemyAI
{
    [Header("Referencias")]
    [Tooltip("Objeto GameObject/Anillo que hace de Spawner")]
    public Transform balaSpawner;

    [Header("Configuración de Disparo")]
    [Tooltip("Prefab de la bala")]
    public GameObject prefabBala;

    [Tooltip("Radio físico del Spawner")]
    public float radioDelSpawner = 1.5f;

    [Tooltip("Cantidad de balas por disparo")]
    [SerializeField] private int cantidadBalas = 8;

    [Tooltip("Tiempo entre disparos")]
    [SerializeField] private float balasPorSegundo = 1f;

    [Tooltip("Velocidad de las balas")]
    public float velocidadBala = 15f;

    [Tooltip("Daño de cada bala")]
    public int danoBala = 1;

    private Transform playerTransform;
    private NavMeshAgent agent;
    private float cronometroDisparo;

    private void Awake()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("No se detecta el objeto con el tag 'Player'");
        }
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        cronometroDisparo = ObtenerIntervaloDisparo();
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            RotarEnemigo();

            if (agent != null && agent.isStopped)
            {
                ControlarDisparo();
            }
            else
            {
                cronometroDisparo = ObtenerIntervaloDisparo();
            }
        }

        if (playerTransform != null &&
            agent != null &&
            agent.isOnNavMesh &&
            !agent.isStopped)
        {
            agent.SetDestination(playerTransform.position);
        }
    }

    private void RotarEnemigo()
    {
        Vector3 direccion =
            playerTransform.position - transform.position;

        direccion.y = 0f;

        if (direccion != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
        }
    }

    private void ControlarDisparo()
    {
        if (balasPorSegundo <= 0f || cantidadBalas <= 0)
            return;

        cronometroDisparo -= Time.deltaTime;

        if (cronometroDisparo <= 0f)
        {
            DispararRadial();
            cronometroDisparo = ObtenerIntervaloDisparo();
        }
    }

    private void DispararRadial()
    {
        if (balaSpawner == null || prefabBala == null)
        {
            Debug.LogError("Falta asignar el Spawner o el prefab de bala.");
            return;
        }

        float anguloEntreBalas = 360f / cantidadBalas;

        for (int i = 0; i < cantidadBalas; i++)
        {
            float angulo = anguloEntreBalas * i;

            Quaternion rotacion =
                balaSpawner.rotation *
                Quaternion.Euler(0f, angulo, 0f);

            GameObject balaNueva = Instantiate(
                prefabBala,
                balaSpawner.position,
                rotacion
            );

            BalaComportamiento scriptBala =
                balaNueva.GetComponent<BalaComportamiento>();

            if (scriptBala != null)
            {
                scriptBala.InicializarBala(
                    velocidadBala,
                    danoBala,
                    "Player",
                    gameObject
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (balaSpawner != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(
                balaSpawner.position,
                radioDelSpawner
            );
        }
    }

    public void ProcesarTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && agent != null)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;

            Debug.Log("Jugador detectado: preparando disparo radial.");
        }
    }

    public void ProcesarTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && agent != null)
        {
            agent.isStopped = false;

            Debug.Log("Jugador fuera de rango: reanudando persecución.");
        }
    }

    private float ObtenerIntervaloDisparo()
    {
        if (balasPorSegundo <= 0f)
            return 0f;

        return 1f / balasPorSegundo;
    }
}
