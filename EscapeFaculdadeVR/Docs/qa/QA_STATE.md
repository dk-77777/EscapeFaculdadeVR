# Estado da auditoria

## RC2 · 15/12/2026

Reaplicação do Prompt Master V2, base local 32c0e4f. Três capturas de Cardboard motivaram as correções no corredor, na biblioteca e no escritório. Skills unity-game-testing, impeccable e caveman. Unity Test Framework e Profiler em lote, Blender 5.2.2 com bpy e conferência binária em Python. A cena continua sem perseguição. [Resultados](TEST_RESULTS.md) e [pendências](QA_AUDIT_REPORT.md).

## Reaplicação do Prompt Master V2 · 14 de dezembro de 2026

Base local `339ade7`, beta.7. Escopo da campanha em `Assets/_EscapeFaculdade/Scenes/Game.unity`, única cena ativa no build Android. O Editor usa o retículo da campanha. Não há Unity MCP conectado nem Android autorizado no ADB.

1. Linha de base PASS nos três testes de pausa, porta e rádio. A tentativa de reproduzir os balões incluiu 50 ciclos no laboratório. Duas novas regressões falharam antes da correção. Consulte [causas](BUG_TRACKER.md).
2. PASS 4/4 na rodada de efeitos, eventos atrasados, credenciais e sequências de pausa com semente 140726. Código em `Assets/Tests/PlayMode/CampaignPlayModeTests.cs`.
3. PASS 22/22 na suíte integral. Depois dela, a correção visual de QA-08 passou em 2/2 regressões e a atualização da busca por CampusSound passou em 2/2. Auditoria de cena e métricas em [relatório](QA_AUDIT_REPORT.md). Próxima verificação em Android com visor.

## Histórico anterior

Sessão iniciada em 11 de dezembro de 2026. Unity 6000.6.7f1, cena `Game.unity`, renderização URP e entrada por retículo. Android usa Google Cardboard. O Unity MCP não estava disponível nesta sessão. A execução usa Unity Test Framework e Unity batch, com capturas reais da cena em Play Mode.

## Mapa dos sistemas

| Sistema | Entrada e teste |
|---|---|
| Entrada e teleporte | `VRGazeInteractor`, `TeleportNetwork`, `VRTeleportPoint`. `VerticalSliceTests` cobre alcance, oclusão, erro e repetição. `CampusNavigationTests` percorre os ambientes. |
| Enigmas e progressão | `KeypadController`, `DoorController`, `GameManager` e alvos VR. `CampaignPlayModeTests` cobre portas, cartões distintos, terminal, vitória, derrota e reinício. |
| Menus e mensagens | `CampusMenus`, `ReticleFeedback`, `CampusMenusSetup` e mensagens legadas do retículo. `CampusMenusTests` cobre menu, controles, opções, pausa e reinício. |
| Ameaça, iluminação e som | `CampusProfessor`, `CampusLighting`, `CampusSound`. A suíte da campanha cobre alerta, captura, salas seguras, som e estados de luz. |
| Dispositivo | SDK Android e ADB disponíveis. O ADB não listou aparelho autorizado. Estéreo, sensor, acionamento físico, conforto e desempenho móvel ficam bloqueados até uma sessão em aparelho. |

## Rodadas

1. A linha de base da campanha passou em 12 testes. A confirmação de toque foi ajustada e passou em 13 testes, incluindo um toque repetido em outro quadro e dois toques em sequência. [Resultado](evidence/qa-toques-13.xml)
2. A regressão de 50 ciclos de pausa cobre a legenda ativa e o reinício, com conferência da contagem de controles e preservação do cartão e do nó atual. A primeira execução registra o comportamento anterior.
3. Os 15 testes da suíte final passaram. A validação incluiu 50 ciclos, pausa durante a abertura de uma porta e o caminho completo da campanha. [Matriz de resultados](TEST_RESULTS.md)
4. O APK final da beta.2 foi recompilado e teve manifesto e assinatura conferidos. A próxima rodada depende de um Android conectado e um visor compatível.
