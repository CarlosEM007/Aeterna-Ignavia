# Aeterna Ignavia

![Unity 6](https://img.shields.io/badge/Unity-6-222c37?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Cookie Jam #5](https://img.shields.io/badge/Cookie_Jam-%235-c47a3a)
![Status](https://img.shields.io/badge/status-concluído-2e7d32)

> Um terror curto em primeira pessoa sobre preguiça: ficar no sofá comendo cookies parecia uma boa ideia.

**[▶ Jogar no itch.io](https://carlosemenegassi.itch.io/aeterna-ignavia)**

![Menu do jogo, com o título Aeterna Ignavia sobre uma sala com sofá e uma TV antiga](docs/images/menu.webp)

## Sumário

- [Sobre o jogo](#sobre-o-jogo)
- [Como jogar](#como-jogar)
- [Capturas de tela](#capturas-de-tela)
- [Como foi o projeto](#como-foi-o-projeto)
- [Tecnologias](#tecnologias)
- [Estrutura do código](#estrutura-do-código)
- [Sobre este repositório](#sobre-este-repositório)
- [Créditos](#créditos)
- [Autor](#autor)

## Sobre o jogo

Fiz o Aeterna Ignavia sozinho em uma semana para a **Cookie Jam #5**. O tema era **preguiça**, e o nome vem do latim: "preguiça eterna".

A esposa do protagonista o convida para caminhar e ele prefere ficar em casa comendo cookies. A partir dessa escolha, o apartamento deixa de ser um lugar seguro.

- Exploração em primeira pessoa, com interação com objetos e personagens
- Diálogos com efeito de digitação
- Perseguição com checkpoint: se o monstro alcançar o jogador, ele volta ao último ponto salvo
- Música e efeitos sonoros que mudam a cada cena
- Textos em português e inglês (Por enquanto só inglês aplicado)

## Como jogar

| Ação | Controle |
| --- | --- |
| Andar | `W` `A` `S` `D` |
| Olhar | Mouse |
| Interagir | `E` |

## Capturas de tela

| Apartamento | Parque |
| --- | --- |
| ![Sala do apartamento com sofá, mesa, portas e prateleiras](docs/images/apartamento.webp) | ![Monstro com crânio no fim de uma trilha escura entre árvores](docs/images/parque.webp) |

## Como foi o projeto

Foi minha **primeira game jam** e meu **primeiro jogo 3D**. Eu tinha receio de trabalhar com 3D, mas descobri que é muito divertido e viciante.

**Desafios**

- **Interação e controle de cena:** fazer objetos, diálogos e gatilhos de cena funcionarem juntos foi a parte mais difícil. Eu ainda estava aprendendo a organizar a arquitetura de um jogo, e no projeto seguinte esses pontos ficaram bem melhores.
- **Prazo de uma semana:** tive que pensar na ideia e criar tudo em pouco tempo. Passei o fim de semana inteiro no jogo e cortei algumas coisas que queria fazer, mas gostei do resultado.

**Resultado:** fiquei em **53º de 90** jogos. Só depois entendi que, numa jam, a visibilidade também depende de avaliar e comentar os jogos dos outros participantes. Aprendi muito com o projeto e me diverti fazendo e jogando.

Este jogo fica como saiu da jam: não pretendo mais alterá-lo.

## Tecnologias

- **Unity 6**
- **C#**
- **Unity Input System**
- **TextMeshPro**

## Estrutura do código

O projeto é organizado por funcionalidade em `Assets/Project`:

```text
Assets/Project
├── Characters   # Esposa e monstro (perseguição, passos, captura)
├── Controllers  # Eventos de cena, morte/checkpoint, névoa, corredor
├── CookieJar    # Pote e cookie
├── Core         # Áudio, idiomas, menu, créditos, interação base
├── Hud          # Caixa de diálogo e ícone de interação
├── Player       # Movimento, câmera, mão e interação
└── Scenario     # Apartamento, portas, corredor, parque, árvores
```

Alguns pontos do código:

- **`IInteractable` e `AbstractGrabbableMB`:** a interação usa uma interface comum, então o jogador interage do mesmo jeito com portas, pote, cookie e personagens.
- **`AudioManagerMB`:** uma instância única controla a música e os efeitos de todas as cenas.
- **`TranslateScript`:** reúne todos os textos do jogo em português e inglês.
- **`DeathControllerMB`:** guarda cópias dos gatilhos de cena para restaurá-los quando o jogador morre e volta ao checkpoint.
- **`HallTeleportControllerMB`:** cria a sensação de corredor infinito teletransportando o jogador.

Convenção de nomes: `MB` indica `MonoBehaviour` e `SO` indica `ScriptableObject`.

## Sobre este repositório

Este repositório serve **apenas para consultar o código-fonte**. Ele contém só a pasta `Assets`, sem `ProjectSettings` e `Packages`, então **não abre diretamente na Unity**. Para jogar, use o [link do itch.io](https://carlosemenegassi.itch.io/aeterna-ignavia).

## Créditos

O jogo usa modelos, texturas, sons e músicas de terceiros.

> Vou procurar os assets que usei.

## Autor

**Carlos Eduardo Menegassi**

[GitHub](https://github.com/CarlosEM007) · [LinkedIn](https://www.linkedin.com/in/carlosemenegassi/) · [itch.io](https://carlosemenegassi.itch.io/)
