using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementadorUI : MonoBehaviour
{
    // Start is called before the first frame update

    public TextMeshProUGUI numerodecrementado;
    public TMP_InputField ingresenumero;
    void Start()
    {
        
    }

   public void decrementar()
{

    int numero = int.Parse(ingresenumero.text);
    int resultado = numero - 1;
    numerodecrementado.text = "Resultado: " + resultado.ToString();


}
void update(){

}


}