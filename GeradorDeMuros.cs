using UnityEngine;

/// <summary>
/// Cria, sem parar, fileiras de meteoros (os "canos" do Flappy Bird)
/// com uma fresta em posição aleatória e um cristal no meio da fresta.
/// </summary>
public class GeradorDeMuros : MonoBehaviour
{
    public GameObject meteoroPrefab;
    public GameObject cristalPrefab;

    [Tooltip("Altura base onde as fileiras nascem (acima da tela).")]
    public float alturaInicial = 7f;

    [Tooltip("Distância vertical entre uma fileira e a próxima.")]
    public float distanciaEntreMuros = 4f;

    [Tooltip("Largura da abertura por onde a nave passa.")]
    public float larguraFresta = 2.2f;

    [Tooltip("Espaço entre os centros de dois meteoros da mesma fileira.")]
    public float espacoEntreMeteoros = 0.9f;

    float distanciaPercorrida;
    float alturaMinimaSpawnAtual;

    void Start()
    {
        alturaMinimaSpawnAtual = alturaInicial;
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

    /// <summary>
    /// Chamado quando a nave teleporta para que os próximos muros nasçam à frente (acima) dela.
    /// </summary>
    public void SincronizarAlturaComTeleport(float novoYNave, float margemAcima = 8f)
    {
        float alturaDesejada = Mathf.Max(alturaInicial, novoYNave + margemAcima);
        if (alturaDesejada > alturaMinimaSpawnAtual)
        {
            alturaMinimaSpawnAtual = alturaDesejada;
        }
    }

    void CriarMuro(float limite)
    {
        // Garante que a altura mínima acompanhe a câmera caso ela tenha subido,
        // mas nunca fique abaixo da nova altura sincronizada pelo teleporte.
        float alturaSpawn = Mathf.Max(alturaInicial, alturaMinimaSpawnAtual);
        if (Camera.main != null && Camera.main.orthographic)
        {
            float topoVisivel = Camera.main.transform.position.y + Camera.main.orthographicSize + 1.5f;
            alturaSpawn = Mathf.Max(alturaSpawn, topoVisivel);
        }

        var muro = new GameObject("Muro");
        muro.transform.position = new Vector3(0f, alturaSpawn, 0f);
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
