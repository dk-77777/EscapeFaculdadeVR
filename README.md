<div align="center">

# EscapeFaculdadeVR

Depois da última aula, você descobre que a saída da faculdade está trancada. Em EscapeFaculdadeVR, você explora o campus em realidade virtual à procura dos cartões que abrem a porta.

Desenvolvido por **Gustavo Henrique da Silva Barbosa Pereira** e **Louize Vinciaqui Garcia**.

![Unity 6000.6.7f1](https://img.shields.io/badge/Unity-6000.6.7f1-20232a)
![Android 8 ou superior](https://img.shields.io/badge/Android-8%2B-2e7d32)
![Google Cardboard](https://img.shields.io/badge/VR-Google%20Cardboard-1a5b82)
![Versão 1.0.0-beta.2](https://img.shields.io/badge/vers%C3%A3o-1.0.0--beta.2-a43d48)

[**Baixar APK**](https://github.com/dk-77777/EscapeFaculdadeVR/releases/download/v1.0.0-beta.2/EscapeFaculdadeVR-1.0.0-beta.2.apk) · [**Baixar projeto + APK**](https://github.com/dk-77777/EscapeFaculdadeVR/releases/download/v1.0.0-beta.2/EscapeFaculdadeVR-1.0.0-beta.2-completo.zip) · [Manual de entrega](EscapeFaculdadeVR/README_ENTREGA.md)

![Refeitório da faculdade dentro do jogo](EscapeFaculdadeVR/Docs/Production/Evidence/14_refeitorio.png)

</div>

## O jogo

Os sete ambientes do campus são ligados por 16 pontos de teleporte. As salas guardam as pistas para quatro enigmas. Quando encontrar os três cartões, leve-os ao terminal da saída. Se o professor avistar você durante a patrulha, entre em uma sala segura para despistá-lo.

| Laboratório | Biblioteca |
| --- | --- |
| ![Laboratório com computadores e quadro](EscapeFaculdadeVR/Docs/Production/Evidence/14_laboratorio.png) | ![Biblioteca com estantes e mesas](EscapeFaculdadeVR/Docs/Production/Evidence/14_biblioteca.png) |

## Como jogar

| Onde | Como começar |
| --- | --- |
| Android com Cardboard | Instale o APK em um celular com Android 8 ou superior, OpenGL ES 3 e sensores compatíveis. Configure o visor no Cardboard. Mire com o retículo e confirme com o botão do visor ou com um toque na tela. |
| Unity sem visor | Abra a subpasta `EscapeFaculdadeVR/` no Unity 6000.6.7f1. Selecione a cena `Assets/_EscapeFaculdade/Scenes/Game.unity` e pressione **Play**. Na aba **Game**, use as setas para mirar ou segure o botão direito enquanto move o mouse. Confirme com o clique esquerdo. |

**Na versão em desenvolvimento no Unity**, escolha **Iniciar** e ouça o professor. Quando a sala apagar, mire no interruptor iluminado em âmbar e confirme. Para pausar, olhe para baixo e confirme em **Pausa** ou pressione **Esc** no Editor. O menu mostra seu objetivo e quantos cartões você já encontrou.

Para se deslocar, mire em um marcador no chão e confirme. Nos teclados, **LIM** apaga o último dígito e **OK** envia o código. Em **Opções**, você pode ajustar o volume e reduzir a variação da luz.

## Estado da beta

A beta.2 corrige a confirmação de toques rápidos e evita que legendas antigas voltem depois da pausa. No Unity, a campanha completa e os 50 ciclos de pausa e retomada fizeram parte dos 15 testes de Play Mode aprovados.

O APK para ARMv7 e ARM64 usa assinatura de debug para avaliação local. Ainda falta testar os sensores, o botão do visor, o conforto e o desempenho no celular. [Relatório de QA](EscapeFaculdadeVR/Docs/qa/QA_AUDIT_REPORT.md) · [Histórico](EscapeFaculdadeVR/CHANGELOG.md)

## Arquivos do projeto

| Pasta | Conteúdo |
| --- | --- |
| [EscapeFaculdadeVR/](EscapeFaculdadeVR/) | Projeto Unity com cenas, scripts, prefabs, áudio, testes e configuração Android. |
| [SourceArt/](SourceArt/) | Fontes Blender da arquitetura e do mobiliário. |
| [ArteProfessor/](ArteProfessor/LowPoly/ProfessorReferencia/) | Fontes do visual provisório usado na campanha. |
| [Tools/Production/](Tools/Production/) | Scripts de produção e auditoria. |

[Créditos e licenças](EscapeFaculdadeVR/CREDITOS.md) · [Roteiro de demonstração](EscapeFaculdadeVR/Docs/Production/ROTEIRO_DEMONSTRACAO.md)
