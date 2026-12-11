<div align="center">

# EscapeFaculdadeVR

**Depois da última aula, a porta continua trancada.**

Escape room em realidade virtual ambientado numa faculdade. Explore as salas, resolva os enigmas e encontre três cartões para liberar a saída. Preste atenção aos passos no corredor.

![Unity 6000.6.7f1](https://img.shields.io/badge/Unity-6000.6.7f1-20232a)
![Android 8 ou superior](https://img.shields.io/badge/Android-8%2B-2e7d32)
![Google Cardboard](https://img.shields.io/badge/VR-Google%20Cardboard-1a5b82)
![Versão 1.0.0-beta.2](https://img.shields.io/badge/vers%C3%A3o-1.0.0--beta.2-a43d48)

[**Baixar APK**](https://github.com/dk-77777/EscapeFaculdadeVR/releases/download/v1.0.0-beta.2/EscapeFaculdadeVR-1.0.0-beta.2.apk) · [**Baixar projeto + APK**](https://github.com/dk-77777/EscapeFaculdadeVR/releases/download/v1.0.0-beta.2/EscapeFaculdadeVR-1.0.0-beta.2-completo.zip) · [Manual de entrega](EscapeFaculdadeVR/README_ENTREGA.md)

![Refeitório da faculdade dentro do jogo](EscapeFaculdadeVR/Docs/Production/Evidence/14_refeitorio.png)

</div>

## A investigação

O campus conecta sete ambientes e 16 pontos de teleporte. A campanha tem **quatro enigmas**, **três cartões distintos** e um **terminal de saída**. As pistas ficam nas salas. O professor patrulha o campus e pode iniciar uma perseguição. Use as salas seguras para escapar do campo de visão dele.

| Laboratório | Biblioteca |
| --- | --- |
| ![Laboratório com computadores e quadro](EscapeFaculdadeVR/Docs/Production/Evidence/14_laboratorio.png) | ![Biblioteca com estantes e mesas](EscapeFaculdadeVR/Docs/Production/Evidence/14_biblioteca.png) |

## Como jogar

| Onde | Como começar |
| --- | --- |
| **Android + Cardboard** | Instale o APK em um celular com Android 8 ou superior, OpenGL ES 3 e sensores compatíveis. Configure o visor no Cardboard. Use o retículo para mirar e confirme com o botão do visor ou com um toque na tela. |
| **Unity sem visor** | Abra a subpasta `EscapeFaculdadeVR/` no Unity **6000.6.7f1**. Abra `Assets/_EscapeFaculdade/Scenes/Game.unity` e pressione **Play**. Na aba **Game**, mire com as setas ou mantenha o botão direito do mouse pressionado enquanto o move. Confirme com o clique esquerdo. |

Mire nos marcadores do piso para se deslocar. Nos teclados, **LIM** apaga o último dígito e **OK** confirma o código. O menu de pausa dá acesso a **Continuar**, **Controles**, **Opções** e **Reiniciar**. Em Opções, você pode reduzir as mudanças de luz e ajustar o volume.

## Estado da beta

A **1.0.0-beta.2** inclui as correções de toque, pausa e retomada. Os **15 testes de Play Mode** passaram no Unity, incluindo o fluxo da campanha e 50 ciclos consecutivos de pausa e retomada. O APK foi compilado para **ARMv7 e ARM64** com assinatura de debug, destinada a avaliação local. Sensores, acionamento físico, conforto e desempenho ainda aguardam teste com celular e visor. [Relatório de QA](EscapeFaculdadeVR/Docs/qa/QA_AUDIT_REPORT.md) · [Histórico](EscapeFaculdadeVR/CHANGELOG.md)

## Arquivos do projeto

| Pasta | Conteúdo |
| --- | --- |
| [EscapeFaculdadeVR/](EscapeFaculdadeVR/) | Projeto Unity com cenas, scripts, prefabs, áudio, testes e configuração Android. |
| [SourceArt/](SourceArt/) | Fontes Blender da arquitetura e do mobiliário. |
| [ArteProfessor/](ArteProfessor/LowPoly/ProfessorReferencia/) | Fontes do visual provisório usado na campanha. |
| [Tools/Production/](Tools/Production/) | Scripts de produção e auditoria. |

[Créditos e licenças](EscapeFaculdadeVR/CREDITOS.md) · [Roteiro de demonstração](EscapeFaculdadeVR/Docs/Production/ROTEIRO_DEMONSTRACAO.md)
