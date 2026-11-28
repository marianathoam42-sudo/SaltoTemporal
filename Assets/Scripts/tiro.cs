using UnityEngine;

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
        // Verifica se acertou um meteoro (pelo script Obstaculo ou pela Tag)
        if (outro.GetComponent<Obstaculo>() != null || outro.CompareTag("Meteoro"))
        {
            Destroy(outro.gameObject); // Destrói o meteoro
            Destroy(gameObject);       // Destrói o tiro
        }
    }
}