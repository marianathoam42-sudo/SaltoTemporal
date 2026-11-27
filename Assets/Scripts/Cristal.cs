using UnityEngine;

/// <summary>
/// Cristal quântico: vale 1 ponto quando a nave passa por cima.
/// Gira devagar só para chamar atenção.
/// </summary>
public class Cristal : MonoBehaviour
{
    public float velocidadeGiro = 90f;

    void Update()
    {
        transform.Rotate(0f, 0f, velocidadeGiro * Time.deltaTime);
    }
}
