using UnityEngine;

/// <summary>
/// Cria, sem parar, fileiras de meteoros (os "canos" do Flappy Bird)
/// com uma fresta em posição aleatória e um cristal no meio da fresta.
/// </summary>
public class GeradorDeMuros : MonoBehaviour
{
    public GameObject meteoroPrefab;
    public GameObject cristalPrefab;

    [Tooltip("Altura onde as fileiras nascem (acima da tela).")]
    public float alturaInicial = 7f;

    [Tooltip("Distância vertical entre uma fileira e a próxima.")]
    public float distanciaEntreMuros = 4f;

    [Tooltip("Largura da abertura por onde a nave passa.")]
    public float larguraFresta = 2.2f;

    [Tooltip("Espaço entre os centros de dois meteoros da mesma fileira.")]
    public float espacoEntreMeteoros = 0.9f;

    // TODO (grupo): diminuir larguraFresta e aumentar a velocidade com o tempo (dificuldade).

    float distanciaPercorrida;

    void Start()
    {
        // Já começa com uma fileira para o jogador não esperar.
        distanciaPercorrida = distanciaEntreMuros;
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null || gm.FimDeJogo) return;

        distanciaPercorrida += gm.velocidade * Time.deltaTime;
        if (distanciaPercorrida >= distanciaEntreMuros)
        {
            distanciaPercorrida -= distanciaEntreMuros;
            CriarMuro(gm.limiteLateral);
        }
    }

    void CriarMuro(float limite)
    {
        var muro = new GameObject("Muro");
        muro.transform.position = new Vector3(0f, alturaInicial, 0f);
        muro.AddComponent<DescerNaTela>();

        // Centro da fresta sorteado, sem encostar nas paredes.
        float meiaFresta = larguraFresta / 2f;
        float centroFresta = Random.Range(-limite + meiaFresta + 0.3f, limite - meiaFresta - 0.3f);

        for (float x = -limite + espacoEntreMeteoros / 2f; x < limite; x += espacoEntreMeteoros)
        {
            if (Mathf.Abs(x - centroFresta) < meiaFresta + espacoEntreMeteoros / 2f) continue;

            var meteoro = Instantiate(meteoroPrefab, muro.transform);
            meteoro.transform.localPosition = new Vector3(x, Random.Range(-0.15f, 0.15f), 0f);
            meteoro.transform.Rotate(0f, 0f, Random.Range(0f, 360f));
        }

        var cristal = Instantiate(cristalPrefab, muro.transform);
        cristal.transform.localPosition = new Vector3(centroFresta, 0f, 0f);
    }
}
