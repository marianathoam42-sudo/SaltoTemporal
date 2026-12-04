using UnityEngine;

/// <summary>
/// Move a nave na horizontal, trata colisões e executa o teleporte para a frente
/// de um obstáculo ao pressionar a tecla R, mantendo a nave visível na câmara
/// e sincronizando o nascimento de novos muros.
/// Requer um Rigidbody2D e um Collider2D marcado como Trigger.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class NaveController : MonoBehaviour
{
    [Header("Movimento Lateral")]
    [Tooltip("Velocidade lateral da nave (unidades por segundo).")]
    public float velocidadeLateral = 6f;

    [Header("Teleporte (Tecla R)")]
    [Tooltip("Distância extra acima do obstáculo para a nave aparecer à frente dele.")]
    public float distanciaExtra = 1.0f;

    [Tooltip("Distância máxima à frente (acima no eixo Y) para procurar um obstáculo.")]
    public float alcanceDeteccao = 12f;

    [Tooltip("Tempo de recarga entre teleports (em segundos).")]
    public float cooldownTeleport = 0.5f;

    [Tooltip("Margem de segurança para a nave não ultrapassar o topo visível da câmara.")]
    public float margemTopoTela = 1.0f;

    [Header("Câmara")]
    [Tooltip("Se atribuída, a câmara acompanha suavemente a posição Y da nave.")]
    public Transform camaraTransform;

    [Tooltip("Velocidade de suavização da câmara a seguir a nave.")]
    public float suavidadeCamara = 8f;

    [Tooltip("Deslocamento vertical da câmara em relação à nave.")]
    public float offsetYCamara = 2.0f;

    [Header("Gerador de Mapa")]
    [Tooltip("Arraste o objeto com GeradorDeMuros para sincronizar o spawn após o teleport.")]
    public GeradorDeMuros geradorDeMuros;

    [Tooltip("Distância acima da nave onde os novos elementos do mapa devem nascer.")]
    public float margemSpawnAposTeleport = 8.0f;

    private Rigidbody2D corpo;
    private float proximoTeleportDisponivel = 0f;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();

        if (camaraTransform == null && Camera.main != null)
        {
            camaraTransform = Camera.main.transform;
        }

        if (geradorDeMuros == null)
        {
            geradorDeMuros = FindObjectOfType<GeradorDeMuros>();
        }
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm != null && gm.FimDeJogo) return;

        if (Input.GetKeyDown(KeyCode.R) && Time.time >= proximoTeleportDisponivel)
        {
            TentarTeleportarParaFrenteDoObstaculo();
        }
    }

    void FixedUpdate()
    {
        var gm = GameManager.Instancia;
        if (gm != null && gm.FimDeJogo) return;

        Vector2 posicao = corpo.position;
        posicao.x += Entrada.Horizontal() * velocidadeLateral * Time.fixedDeltaTime;
        corpo.MovePosition(posicao);
    }

    void LateUpdate()
    {
        if (camaraTransform == null) return;

        var gm = GameManager.Instancia;
        if (gm != null && gm.FimDeJogo) return;

        float yDesejado = transform.position.y + offsetYCamara;
        float novoYCamara = Mathf.Lerp(camaraTransform.position.y, yDesejado, suavidadeCamara * Time.deltaTime);

        camaraTransform.position = new Vector3(
            camaraTransform.position.x,
            novoYCamara,
            camaraTransform.position.z
        );
    }

    private void TentarTeleportarParaFrenteDoObstaculo()
    {
        Obstaculo[] obstaculos = FindObjectsOfType<Obstaculo>();
        Obstaculo alvo = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Obstaculo obs in obstaculos)
        {
            if (obs == null) continue;

            // Obstáculos que descem em direção à nave têm Y maior do que o da nave
            float deltaY = obs.transform.position.y - corpo.position.y;

            if (deltaY > 0f && deltaY <= alcanceDeteccao && deltaY < menorDistancia)
            {
                menorDistancia = deltaY;
                alvo = obs;
            }
        }

        if (alvo != null)
        {
            Collider2D col = alvo.GetComponent<Collider2D>();
            float metadeAltura = col != null ? col.bounds.extents.y : 0.5f;

            float novoY = alvo.transform.position.y + metadeAltura + distanciaExtra;

            // Limita ao topo visível da câmara ortográfica para evitar que a nave desapareça
            Camera cam = camaraTransform != null ? camaraTransform.GetComponent<Camera>() : Camera.main;
            if (cam != null && cam.orthographic)
            {
                float topoCamera = cam.transform.position.y + cam.orthographicSize - margemTopoTela;
                novoY = Mathf.Min(novoY, topoCamera);
            }

            // Garante um avanço mínimo para cima caso o obstáculo esteja muito perto do topo
            novoY = Mathf.Max(novoY, corpo.position.y + 0.5f);

            Vector2 novaPosicao = new Vector2(corpo.position.x, novoY);
            corpo.position = novaPosicao;
            transform.position = new Vector3(novaPosicao.x, novaPosicao.y, transform.position.z);

            if (geradorDeMuros == null)
            {
                geradorDeMuros = FindObjectOfType<GeradorDeMuros>();
            }

            if (geradorDeMuros != null)
            {
                geradorDeMuros.SincronizarAlturaComTeleport(novoY, margemSpawnAposTeleport);
            }

            proximoTeleportDisponivel = Time.time + cooldownTeleport;
        }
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