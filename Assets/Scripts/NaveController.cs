using UnityEngine;

/// <summary>
/// Move a nave só para a esquerda e direita e trata as colisões.
/// Precisa de um Rigidbody2D (Kinematic) e de um Collider2D marcado como Trigger.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class NaveController : MonoBehaviour
{
    [Tooltip("Velocidade lateral da nave (unidades por segundo).")]
    public float velocidadeLateral = 6f;

    // TODO (grupo): habilidade de teleporte (dash) na barra de espaço, com tempo de recarga.

    Rigidbody2D corpo;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        var gm = GameManager.Instancia;
        if (gm != null && gm.FimDeJogo) return;

        Vector2 posicao = corpo.position;
        posicao.x += Entrada.Horizontal() * velocidadeLateral * Time.fixedDeltaTime;
        corpo.MovePosition(posicao);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<Obstaculo>() != null)
        {
            GameManager.Instancia.PerderJogo();
        }
        else if (outro.GetComponent<Cristal>() != null)
        {
            GameManager.Instancia.AdicionarPonto();
            Destroy(outro.gameObject);
        }
    }
}
