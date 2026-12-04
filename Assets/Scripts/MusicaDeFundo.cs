using UnityEngine;

/// <summary>
/// Toca a música espacial em loop o jogo todo, sem reiniciar quando a cena recarrega.
/// Cria-se sozinha ao abrir o jogo (não precisa colocar na cena).
/// Música: Assets/Resources/MusicaEspacial.ogg (CC0, créditos em Assets/Audio).
/// </summary>
public class MusicaDeFundo : MonoBehaviour
{
    const string ChaveVolume = "SaltoTemporal_Volume";
    const float VolumePadrao = 0.5f;

    static MusicaDeFundo instancia;
    AudioSource fonte;

    /// <summary>Volume de 0 a 1. Salvo no PC do jogador.</summary>
    public static float Volume
    {
        get => PlayerPrefs.GetFloat(ChaveVolume, VolumePadrao);
        set
        {
            float v = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(ChaveVolume, v);
            if (instancia != null) instancia.fonte.volume = v;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Criar()
    {
        if (instancia != null) return;

        var clip = Resources.Load<AudioClip>("MusicaEspacial");
        if (clip == null)
        {
            Debug.LogWarning("MusicaDeFundo: não achei Assets/Resources/MusicaEspacial.");
            return;
        }

        var obj = new GameObject("MusicaDeFundo");
        DontDestroyOnLoad(obj);

        // Sem um AudioListener ("ouvido") na cena nenhum som toca. A câmera da cena não tem,
        // então a música traz o seu (e ele continua vivo quando a cena recarrega).
        if (FindFirstObjectByType<AudioListener>() == null)
            obj.AddComponent<AudioListener>();
        instancia = obj.AddComponent<MusicaDeFundo>();
        instancia.fonte = obj.AddComponent<AudioSource>();
        instancia.fonte.clip = clip;
        instancia.fonte.loop = true;
        instancia.fonte.playOnAwake = false;
        instancia.fonte.volume = Volume;
        instancia.fonte.Play();
    }
}
