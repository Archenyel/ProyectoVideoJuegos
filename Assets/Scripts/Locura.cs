using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Locura : MonoBehaviour
{
    public int locura = 0;
    public GameObject jugador;

    public TextMeshProUGUI miTexto;
    public GameObject objetoAvisos;
    public Image imagenAvisos;

    private string mensaje = "prueba";
    private int _valor;
    public int Valor
    {
        get => _valor;
        set
        {
            _valor = value;

            if (_valor == 80)
            {
                ActivarFuncion();
            }
        }
    }

    GameObject[] objs;
    void Start()
    {

        objs = GameObject.FindGameObjectsWithTag("Locura");
        imagenAvisos.enabled = false;
        foreach (GameObject obj in objs)
        {
            obj.SetActive(false);
        }
        jugador = GameObject.FindGameObjectWithTag("Player");

        //apagar la ui de avisos al iniciar
        objetoAvisos.SetActive(false);
    }

    void Update()
    {
        if (locura >= 80)
        {
            foreach (GameObject obj in objs)
            {
                obj.SetActive(true);
            }

        }
        else
        {
            foreach (GameObject obj in objs)
            {
                obj.SetActive(false);
            }
        }


        if (Input.GetKeyDown(KeyCode.H))
        {
            if (objetoAvisos.activeSelf)
            {
                objetoAvisos.SetActive(false);
            }
            else
            {
                objetoAvisos.SetActive(true);
            }
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            miTexto.text = mensaje;
        }
    }

    void ActivarFuncion()
    {
        Debug.Log("Locura al maximo");
        //delay de 5 segundos antes de activar las siguientes lineas
        Invoke("MostrarMensajeLocura", 4f);
        Invoke("ResetearMensaje", 10f);

    }
    void MostrarMensajeLocura()
    {
        miTexto.text = "Algo ha cambiado...";
        imagenAvisos.enabled = true;
        objetoAvisos.SetActive(true);
    }
    void ResetearMensaje()
    {
        miTexto.text = "";
        imagenAvisos.enabled = false;
        objetoAvisos.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lectura"))
        {
            locura += 20;
            Valor = locura;
            miTexto.text = "Presiona F para interactuar";
            objetoAvisos.SetActive(true);

            switch (other.name)
            {
                case "Libro":
                    mensaje = "Libro desgastado, parece bastante antiguo, algunas palabras aun son legibles: \"La puerta no es para cualquiera, solo aquellos que sepan lo suficiente podran entrar\".";
                    break;
                case "Relicario":
                    mensaje = "Relicario oxidado, al abrirlo encuentras una nota que dice: \"Estan debajo, puedo escucharlos, pero por mas que busque no encuentro ninguna entrada, he visto gente desaparecer detras de la estanteria\".";
                    break;
                case "Ventana":
                    mensaje = "Escuchas unos golpeteos en la ventana, al acercarte escuchas: \"No deberias estar aqui, vete, vete! antes de que tu sucumbas tambien\".";
                    break;
                case "Daga":
                    mensaje = "Daga antigua, al inspeccionarla puedes ver pequenos grabados en la hoja, y lo que parecen ser restos de sangre seca";
                    break;
                case "Puerta":
                    //cargar siguiente escena
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Catacumbas");
                    break;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Lectura"))
        {
            miTexto.text = "";
            objetoAvisos.SetActive(false);
        }
    }

}
