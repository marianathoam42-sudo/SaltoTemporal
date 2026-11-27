using UnityEngine;

/// <summary>
/// Faz o objeto descer na velocidade do jogo (o "scrolling" vertical)
/// e se destrói quando sai por baixo da tela.
/// </summary>
public class DescerNaTela : MonoBehaviour
{
    public float limiteInferior = -8f;

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null) return;

        transform.Translate(Vector3.down * gm.velocidade * Time.deltaTime, Space.World);

        if (transform.position.y < limiteInferior)
        {
            Destroy(gameObject);
        }
    }
}
