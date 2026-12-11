# Resultados de teste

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
