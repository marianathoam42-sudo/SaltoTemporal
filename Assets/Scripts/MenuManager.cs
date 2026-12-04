using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Gerencia o Menu Inicial, o placar durante a partida e a tela de Game Over,
/// incluindo o recorde salvo localmente via PlayerPrefs.
/// </summary>
public class MenuManager : MonoBehaviour
{
    public static MenuManager Instancia { get; private set; }

    [Header("Painéis de UI")]
    public GameObject painelMenuInicial;
    public GameObject painelHUD;
    public GameObject painelGameOver;

    [Header("Textos")]
    public Text textoRecordeMenu;
    public Text textoPontosHUD;
    public Text textoPontosFinais;
    public Text textoRecordeFinal;
    public Text textoTeleporteHUD;

    [Header("Som")]
    public Slider sliderVolume;

    const string ChaveRecorde = "SaltoTemporal_Recorde";
    static bool pularMenuNaProximaCarga = false;

    public bool JogoIniciado { get; private set; }

    NaveController nave;

    /// <summary>Chamado pelo slider de volume do menu.</summary>
    public void AlterarVolume(float valor)
    {
        MusicaDeFundo.Volume = valor;
    }

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        int recorde = PlayerPrefs.GetInt(ChaveRecorde, 0);
        if (textoRecordeMenu != null)
            textoRecordeMenu.text = "RECORDE: " + recorde;

        if (sliderVolume != null)
            sliderVolume.SetValueWithoutNotify(MusicaDeFundo.Volume);

        if (pularMenuNaProximaCarga)
        {
            pularMenuNaProximaCarga = false;
            IniciarPartida();
        }
        else
        {
            MostrarMenuInicial();
        }
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null) return;

        // Atualiza os cristais na tela durante a partida
        if (JogoIniciado && !gm.FimDeJogo && textoPontosHUD != null)
        {
            textoPontosHUD.text = "CRISTAIS: " + gm.Pontos;
        }

        // Mostra se o teleporte está pronto ou quanto falta
        if (JogoIniciado && !gm.FimDeJogo && textoTeleporteHUD != null)
        {
            if (nave == null) nave = FindFirstObjectByType<NaveController>();
            float falta = nave != null ? nave.TempoParaTeleporte : 0f;
            textoTeleporteHUD.text = falta <= 0f
                ? "TELEPORTE: PRONTO (ESPAÇO)"
                : "TELEPORTE: " + falta.ToString("0.0") + "s";
            textoTeleporteHUD.color = falta <= 0f ? new Color(0.4f, 0.9f, 1f) : new Color(0.6f, 0.6f, 0.7f);
        }

        // Atalho de teclado: Enter ou R no Menu Inicial começa o jogo (Espaço é o teleporte)
        if (!JogoIniciado && !gm.FimDeJogo && Entrada.Reiniciar())
        {
            IniciarPartida();
        }
    }

    public void MostrarMenuInicial()
    {
        JogoIniciado = false;
        Time.timeScale = 0f; // Mantém o jogo pausado no fundo enquanto está no menu

        if (painelMenuInicial != null) painelMenuInicial.SetActive(true);
        if (painelHUD != null) painelHUD.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(false);
    }

    public void IniciarPartida()
    {
        JogoIniciado = true;
        Time.timeScale = 1f;

        if (painelMenuInicial != null) painelMenuInicial.SetActive(false);
        if (painelHUD != null) painelHUD.SetActive(true);
        if (painelGameOver != null) painelGameOver.SetActive(false);
    }

    public void ExibirGameOver(int pontosFinais)
    {
        int recordeAtual = PlayerPrefs.GetInt(ChaveRecorde, 0);
        bool novoRecorde = false;

        if (pontosFinais > recordeAtual)
        {
            recordeAtual = pontosFinais;
            PlayerPrefs.SetInt(ChaveRecorde, recordeAtual);
            PlayerPrefs.Save();
            novoRecorde = true;
        }

        if (painelHUD != null) painelHUD.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(true);

        if (textoPontosFinais != null)
            textoPontosFinais.text = "CRISTAIS COLETADOS: " + pontosFinais;

        if (textoRecordeFinal != null)
            textoRecordeFinal.text = novoRecorde
                ? "NOVO RECORDE: " + recordeAtual + "!"
                : "RECORDE: " + recordeAtual;
    }

    public void ReiniciarDireto()
    {
        pularMenuNaProximaCarga = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VoltarAoMenu()
    {
        pularMenuNaProximaCarga = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SairDoJogo()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
