using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuInicio : MonoBehaviour
{
    [Header("Escena")]
    public string sceneToLoad = "Catacumbas"; // Nombre de la escena a cargar al empezar

    [Header("Referencias UI")]
    public Button startButton;
    public Button quitButton;

    // Si usas TextMeshPro para los labels del botón, puedes asignarlos (opcional)
    public TMP_Text startButtonText;
    public TMP_Text quitButtonText;

    void Start()
    {
        // En el menú queremos que el cursor sea visible y esté liberado
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
    }

    // Método público para conectar desde el inspector si prefieres no usar referencias
    public void OnStartClicked()
    {
        // Cargar la escena indicada
        if (!string.IsNullOrEmpty(sceneToLoad))
            SceneManager.LoadScene(sceneToLoad);
        else
            Debug.LogWarning("MenuInicio: 'sceneToLoad' está vacío.");
    }

    public void OnQuitClicked()
    {
        Debug.Log("Salir solicitado desde menú");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(OnStartClicked);
        if (quitButton != null)
            quitButton.onClick.RemoveListener(OnQuitClicked);
    }

    // Helpers opcionales para cambiar texto de botones en tiempo de ejecución
    public void SetStartButtonText(string text)
    {
        if (startButtonText != null) startButtonText.text = text;
    }

    public void SetQuitButtonText(string text)
    {
        if (quitButtonText != null) quitButtonText.text = text;
    }
}
