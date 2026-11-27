using UnityEngine;

/// <summary>
/// Garante que a área de jogo inteira (paredes incluídas) caiba na tela,
/// seja no PC (tela deitada) ou no celular (tela em pé).
/// </summary>
[RequireComponent(typeof(Camera))]
public class AjusteDeCamera : MonoBehaviour
{
    public float alturaMinima = 5f;
    public float margem = 0.5f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        float meiaLargura = (gm != null ? gm.limiteLateral : 3f) + margem;
        cam.orthographicSize = Mathf.Max(alturaMinima, meiaLargura / cam.aspect);
    }
}
