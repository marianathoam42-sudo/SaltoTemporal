using UnityEngine;

/// <summary>
/// Lê os controles do jogador num lugar só.
/// Funciona tanto com o Input System novo quanto com o Input Manager antigo.
/// Para adicionar toque no celular ou o teleporte, é aqui que se mexe.
/// </summary>
public static class Entrada
{
    /// <summary>-1 = esquerda, 0 = parado, 1 = direita (A/D ou setas).</summary>
    public static float Horizontal()
    {
#if ENABLE_INPUT_SYSTEM
        var teclado = UnityEngine.InputSystem.Keyboard.current;
        if (teclado == null) return 0f;
        float h = 0f;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) h -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) h += 1f;
        return h;
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }

    /// <summary>Atirar: W ou seta para cima (segurar dispara sem parar, respeitando a recarga).</summary>
    public static bool Atirar()
    {
#if ENABLE_INPUT_SYSTEM
        var teclado = UnityEngine.InputSystem.Keyboard.current;
        return teclado != null && (teclado.wKey.isPressed || teclado.upArrowKey.isPressed);
#else
        return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
#endif
    }

    /// <summary>Verdadeiro no quadro em que o jogador aperta Espaço (teleporte).</summary>
    public static bool Teleporte()
    {
#if ENABLE_INPUT_SYSTEM
        var teclado = UnityEngine.InputSystem.Keyboard.current;
        return teclado != null && teclado.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    /// <summary>Verdadeiro no quadro em que o jogador aperta R ou Enter (para reiniciar).</summary>
    public static bool Reiniciar()
    {
#if ENABLE_INPUT_SYSTEM
        var teclado = UnityEngine.InputSystem.Keyboard.current;
        return teclado != null && (teclado.rKey.wasPressedThisFrame || teclado.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return);
#endif
    }
}
