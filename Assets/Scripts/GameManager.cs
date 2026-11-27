using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla a partida: pontos, velocidade do cenário e fim de jogo.
/// Existe um só na cena (GameManager.Instancia).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Tooltip("Velocidade com que os muros descem (unidades por segundo).")]
    public float velocidade = 3f;

    [Tooltip("Metade da largura da área de jogo. As paredes ficam em -limite e +limite.")]
    public float limiteLateral = 3f;

    public int Pontos { get; private set; }
    public bool FimDeJogo { get; private set; }

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (FimDeJogo && Entrada.Reiniciar())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
        Time.timeScale = 0f; // congela tudo
        // TODO (grupo): salvar recorde, tocar som de explosão, mostrar tela de Game Over.
    }

    // Interface provisória feita com OnGUI. O grupo pode trocar por um Canvas com TextMeshPro.
    void OnGUI()
    {
        var estilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(Screen.height * 0.05f),
            alignment = TextAnchor.UpperCenter,
            fontStyle = FontStyle.Bold
        };
        estilo.normal.textColor = Color.white;

        GUI.Label(new Rect(0, 10, Screen.width, Screen.height * 0.1f), "Cristais: " + Pontos, estilo);

        if (FimDeJogo)
        {
            estilo.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height),
                "FIM DE JOGO\n" + Pontos + " cristais\n\nAperte R para jogar de novo", estilo);
        }
    }
}
