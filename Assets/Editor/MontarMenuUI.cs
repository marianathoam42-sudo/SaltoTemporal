using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class MontarMenuUI
{
    [MenuItem("Salto Temporal/Adicionar Menu e UI na Cena")]
    public static void CriarUI()
    {
        // Remove Canvas/Menu antigos se existirem
        var antigoCanvas = GameObject.Find("CanvasUI");
        if (antigoCanvas != null) Object.DestroyImmediate(antigoCanvas);

        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm == null)
        {
            EditorUtility.DisplayDialog("Aviso", "Abra a cena 'Jogo' antes de gerar o menu.", "OK");
            return;
        }

        var menuMgr = gm.GetComponent<MenuManager>();
        if (menuMgr == null) menuMgr = gm.gameObject.AddComponent<MenuManager>();

        // 1. Canvas principal (responsivo para PC e Celular)
        var canvasObj = new GameObject("CanvasUI");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 2. EventSystem para cliques e toques funcionarem
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esObj.AddComponent<InputSystemUIInputModule>();
#else
            esObj.AddComponent<StandaloneInputModule>();
#endif
        }

        // 3. Painel Menu Inicial
        var painelMenu = CriarPainel(canvasObj.transform, "PainelMenuInicial", new Color(0.03f, 0.02f, 0.08f, 0.88f));
        CriarTexto(painelMenu.transform, "Titulo", "SALTO TEMPORAL\n<size=42>CORREDORES DO VAZIO</size>", 74, new Vector2(0, 360), new Color(0.35f, 0.85f, 1f), FontStyle.Bold);
        var txtRecordeMenu = CriarTexto(painelMenu.transform, "RecordeMenu", "RECORDE: 0", 40, new Vector2(0, 170), new Color(1f, 0.85f, 0.25f), FontStyle.Bold);
        CriarTexto(painelMenu.transform, "Controles", "A / D ou Setas: mover    W ou Seta p/ cima: atirar\nEspaço: teleporte    Enter: começar\nDesvie dos meteoros e colete cristais", 32, new Vector2(0, -250), new Color(0.8f, 0.85f, 0.95f), FontStyle.Normal);

        var btnJogar = CriarBotao(painelMenu.transform, "BotaoJogar", "JOGAR", new Vector2(0, 30), new Color(0.18f, 0.65f, 0.95f));
        UnityEventTools.AddPersistentListener(btnJogar.onClick, menuMgr.IniciarPartida);

        var btnSair = CriarBotao(painelMenu.transform, "BotaoSair", "SAIR", new Vector2(0, -100), new Color(0.35f, 0.35f, 0.45f));
        UnityEventTools.AddPersistentListener(btnSair.onClick, menuMgr.SairDoJogo);

        // Volume da música
        CriarTexto(painelMenu.transform, "VolumeTexto", "VOLUME DA MÚSICA", 30, new Vector2(0, -380), new Color(0.8f, 0.85f, 0.95f), FontStyle.Bold);
        var sliderVolume = CriarSlider(painelMenu.transform, "SliderVolume", new Vector2(0, -430));
        UnityEventTools.AddPersistentListener(sliderVolume.onValueChanged, menuMgr.AlterarVolume);

        // 4. Painel HUD (Durante o Jogo)
        var painelHUD = CriarPainel(canvasObj.transform, "PainelHUD", Color.clear);
        var txtPontosHUD = CriarTexto(painelHUD.transform, "PontosHUD", "CRISTAIS: 0", 48, Vector2.zero, Color.white, FontStyle.Bold);
        PrenderNoTopo(txtPontosHUD.rectTransform, -50f);
        var txtTeleporteHUD = CriarTexto(painelHUD.transform, "TeleporteHUD", "TELEPORTE: PRONTO", 30, Vector2.zero, new Color(0.4f, 0.9f, 1f), FontStyle.Bold);
        PrenderNoTopo(txtTeleporteHUD.rectTransform, -105f);

        // 5. Painel Game Over
        var painelGO = CriarPainel(canvasObj.transform, "PainelGameOver", new Color(0.08f, 0.01f, 0.04f, 0.90f));
        CriarTexto(painelGO.transform, "TituloGO", "FIM DE JOGO", 76, new Vector2(0, 340), new Color(1f, 0.32f, 0.32f), FontStyle.Bold);
        var txtPontosFinais = CriarTexto(painelGO.transform, "PontosFinais", "CRISTAIS COLETADOS: 0", 44, new Vector2(0, 170), Color.white, FontStyle.Bold);
        var txtRecordeFinal = CriarTexto(painelGO.transform, "RecordeFinal", "RECORDE: 0", 40, new Vector2(0, 85), new Color(1f, 0.85f, 0.25f), FontStyle.Bold);

        var btnReiniciar = CriarBotao(painelGO.transform, "BotaoReiniciar", "JOGAR DE NOVO", new Vector2(0, -70), new Color(0.18f, 0.72f, 0.45f));
        UnityEventTools.AddPersistentListener(btnReiniciar.onClick, menuMgr.ReiniciarDireto);

        var btnMenu = CriarBotao(painelGO.transform, "BotaoVoltarMenu", "MENU INICIAL", new Vector2(0, -210), new Color(0.28f, 0.42f, 0.75f));
        UnityEventTools.AddPersistentListener(btnMenu.onClick, menuMgr.VoltarAoMenu);

        // Vincula referências no MenuManager
        menuMgr.painelMenuInicial = painelMenu;
        menuMgr.painelHUD = painelHUD;
        menuMgr.painelGameOver = painelGO;
        menuMgr.textoRecordeMenu = txtRecordeMenu;
        menuMgr.textoPontosHUD = txtPontosHUD;
        menuMgr.textoPontosFinais = txtPontosFinais;
        menuMgr.textoRecordeFinal = txtRecordeFinal;
        menuMgr.textoTeleporteHUD = txtTeleporteHUD;
        menuMgr.sliderVolume = sliderVolume;

        painelHUD.SetActive(false);
        painelGO.SetActive(false);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Salto Temporal] Menu Inicial, HUD e Game Over criados com sucesso!");
    }

    static GameObject CriarPainel(Transform pai, string nome, Color cor)
    {
        var obj = new GameObject(nome);
        obj.transform.SetParent(pai, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        if (cor.a > 0f)
        {
            var img = obj.AddComponent<Image>();
            img.color = cor;
        }
        return obj;
    }

    // Gruda o texto no topo da tela (funciona com tela deitada ou em pé).
    static void PrenderNoTopo(RectTransform rect, float y)
    {
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(920, 60);
        rect.anchoredPosition = new Vector2(0, y);
    }

    static Slider CriarSlider(Transform pai, string nome, Vector2 pos)
    {
        // Slider padrão da Unity, sem imagens (os retângulos ficam lisos e coloridos).
        var obj = DefaultControls.CreateSlider(new DefaultControls.Resources());
        obj.name = nome;
        obj.transform.SetParent(pai, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(520, 28);
        rect.anchoredPosition = pos;

        var slider = obj.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.5f;

        obj.transform.Find("Background").GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.3f);
        obj.transform.Find("Fill Area/Fill").GetComponent<Image>().color = new Color(0.18f, 0.65f, 0.95f);
        var handle = obj.transform.Find("Handle Slide Area/Handle");
        handle.GetComponent<Image>().color = Color.white;
        handle.GetComponent<RectTransform>().sizeDelta = new Vector2(36, 0);
        return slider;
    }

    static Text CriarTexto(Transform pai, string nome, string conteudo, int tamanho, Vector2 pos, Color cor, FontStyle estilo)
    {
        var obj = new GameObject(nome);
        obj.transform.SetParent(pai, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(920, 220);
        rect.anchoredPosition = pos;

        var txt = obj.AddComponent<Text>();
        txt.text = conteudo;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = tamanho;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = cor;
        txt.fontStyle = estilo;
        txt.supportRichText = true;
        txt.raycastTarget = false; // texto não bloqueia cliques em botões e no slider
        return txt;
    }

    static Button CriarBotao(Transform pai, string nome, string rotulo, Vector2 pos, Color corFundo)
    {
        var obj = new GameObject(nome);
        obj.transform.SetParent(pai, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(460, 105);
        rect.anchoredPosition = pos;

        var img = obj.AddComponent<Image>();
        img.color = corFundo;

        var btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;

        var txt = CriarTexto(obj.transform, "Texto", rotulo, 38, Vector2.zero, Color.white, FontStyle.Bold);
        txt.rectTransform.sizeDelta = rect.sizeDelta;

        return btn;
    }
}
