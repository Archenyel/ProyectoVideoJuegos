using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Locura : MonoBehaviour
{
    public int locura = 0;
    public GameObject jugador;

    public TextMeshProUGUI miTexto;  
    public GameObject objetoAvisos; 

    private string mensaje = "prueba";

    GameObject obj;
    void Start()
    {
        obj = GameObject.FindGameObjectWithTag("Locura");
        obj.SetActive(false);
        jugador = GameObject.FindGameObjectWithTag("Player");

        //apagar la ui de avisos al iniciar
        objetoAvisos.SetActive(false);
    }

    void Update()
    {
        if (locura >= 100)
        {
            obj.SetActive(true);
        }else
        {
            obj.SetActive(false);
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

        if(Input.GetKeyDown(KeyCode.F))
            {
                miTexto.text = mensaje;
            }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lectura"))
        {
            locura += 20;
            miTexto.text = "Presiona F para interactuar";
            objetoAvisos.SetActive(true);

            switch(other.name)
            {
                case "Libro":
                    mensaje = "Cráneo humano, parece bastante antiguo, tiene grabadas unas palabras: \" La locura es el unico escape a esta realidad\".";
                    break;
                case "Relicario":
                    mensaje = "Relicario oxidado, al abrirlo encuentras una nota que dice: \" La esperanza es la ultima que muere, pero la locura es la primera en llegar\".";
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
