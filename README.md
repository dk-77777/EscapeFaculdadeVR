<div align="center">

# EscapeFaculdadeVR

Depois da última aula, você descobre que a saída da faculdade está trancada. Em EscapeFaculdadeVR, você explora o campus em realidade virtual à procura dos cartões que abrem a porta.

Desenvolvido por **Gustavo Henrique da Silva Barbosa Pereira** e **Louize Vinciaqui Garcia**.

![Unity 6000.6.7f1](https://img.shields.io/badge/Unity-6000.6.7f1-20232a)
![Android 8 ou superior](https://img.shields.io/badge/Android-8%2B-2e7d32)
![Google Cardboard](https://img.shields.io/badge/VR-Google%20Cardboard-1a5b82)
![1.0.0-rc.2](https://img.shields.io/badge/vers%C3%A3o-1.0.0--rc.2-17695d)

[Manual de entrega](EscapeFaculdadeVR/README_ENTREGA.md) · [Créditos](EscapeFaculdadeVR/CREDITOS.md) · [Testes](EscapeFaculdadeVR/Docs/qa/TEST_RESULTS.md)

![Refeitório em iluminação neutra para revisão](EscapeFaculdadeVR/Docs/qa/evidence/VR13A_pos_refeitorio_meio.png)

</div>

## O jogo

Os sete ambientes do campus são ligados por 16 pontos de teleporte. As salas guardam as pistas para quatro enigmas. Quando encontrar os três cartões, leve-os ao terminal da saída.

| Laboratório | Biblioteca |
| --- | --- |
| ![Laboratório com computadores e quadro](EscapeFaculdadeVR/Docs/qa/evidence/VR14A_bancada.png) | ![Expositor de livros da biblioteca](EscapeFaculdadeVR/Docs/qa/evidence/VR2Final_livros.png) |

## Como jogar

| Onde | Como começar |
| --- | --- |
| APK local da candidata | Instale o arquivo separado em um Android 8 ou superior com OpenGL ES 3 e giroscópio. Configure o visor pelo QR Code do Cardboard. |
| Campanha atual no Unity | Abra a subpasta `EscapeFaculdadeVR/` no Unity 6000.6.7f1. Selecione a cena `Assets/_EscapeFaculdade/Scenes/Game.unity` e pressione **Play**. Na aba **Game**, use as setas para mirar ou segure o botão direito enquanto move o mouse. |

**Olhe até o anel fechar.** Na mira padrão, o teleporte leva 1,5 s e cada dígito leva 1,2 s. Em Opções, selecione a mira clássica para usar 3 s em tudo. Quando o anel se completa, a ação acontece uma vez. Desvie o olhar para cancelar ou para selecionar a mesma tecla de novo. No Cardboard, mire com o centro do visor.

Comece em **Iniciar** e ouça o professor. Na campanha atual, quando a sala apagar, mantenha a mira no interruptor âmbar. Ele liga a lanterna, que acompanha sua mira. Os círculos no chão levam você de uma área a outra. Nos teclados da campanha atual, **DEL** apaga o último dígito e **OK** envia o código.

O professor aparece na abertura e fala pelos alto-falantes. Você pode parar nos corredores e procurar as pistas com calma, mesmo depois de recolher o primeiro cartão.

Para pausar, olhe para baixo e mantenha a mira em **Pausa** ou pressione **Esc** no Editor. O menu mostra seu objetivo e os cartões coletados. Em **Opções**, você pode ajustar o volume, a iluminação, a mira e o perfil gráfico. Se ficar preso, consulte **Dicas** na pausa. Uma segunda visita revela o próximo passo.

## Candidata 1.0.0-rc.2

O professor acha que você usou IA no trabalho. Agora quer ver o que aprendeu neste semestre. No laboratório, procure o pendrive. Na biblioteca, siga a sequência acima das capas. Na sala do professor, leia o quadro e acompanhe as instruções no monitor. O notebook do refeitório dá uma pista sobre o prazo da entrega.

Ao sair, confira seu tempo, os erros e o recorde local para o perfil de mira usado na fuga. A pausa fica fora da contagem.

A candidata é para avaliação local. Falta concluir uma partida no Android com Cardboard, medir o desempenho sustentado e conferir conforto e áudio no visor.

## Arquivos do projeto

| Pasta | Conteúdo |
| --- | --- |
| [EscapeFaculdadeVR/](EscapeFaculdadeVR/) | Projeto Unity com cenas, scripts, prefabs, áudio, testes e configuração Android. |
| [SourceArt/](SourceArt/) | Fontes Blender da arquitetura e do mobiliário. |
| [Tools/Production/](Tools/Production/) | Scripts de produção e auditoria. |

[Créditos e licenças](EscapeFaculdadeVR/CREDITOS.md) · [Roteiro de demonstração](EscapeFaculdadeVR/Docs/Production/ROTEIRO_DEMONSTRACAO.md)
