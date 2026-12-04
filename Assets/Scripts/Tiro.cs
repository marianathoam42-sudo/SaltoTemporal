using UnityEngine;

/// <summary>
/// Bala da nave (feita pela Mari). Sobe reto e destrói o meteoro que acertar.
/// A nave cria a bala em NaveController.Atirar().
/// </summary>
public class Tiro : MonoBehaviour
{
    public float velocidade = 12f;
    public float limiteSuperior = 7f;

    void Update()
    {
        // Move o tiro para cima
        transform.Translate(Vector3.up * velocidade * Time.deltaTime);

        // Destrói o tiro se sair da tela para não gastar memória
        if (transform.position.y > limiteSuperior)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        // Só meteoros dos muros (que descem). As paredes laterais também são Obstaculo,
        // mas não podem ser destruídas.
        bool ehMeteoro = outro.GetComponent<Obstaculo>() != null
                      && outro.GetComponentInParent<DescerNaTela>() != null;

        if (ehMeteoro)
        {
            Destroy(outro.gameObject); // Destrói o meteoro
            Destroy(gameObject);       // Destrói o tiro
        }
    }
}
