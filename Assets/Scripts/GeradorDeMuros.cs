using UnityEngine;

/// <summary>
/// Cria, sem parar, muros de meteoros. Há três tipos:
/// - Linha: fileira reta com uma fresta e um cristal na fresta.
/// - Espalhado: duas fileiras bagunçadas, com um corredor que entorta um pouco.
/// - Fechado (avermelhado): sem fresta, só passa atirando ou teleportando.
/// </summary>
public class GeradorDeMuros : MonoBehaviour
{
    public GameObject meteoroPrefab;
    public GameObject cristalPrefab;

    [Tooltip("Altura onde as fileiras nascem (acima da tela).")]
    public float alturaInicial = 7f;

    [Tooltip("Distância vertical entre um muro e o próximo.")]
    public float distanciaEntreMuros = 4.5f;

    [Tooltip("Largura da abertura por onde a nave passa.")]
    public float larguraFresta = 2.2f;

    [Tooltip("Espaço entre os centros de dois meteoros da mesma fileira.")]
    public float espacoEntreMeteoros = 0.9f;

    [Header("Muros espalhados")]
    [Tooltip("Chance (0 a 1) de um muro com fresta vir espalhado em vez de em linha reta.")]
    [Range(0f, 1f)] public float chanceMuroEspalhado = 0.5f;

    [Tooltip("Chance (0 a 1) de cada espaço do muro espalhado ter um meteoro.")]
    [Range(0f, 1f)] public float densidadeEspalhado = 0.6f;

    [Tooltip("Distância vertical entre as duas fileiras do muro espalhado.")]
    public float alturaEspalhado = 1.2f;

    [Header("Muros fechados (sem fresta)")]
    [Tooltip("Chance (0 a 1) de um muro vir fechado: só passa atirando ou teleportando.")]
    [Range(0f, 1f)] public float chanceMuroFechado = 0.25f;

    [Tooltip("Quantos muros normais vêm no começo antes de aparecer o primeiro fechado.")]
    public int murosNormaisNoComeco = 4;

    [Tooltip("Cor dos meteoros do muro fechado, para o jogador perceber de longe.")]
    public Color corMuroFechado = new Color(1f, 0.55f, 0.55f);

    // TODO (grupo): diminuir larguraFresta e aumentar a velocidade com o tempo (dificuldade).

    float distanciaPercorrida;
    int murosCriados;
    bool ultimoFoiFechado;

    void Start()
    {
        // Já começa com uma fileira para o jogador não esperar.
        distanciaPercorrida = distanciaEntreMuros;
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null || gm.FimDeJogo) return;

        Avancar(gm.velocidade * Time.deltaTime);
    }

    /// <summary>
    /// Conta quanto o cenário desceu e cria os muros que faltarem, já na altura certa.
    /// O teleporte da nave chama isto com um valor grande para pular muros.
    /// </summary>
    public void Avancar(float distancia)
    {
        var gm = GameManager.Instancia;
        if (gm == null) return;

        distanciaPercorrida += distancia;
        while (distanciaPercorrida >= distanciaEntreMuros)
        {
            distanciaPercorrida -= distanciaEntreMuros;
            // O que passou do ponto é o quanto este muro "já desceu".
            CriarMuro(gm.limiteLateral, alturaInicial - distanciaPercorrida);
        }
    }

    void CriarMuro(float limite, float altura)
    {
        var muro = new GameObject("Muro");
        muro.transform.position = new Vector3(0f, altura, 0f);
        muro.AddComponent<DescerNaTela>();

        // Muro fechado: nunca no começo e nunca dois seguidos.
        bool fechado = murosCriados >= murosNormaisNoComeco
                    && !ultimoFoiFechado
                    && Random.value < chanceMuroFechado;
        bool espalhado = !fechado && murosCriados > 0 && Random.value < chanceMuroEspalhado;
        murosCriados++;
        ultimoFoiFechado = fechado;

        if (fechado) CriarMuroFechado(muro.transform, limite);
        else if (espalhado) CriarMuroEspalhado(muro.transform, limite);
        else CriarMuroEmLinha(muro.transform, limite);
    }

    void CriarMuroEmLinha(Transform muro, float limite)
    {
        muro.name = "Muro em Linha";
        float meiaFresta = larguraFresta / 2f;
        float centroFresta = SortearCentroFresta(limite);

        for (float x = -limite + espacoEntreMeteoros / 2f; x < limite; x += espacoEntreMeteoros)
        {
            if (Mathf.Abs(x - centroFresta) < meiaFresta + espacoEntreMeteoros / 2f) continue;
            CriarMeteoro(muro, x, Random.Range(-0.15f, 0.15f));
        }

        CriarCristal(muro, centroFresta, 0f);
    }

    void CriarMuroFechado(Transform muro, float limite)
    {
        muro.name = "Muro Fechado";
        for (float x = -limite + espacoEntreMeteoros / 2f; x < limite; x += espacoEntreMeteoros)
        {
            var sr = CriarMeteoro(muro, x, Random.Range(-0.15f, 0.15f)).GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = corMuroFechado;
        }
        // sem cristal no muro fechado
    }

    /// <summary>
    /// Duas fileiras bagunçadas (meteoros com falhas e fora do lugar). Sempre sobra um corredor
    /// livre, que muda um pouco de lugar de uma fileira para a outra.
    /// </summary>
    void CriarMuroEspalhado(Transform muro, float limite)
    {
        muro.name = "Muro Espalhado";
        float meiaFresta = larguraFresta / 2f;
        float passo = espacoEntreMeteoros * 1.2f;

        float centroBaixo = SortearCentroFresta(limite);
        float minimo = -limite + meiaFresta + 0.3f, maximo = limite - meiaFresta - 0.3f;
        float centroCima = Mathf.Clamp(centroBaixo + Random.Range(-0.7f, 0.7f), minimo, maximo);

        for (int fileira = 0; fileira < 2; fileira++)
        {
            float y = fileira == 0 ? -alturaEspalhado / 2f : alturaEspalhado / 2f;
            float centro = fileira == 0 ? centroBaixo : centroCima;
            float inicio = -limite + passo / 2f + (fileira == 1 ? passo / 2f : 0f); // fileiras desencontradas

            for (float x = inicio; x < limite; x += passo)
            {
                if (Random.value > densidadeEspalhado) continue;
                float xFinal = Mathf.Clamp(x + Random.Range(-0.25f, 0.25f), -limite + 0.35f, limite - 0.35f);
                if (Mathf.Abs(xFinal - centro) < meiaFresta + 0.45f) continue; // mantém o corredor livre
                CriarMeteoro(muro, xFinal, y + Random.Range(-0.2f, 0.2f));
            }
        }

        CriarCristal(muro, (centroBaixo + centroCima) / 2f, 0f);
    }

    float SortearCentroFresta(float limite)
    {
        float meiaFresta = larguraFresta / 2f;
        return Random.Range(-limite + meiaFresta + 0.3f, limite - meiaFresta - 0.3f);
    }

    GameObject CriarMeteoro(Transform muro, float x, float y)
    {
        var meteoro = Instantiate(meteoroPrefab, muro);
        meteoro.transform.localPosition = new Vector3(x, y, 0f);
        meteoro.transform.Rotate(0f, 0f, Random.Range(0f, 360f));
        return meteoro;
    }

    void CriarCristal(Transform muro, float x, float y)
    {
        var cristal = Instantiate(cristalPrefab, muro);
        cristal.transform.localPosition = new Vector3(x, y, 0f);
    }
}
