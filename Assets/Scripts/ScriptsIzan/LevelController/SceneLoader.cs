
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    public int escenaActual;

    protected override void Awake()
    {
        base.Awake();

        if (Instance != this)
            return;

        DontDestroyOnLoad(gameObject);

        escenaActual = SceneManager.GetActiveScene().buildIndex;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        escenaActual = scene.buildIndex;
    }

    public void CargarSiguienteEscena()
    {
        int siguienteEscena = escenaActual + 1;

        if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        if (escenaActual == 2)
        {
            SceneManager.LoadScene(0);
        }
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    public void CargarEscena(int indice)
    {
        if (indice >= 0 && indice < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(indice);
        }
    }
}
