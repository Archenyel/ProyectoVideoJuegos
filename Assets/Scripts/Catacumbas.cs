using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Catacumbas : MonoBehaviour
{
    public int locura = 0;
    public TextMeshProUGUI miTexto;
    public GameObject objetoAvisos;

    public Button uiButton;

    //efecto de sonido
    public AudioSource efectoSonido;

    private bool checkEstatua = false;

    private string mensaje = "";
    GameObject[] objs;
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

    private void ActivarFuncion()
    {
        Debug.Log("Locura al 80%");
        efectoSonido.Play();
        foreach (GameObject obj in objs)
        {
            obj.SetActive(true);
        }
    }

    void OnButtonPressed()
    {
        //Debug.Log("Boton presionado");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Final");
    }

    void Start()
    {
        if (uiButton != null) uiButton.onClick.AddListener(OnButtonPressed);
        uiButton.gameObject.SetActive(false);
        // En juego FPS ocultamos y bloqueamos el cursor por defecto
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        objs = GameObject.FindGameObjectsWithTag("Locura");
        foreach (GameObject obj in objs)
        {
            obj.SetActive(false);
        }
        objetoAvisos.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            miTexto.text = mensaje;
        }
        if (checkEstatua && Input.GetKeyDown(KeyCode.F))
        {
            uiButton.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lectura") || other.CompareTag("Locura"))
        {
            locura += 20;
            Valor = locura;
            miTexto.text = "Presiona F para interactuar";
            objetoAvisos.SetActive(true);


            switch (other.name)
            {
                case "Silla":
                    mensaje = "Solo es una silla, pero por alguna razon me inquieta.";
                    break;
                case "Objeto":
                    mensaje = "Este objeto parece antiguo y cubierto de polvo. Su forma es comun pero no puedo dejar de sentir que algo no esta bien... sus angulos son extraños.";
                    break;
                case "Nota":
                    mensaje = "Nota garabateada a mano: 'Nunca debi aceptar, nadie debio aceptar esto, ahora es demasiado tarde... solo puedo sentir pena por nuestros descendientes.'";
                    break;
                case "Reloj":
                    mensaje = "Antiguo reloj de bolsillo, detenido a las 3:15. Las manecillas aun se mueve, pero nunca deja de marcar esa hora.";
                    break;
                case "Estatua":
                    mensaje = "Estatua de piedra, no estaba aqui hace unos momentos. Siento que me esta llamando...";
                    // Mostrar cursor y desbloquear para permitir interacción con UI
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                    checkEstatua = true;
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
            // Ocultar y bloquear nuevamente el cursor al salir
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            uiButton.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (uiButton != null) uiButton.onClick.RemoveListener(OnButtonPressed);
    }
}
