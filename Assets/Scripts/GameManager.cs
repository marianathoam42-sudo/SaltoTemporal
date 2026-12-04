using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla a partida: pontos, velocidade do cenário e fim de jogo.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Tooltip("Velocidade com que os muros descem (unidades por segundo).")]
    public float velocidade = 3f;

    [Tooltip("Metade da largura da área de jogo. As paredes ficam em -limite e +limite.")]
    public float limiteLateral = 4.5f;

    public int Pontos { get; private set; }
    public bool FimDeJogo { get; private set; }

    /// <summary>Verdadeiro enquanto a partida está rolando (fora do menu e antes de perder).</summary>
    public bool EmJogo => !FimDeJogo && (MenuManager.Instancia == null || MenuManager.Instancia.JogoIniciado);

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        if (MenuManager.Instancia == null)
            Debug.LogWarning("Menu não está na cena: abra a cena Jogo e clique em 'Salto Temporal > Adicionar Menu e UI na Cena'.");
    }

    void Update()
    {
        if (FimDeJogo && Entrada.Reiniciar())
        {
            if (MenuManager.Instancia != null)
            {
                MenuManager.Instancia.ReiniciarDireto();
            }
            else
            {
                // Sem menu na cena: reinicia do jeito antigo.
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    public void AdicionarPonto()
    {
        if (FimDeJogo) return;
        Pontos++;
    }

    public void PerderJogo()
    {
        if (FimDeJogo) return;
        FimDeJogo = true;
        Time.timeScale = 0f;

        if (MenuManager.Instancia != null)
            MenuManager.Instancia.ExibirGameOver(Pontos);
    }
}
