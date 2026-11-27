using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta a cena "Jogo" e os prefabs automaticamente na primeira vez que o projeto
/// abre na Unity (se a cena ainda não existir). Também dá para rodar pelo menu
/// "Salto Temporal > Montar cena do zero".
///
/// Depois que a cena existir e estiver no GitHub, o grupo pode editar tudo
/// normalmente pelo Inspector; este script não mexe mais nela sozinho.
/// </summary>
[InitializeOnLoad]
public static class MontarCena
{
    const string CaminhoCena = "Assets/Scenes/Jogo.unity";
    const string PastaPrefabs = "Assets/Prefabs";
    const string PastaSprites = "Assets/Sprites";

    static MontarCena()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!File.Exists(CaminhoCena))
            {
                Montar();
                return;
            }

            // Se a Unity abriu numa cena vazia ("Untitled"), abre a cena do jogo.
            var atual = EditorSceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(atual.path) && !atual.isDirty)
                EditorSceneManager.OpenScene(CaminhoCena);
        };
    }

    [MenuItem("Salto Temporal/Montar cena do zero")]
    public static void MontarPeloMenu()
    {
        if (File.Exists(CaminhoCena) &&
            !EditorUtility.DisplayDialog("Montar cena", "Isso apaga a cena Jogo atual e cria de novo. Continuar?", "Sim", "Cancelar"))
            return;
        Montar();
    }

    static void Montar()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(PastaPrefabs);
        CriarSpriteBranco();
        AssetDatabase.Refresh();

        var spriteNave = CarregarSprite("Nave.png", 100);
        var spriteMeteoro = CarregarSprite("Meteoro.png", 100);
        var spriteCristal = CarregarSprite("Cristal.png", 60);
        var spriteBranco = CarregarSprite("Branco.png", 4);

        // ---------- Prefabs ----------
        var meteoro = new GameObject("Meteoro");
        meteoro.AddComponent<SpriteRenderer>().sprite = spriteMeteoro;
        meteoro.transform.localScale = Vector3.one * 0.85f;
        var colMeteoro = meteoro.AddComponent<CircleCollider2D>();
        colMeteoro.isTrigger = true;
        colMeteoro.radius = 0.4f; // um pouco menor que a imagem, para ser justo com o jogador
        meteoro.AddComponent<Obstaculo>();
        var meteoroPrefab = PrefabUtility.SaveAsPrefabAsset(meteoro, PastaPrefabs + "/Meteoro.prefab");
        Object.DestroyImmediate(meteoro);

        var cristal = new GameObject("Cristal");
        cristal.AddComponent<SpriteRenderer>().sprite = spriteCristal;
        var colCristal = cristal.AddComponent<CircleCollider2D>();
        colCristal.isTrigger = true;
        colCristal.radius = 0.35f;
        cristal.AddComponent<Cristal>();
        var cristalPrefab = PrefabUtility.SaveAsPrefabAsset(cristal, PastaPrefabs + "/Cristal.prefab");
        Object.DestroyImmediate(cristal);

        // ---------- Cena ----------
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.03f, 0.10f);
        camObj.AddComponent<AjusteDeCamera>();

        var gmObj = new GameObject("GameManager");
        var gm = gmObj.AddComponent<GameManager>();
        var gerador = gmObj.AddComponent<GeradorDeMuros>();
        gerador.meteoroPrefab = meteoroPrefab;
        gerador.cristalPrefab = cristalPrefab;

        var nave = new GameObject("Nave");
        nave.transform.position = new Vector3(0f, -3.5f, 0f);
        nave.transform.localScale = Vector3.one * 0.6f;
        var srNave = nave.AddComponent<SpriteRenderer>();
        srNave.sprite = spriteNave;
        srNave.sortingOrder = 10;
        var corpo = nave.AddComponent<Rigidbody2D>();
        corpo.bodyType = RigidbodyType2D.Kinematic;
        corpo.gravityScale = 0f;
        var colNave = nave.AddComponent<BoxCollider2D>();
        colNave.isTrigger = true;
        colNave.size = new Vector2(0.8f, 0.6f);
        nave.AddComponent<NaveController>();

        CriarParede("Parede Esquerda", -gm.limiteLateral, spriteBranco);
        CriarParede("Parede Direita", gm.limiteLateral, spriteBranco);

        EditorSceneManager.SaveScene(cena, CaminhoCena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CaminhoCena, true) };
        AssetDatabase.SaveAssets();

        Debug.Log("[Salto Temporal] Cena 'Jogo' montada em " + CaminhoCena + ". Aperte Play!");
    }

    static void CriarParede(string nome, float x, Sprite sprite)
    {
        var parede = new GameObject(nome);
        parede.transform.position = new Vector3(x, 0f, 0f);
        parede.transform.localScale = new Vector3(0.25f, 30f, 1f);
        var sr = parede.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(0.35f, 0.55f, 1f, 0.8f);
        var col = parede.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        parede.AddComponent<Obstaculo>();
    }

    static void CriarSpriteBranco()
    {
        string caminho = PastaSprites + "/Branco.png";
        if (File.Exists(caminho)) return;
        var tex = new Texture2D(4, 4);
        var pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static Sprite CarregarSprite(string arquivo, float pixelsPorUnidade)
    {
        string caminho = PastaSprites + "/" + arquivo;
        AssetDatabase.ImportAsset(caminho);
        var importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Single;
        importador.spritePixelsPerUnit = pixelsPorUnidade;
        importador.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
    }
}
