using UnityEngine;

/// <summary>
/// Move a nave só para a esquerda e direita, atira, teleporta e trata as colisões.
/// Precisa de um Rigidbody2D (Kinematic) e de um Collider2D marcado como Trigger.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class NaveController : MonoBehaviour
{
    [Header("Movimento")]
    [Tooltip("Velocidade lateral da nave (unidades por segundo).")]
    public float velocidadeLateral = 6f;

    [Header("Tiro (W ou seta para cima) - Mari")]
    [Tooltip("Prefab da bala (Assets/Prefabs/tiro).")]
    public GameObject tiroPrefab;

    [Tooltip("Tempo mínimo entre dois tiros (segundos).")]
    public float recargaTiro = 0.25f;

    [Tooltip("Distância acima do centro da nave onde a bala nasce.")]
    public float alturaSaidaTiro = 0.5f;

    [Header("Teleporte (Espaço) - Pedro")]
    [Tooltip("Tempo de recarga entre teleportes (segundos).")]
    public float recargaTeleporte = 3f;

    [Tooltip("Só teleporta se houver um muro até esta distância acima da nave.")]
    public float alcanceTeleporte = 8f;

    [Tooltip("Depois do teleporte, o topo do muro pulado fica esta distância abaixo da nave.")]
    public float folgaAposTeleporte = 0.9f;

    [Tooltip("Duração total da animação do teleporte: sumir + reaparecer (segundos).")]
    public float duracaoTeleporte = 0.35f;

    /// <summary>Verdadeiro enquanto o salto está acontecendo (a nave não morre).</summary>
    public bool Teleportando { get; private set; }

    Rigidbody2D corpo;
    GeradorDeMuros gerador;
    float proximoTiro;
    float proximoTeleporte;

    /// <summary>Segundos até o teleporte ficar pronto (0 = pronto). Útil para mostrar na tela.</summary>
    public float TempoParaTeleporte => Mathf.Max(0f, proximoTeleporte - Time.time);

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        gerador = FindFirstObjectByType<GeradorDeMuros>();
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm != null && !gm.EmJogo) return; // no menu ou depois de perder, não faz nada

        if (Entrada.Atirar() && Time.time >= proximoTiro)
            Atirar();

        if (Entrada.Teleporte() && Time.time >= proximoTeleporte)
            Teleportar();
    }

    void FixedUpdate()
    {
        var gm = GameManager.Instancia;
        if (gm != null && gm.FimDeJogo) return;

        Vector2 posicao = corpo.position;
        posicao.x += Entrada.Horizontal() * velocidadeLateral * Time.fixedDeltaTime;
        corpo.MovePosition(posicao);
    }

    void Atirar()
    {
        if (tiroPrefab == null)
        {
            Debug.LogWarning("NaveController: arraste o prefab 'tiro' no campo Tiro Prefab da Nave.");
            proximoTiro = Time.time + 1f; // não encher o Console de avisos
            return;
        }

        Instantiate(tiroPrefab, transform.position + Vector3.up * alturaSaidaTiro, Quaternion.identity);
        proximoTiro = Time.time + recargaTiro;
    }

    /// <summary>
    /// Pula o próximo muro. A nave fica parada na tela: quem anda é o cenário, que pula de uma vez
    /// até o muro mais próximo ficar logo abaixo da nave. Durante o salto a nave não morre.
    /// Assim a câmera e as paredes laterais não mudam.
    /// </summary>
    void Teleportar()
    {
        float deslocamento = DistanciaDoSalto();
        if (deslocamento <= 0f) return; // nada perto para pular

        proximoTeleporte = Time.time + recargaTeleporte;
        StartCoroutine(AnimarTeleporte(deslocamento));
    }

    /// <summary>
    /// 1) A nave some encolhendo num brilho azul. 2) O cenário pula de uma vez e fica um
    /// "fantasma" da nave onde ela estava (que desce junto com o muro). 3) A nave reaparece crescendo.
    /// </summary>
    System.Collections.IEnumerator AnimarTeleporte(float deslocamento)
    {
        Teleportando = true;
        var sprite = GetComponent<SpriteRenderer>();
        Color corOriginal = sprite != null ? sprite.color : Color.white;
        Color azul = new Color(0.4f, 0.95f, 1f, 1f);
        Vector3 escalaOriginal = transform.localScale;
        float metade = duracaoTeleporte * 0.4f;

        // 1) Some
        for (float tempo = 0f; tempo < metade; tempo += Time.deltaTime)
        {
            float t = tempo / metade;
            transform.localScale = new Vector3(escalaOriginal.x * (1f - t), escalaOriginal.y * (1f + t), escalaOriginal.z);
            if (sprite != null) sprite.color = Color.Lerp(corOriginal, azul, t);
            yield return null;
        }

        // 2) Pula: fantasma no ponto de partida e cenário de uma vez
        if (sprite != null) CriarFantasma(sprite, escalaOriginal);
        if (sprite != null) sprite.enabled = false;
        MoverCenario(deslocamento);
        yield return new WaitForSeconds(0.06f);

        // 3) Reaparece
        if (sprite != null) sprite.enabled = true;
        float volta = duracaoTeleporte - metade;
        for (float tempo = 0f; tempo < volta; tempo += Time.deltaTime)
        {
            float t = tempo / volta;
            float pulso = 1f + 0.4f * Mathf.Sin(t * Mathf.PI); // cresce um pouco além e volta
            transform.localScale = escalaOriginal * Mathf.Lerp(0.2f, 1f, t) * pulso;
            if (sprite != null) sprite.color = Color.Lerp(Color.white, corOriginal, t);
            yield return null;
        }

        transform.localScale = escalaOriginal;
        if (sprite != null) sprite.color = corOriginal;
        Teleportando = false;
    }

    /// <summary>Imagem azul da nave que fica para trás, desce com o cenário e some aos poucos.</summary>
    void CriarFantasma(SpriteRenderer origem, Vector3 escala)
    {
        var fantasma = new GameObject("Fantasma do Teleporte");
        fantasma.transform.position = transform.position;
        fantasma.transform.localScale = escala;
        var sr = fantasma.AddComponent<SpriteRenderer>();
        sr.sprite = origem.sprite;
        sr.sortingLayerID = origem.sortingLayerID;
        sr.sortingOrder = origem.sortingOrder - 1;
        sr.color = new Color(0.4f, 0.95f, 1f, 0.7f);
        fantasma.AddComponent<DescerNaTela>(); // desce junto com o muro
        StartCoroutine(ApagarFantasma(sr));
    }

    System.Collections.IEnumerator ApagarFantasma(SpriteRenderer sr)
    {
        const float duracao = 0.6f;
        for (float tempo = 0f; tempo < duracao && sr != null; tempo += Time.deltaTime)
        {
            var c = sr.color;
            c.a = 0.7f * (1f - tempo / duracao);
            sr.color = c;
            yield return null;
        }
        if (sr != null) Destroy(sr.gameObject);
    }

    void MoverCenario(float distancia)
    {
        if (distancia <= 0f) return;
        foreach (var muro in FindObjectsByType<DescerNaTela>(FindObjectsSortMode.None))
            muro.transform.position += Vector3.down * distancia;

        // Avisa o gerador que o cenário andou, para ele criar os próximos muros no lugar certo.
        if (gerador != null) gerador.Avancar(distancia);
    }

    /// <summary>Quanto o cenário precisa descer para o muro mais próximo acima ficar logo abaixo da nave (0 = nenhum).</summary>
    float DistanciaDoSalto()
    {
        var muros = FindObjectsByType<DescerNaTela>(FindObjectsSortMode.None);
        float yNave = transform.position.y;

        // Procura o muro mais próximo acima da nave (o fantasma do teleporte não tem filhos e é ignorado).
        DescerNaTela alvo = null;
        float menorDistancia = float.MaxValue;
        foreach (var muro in muros)
        {
            if (muro.transform.childCount == 0) continue;
            float distancia = muro.transform.position.y - yNave;
            if (distancia > 0f && distancia < menorDistancia)
            {
                menorDistancia = distancia;
                alvo = muro;
            }
        }

        if (alvo == null || menorDistancia > alcanceTeleporte) return 0f;

        // Topo do muro: o meteoro mais alto dele (muros espalhados são mais altos).
        float topo = alvo.transform.position.y;
        foreach (Transform filho in alvo.transform)
            topo = Mathf.Max(topo, filho.position.y);
        const float raioMeteoro = 0.45f;

        return (topo + raioMeteoro - yNave) + folgaAposTeleporte;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.GetComponent<Obstaculo>() != null)
        {
            if (Teleportando) return; // durante o salto a nave atravessa os meteoros
            GameManager.Instancia.PerderJogo();
        }
        else if (outro.GetComponent<Cristal>() != null)
        {
            GameManager.Instancia.AdicionarPonto();
            Destroy(outro.gameObject);
        }
    }
}
