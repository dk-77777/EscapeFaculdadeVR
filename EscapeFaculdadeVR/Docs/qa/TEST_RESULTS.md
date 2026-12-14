# Resultados de teste

## Professor nos interfones · 14 de dezembro de 2026

Na cena `Game`, o monitor mostra o personagem em estilo low poly com o indicador “AO VIVO” por até 12 segundos ou até abrir a porta. A arte estática ocupa a tela inteira. O professor aparece como silhueta durante a perseguição. Na vitória, a fala sai pelo interfone do hall.

Após a troca da arte, o teste da abertura passou novamente em Play Mode. As capturas da sala e do monitor abaixo são dessa rodada. [Teste da abertura](evidence/professor-monitor.xml)

| Evento | Arquivo em Audios - Gustavo | Evidência no Editor |
|---|---|---|
| Entrar na sala | `Professor_05_IntroPorta.wav.mp3` | [Sala](evidence/professor-sala.png) e [monitor](evidence/professor-monitor.png) |
| Voltar ao corredor com o cartão do laboratório | `Professor_14_Corredor.wav.mp3` | [Laboratório](evidence/professor-laboratorio.png) |
| Voltar ao corredor com o segundo cartão | `Professor_16_CorredorAviso.wav.mp3` | [Biblioteca](evidence/professor-biblioteca.png) |
| Confirmar a fuga | `Professor_12_CodigoCerto.wav.mp3` | [Vitória](evidence/professor-vitoria.png) |

As quatro falas foram convertidas para WAV mono a 22,05 kHz e niveladas. A fala final começa após o sinal de vitória. O teste de abertura acompanha a posição de reprodução ao pausar e retomar, a troca de legenda, a reentrada na sala, o teclado e o reinício. A rota completa testa os dois retornos ao corredor e a vitória com a caça desativada. O alerta interrompe a fala do corredor para dar prioridade ao aviso de perseguição. Um teste separado cobre [alerta, perseguição e captura](evidence/professor-alerta.png).

O Unity 6000.6.7f1 aprovou os 16 testes de Play Mode. O Editor registrou a indisponibilidade do runtime OpenXR no PC. A leitura em estéreo, a direção percebida das falas e o conforto no Cardboard aguardam um aparelho conectado via ADB. [Relatório do Unity](evidence/professor-interfones.xml)

## Histórico da beta.2

| Cenário | Estado antes da correção | Evidência |
|---|---|---|
| Linha de base da campanha | PASS, 12 testes de Play Mode | Logs locais da retomada |
| Toque repetido e dois toques distintos em sequência | PASS em Play Mode após a mudança | [Rodada inicial da beta.2](evidence/qa-toques-13.xml) |
| Pausa durante legenda, retomada | FAIL. A legenda retornava após retomar | [Reprodução](evidence/qa-pausa-antes.xml) |
| Pausar novamente no mesmo local | FAIL. O teclado interceptava a mira | [Reprodução](evidence/qa-pausa-depois.xml) |
| Reiniciar durante a pausa no laboratório | FAIL. O teclado interceptava a mira do botão Reiniciar | [Reprodução](evidence/qa-final.xml) |
| Suíte final após a correção | PASS. 15 aprovados, 0 falhas | [Resultado final](evidence/qa-validado.xml) |
| APK Android beta.2 | PASS no build, manifesto e assinatura v2. ARMv7 e ARM64, SDK mínimo 26 | [Build](../Production/Evidence/entrega-1.0.0-beta.2-build.json) · [Manifesto e SHA-256](../Production/Evidence/entrega-1.0.0-beta.2-apk.json) |
| 50 ciclos, legenda, áudio ambiente e reinício | PASS. Um controle compartilhado, total de objetos do painel estável, cartão e nó preservados até reiniciar | [Resultado final](evidence/qa-validado.xml) |
| Pausa com código parcial e porta animando | PASS. Dígitos preservados, interação bloqueada na pausa e abertura retomada | [Resultado final](evidence/qa-validado.xml) |
| Rotas alternativas, oclusão, limites de alcance, cartão repetido e tentativa de saída antecipada | PASS nos casos automatizados | [Resultado final](evidence/qa-validado.xml) |
| Sessão longa com ações aleatórias e medição de memória | NOT TESTED. O teste de estresse disponível usa uma sequência fixa de 50 ciclos | [Performance](PERFORMANCE_REPORT.md) |
| Acionamento físico, estéreo, sensores, áudio e conforto | BLOCKED. O ADB não detectou um aparelho pareado | ADB local |

Os testes miram os colisores e confirmam pelo ponto de entrada do retículo. O teste de identidade do toque fornece identificadores simulados ao mesmo método usado no Android. A execução de áudio no Editor verifica estados dos loops.
