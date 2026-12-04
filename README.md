# SaltoTemporal

NOMES: MARIANA THOMAZ, PEDRO HENRIQUE RODRIGUES DE MELO, GEOVANNA LETÍCIA, JOÃO VITOR FERNANDES.

## Salto Temporal: Corredores do Vazio

Jogo 2D infinito (estilo Flappy Bird, visto de cima): a nave desvia de muros de meteoros
passando pela fresta e coleta cristais. Cada cristal vale 1 ponto.

## Como baixar o projeto

| Jeito | Bom para | Limitação |
|---|---|---|
| **Baixar ZIP** | Só abrir e testar rápido | Não dá para fazer commit nem push |
| **`git clone`** | Quem vai programar e enviar mudanças | Precisa do Git instalado |

### Opção A: só testar (ZIP)
1. No GitHub, clique no botão verde **Code > Download ZIP**.
2. **Extraia o ZIP** (botão direito > Extrair tudo). Não abra de dentro do ZIP.
3. Siga **Abrir na Unity** (mais abaixo).

### Opção B: para trabalhar no projeto (git clone)
1. Aceite o **convite do repositório** (e-mail ou notificação do GitHub). Sem isso o `push` não funciona.
2. No terminal (Git Bash ou o terminal do VS Code), vá para a pasta onde quer o projeto e clone:
   ```
   cd Desktop
   git clone https://github.com/marianathoam42-sudo/SaltoTemporal.git
   ```
3. Na primeira vez naquele PC, configure seu nome e e-mail (aparecem nos commits):
   ```
   git config --global user.name "Seu Nome"
   git config --global user.email "seu-email-do-github@exemplo.com"
   ```
4. Siga **Abrir na Unity**.

> A partir daí, **antes de começar a trabalhar**, sempre baixe o que os colegas enviaram:
> ```
> cd Desktop/SaltoTemporal
> git pull
> ```

## Abrir na Unity
1. Abra o **Unity Hub**.
2. Clique em **Add > Add project from disk** e escolha a pasta **`SaltoTemporal`** (a que tem `Assets`, `Packages` e `ProjectSettings`).
3. Clique no projeto. **A primeira vez demora alguns minutos** (a Unity cria a pasta `Library`).
4. Se perguntar sobre o *Input System*, clique em **Yes**.
5. A cena **Jogo** abre sozinha. Se não abrir: aba **Project > Assets/Scenes** e dois cliques em **Jogo**.
6. Aperte **Play**, clique dentro da janela **Game** e jogue.

### Versão da Unity
O projeto foi criado na **Unity 6.3 LTS (6000.3.29f1)**.
- **Mesma versão:** abre direto.
- **Outra Unity 6 (6000.x):** o Hub avisa; escolha a versão instalada e confirme. Deve funcionar.
- **Unity 2022 ou mais antiga:** provavelmente não abre. Combinem uma versão em comum.

> **Combinado do grupo:** se você abrir numa versão diferente, a Unity altera a pasta `ProjectSettings`.
> **Não faça commit dessas mudanças** sem combinar com o grupo, senão a versão muda para todo mundo.

## Fluxo do Git no dia a dia
```
git pull                              # 1. baixa o que os colegas enviaram
git status                            # 2. vê o que você mudou
git add .                             # 3. separa as mudanças
git commit -m "o que você fez"        # 4. salva no seu PC
git push                              # 5. envia para o GitHub
```

### Controles
- **A / D** ou **setas**: mover a nave
- **W** ou **seta para cima**: atirar (destrói meteoros)
- **Espaço**: teleporte (a nave some e reaparece depois do próximo muro; recarga de 3 s)
- **Enter**: começar no menu; **R** ou **Enter**: jogar de novo depois de perder

### O que já existe (base)
- Nave que anda só para os lados (`NaveController.cs`)
- Muros de meteoros com uma fresta aleatória descendo sem parar (`GeradorDeMuros.cs`)
- Cristais na fresta, +1 ponto (`Cristal.cs`)
- Morte ao bater em meteoro ou parede, e reinício (`GameManager.cs`)
- Tiro que destrói meteoros (`Tiro.cs`, Mari)
- Muros fechados (meteoros avermelhados): só passa atirando ou teleportando
- Música espacial com volume no menu (`MusicaDeFundo.cs`)

### O que falta (para o grupo)
- [x] Teleporte na barra de espaço, com recarga (Pedro)
- [ ] Dificuldade aumentando (velocidade e fresta menor)
- [x] Recorde salvo (`PlayerPrefs`)
- [ ] Alienígenas, fundo de estrelas, sons
- [x] Menu inicial e tela de Game Over
- [ ] Controle por toque no celular (em `Entrada.cs`)

### Créditos
Imagens: *Space Shooter Redux* por Kenney (www.kenney.nl), licença CC0. O cristal vermelho foi desenhado por código para o projeto.
Música: *Space Music: Out There* por yd (opengameart.org/content/space-music-out-there), licença CC0.
