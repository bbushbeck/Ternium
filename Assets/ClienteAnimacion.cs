using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ClienteAnimacion : MonoBehaviour
{
    public Image clienteImagen;

    public Sprite talk;
    public Sprite doubt;
    public Sprite smile;

    int ultimaExpresion = -1;

    void Start()
    {
        StartCoroutine(CambiarExpresion());
    }

    IEnumerator CambiarExpresion()
    {
        while (true)
        {
            int random;

            do
            {
                random = Random.Range(0, 3);
            }
            while (random == ultimaExpresion);

            ultimaExpresion = random;

            if (random == 0)
            {
                clienteImagen.sprite = talk;
                yield return new WaitForSeconds(4f);
            }

            else if (random == 1)
            {
                clienteImagen.sprite = doubt;
                yield return new WaitForSeconds(2f);
            }

            else if (random == 2)
            {
                clienteImagen.sprite = smile;
                yield return new WaitForSeconds(3f);
            }
        }
    }
}
