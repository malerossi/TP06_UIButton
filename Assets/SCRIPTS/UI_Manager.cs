using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_Manager : MonoBehaviour
{
    public TMP_InputField input_IngresoMensaje;
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txtMensaje;
    public TextMeshProUGUI txtCuadradoNumIngresado;
    public int numeroIngresado;


    // Start is called before the first frame update
    void Start()
    {
        txtMensaje.gameObject.SetActive(false);
    }


    public void ShowMessage(){
        txtMensaje.text = input_IngresoMensaje.text;
        txtMensaje.gameObject.SetActive(true);
        numeroIngresado = int.Parse(input_IngresoNumero.text);
        txtCuadradoNumIngresado.text = (numeroIngresado * numeroIngresado).ToString();
    }
}
