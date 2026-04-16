using Unity.VisualScripting;
using UnityEngine;

public class MaquinaExpendedora : MonoBehaviour
{
    public float DineroIntroducido()
    {
        Debug.Log("Saldo actual:  1.75 €");
        return 1.75f;
    }

    public string ProductoElegido()
    {
        return "A";
    }

    private void Start()
    {
        float saldo = DineroIntroducido();

        string producto = ProductoElegido();

        float precio = ObtenerPrecio(producto);

        if (precio > 0)
        {
            if (saldo >= precio)
            {
                float cambio = saldo - precio;
                saldo = 0f;
                Debug.Log("Dispensando " + producto + ". Cambio: " + cambio + "€");
            }
            else
            {
                Debug.Log("Saldo insuficiente. Faltan " + (precio - saldo) + "€");
            }
        }
        else
        {
            Debug.Log("Producto no válido.");
        }
    }

    private float ObtenerPrecio(string producto)
    {
        float res = -1;

        if (producto == "A")
        {
            res = 1.50f;
        }
        else if (producto == "B")
        {
            res = 2.00f;
        }
        else if (producto == "C")
        {
            res = 1.00f;
        }

        return res;
    }
}
