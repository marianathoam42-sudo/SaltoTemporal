# SaltoTemporal

NOMES: MARIANA THOMAZ, PEDRO HENRIQUE RODRIGUES DE MELO, GEOVANNA LETÍCIA, JOÃO VITOR FERNANDES.

## Salto Temporal: Corredores do Vazio

Jogo 2D infinito (estilo Flappy Bird, visto de cima): a nave desvia de muros de meteoros
passando pela fresta e coleta cristais. Cada cristal vale 1 ponto.

### Como abrir
1. No Unity Hub: **Add > Add project from disk** e escolha esta pasta.
2. Na primeira vez, a cena `Assets/Scenes/Jogo.unity` é montada sozinha.
   Se a Unity perguntar sobre o *Input System*, clique em **Yes** (ela reinicia).
3. Abra a cena `Jogo` e aperte **Play**.

### Controles
- **A / D** ou **setas**: mover a nave
- **R** ou **Enter**: jogar de novo depois de perder

### O que já existe (base)
- Nave que anda só para os lados (`NaveController.cs`)
- Muros de meteoros com uma fresta aleatória descendo sem parar (`GeradorDeMuros.cs`)
- Cristais na fresta, +1 ponto (`Cristal.cs`)
- Morte ao bater em meteoro ou parede, e reinício (`GameManager.cs`)

### O que falta (para o grupo)
- [ ] Teleporte (dash) na barra de espaço, com recarga
- [ ] Dificuldade aumentando (velocidade e fresta menor)
- [ ] Recorde salvo (`PlayerPrefs`)
- [ ] Alienígenas, fundo de estrelas, sons
- [ ] Menu inicial e tela de Game Over
- [ ] Controle por toque no celular (em `Entrada.cs`)

### Créditos
Imagens: *Space Shooter Redux* por Kenney (www.kenney.nl), licença CC0.
