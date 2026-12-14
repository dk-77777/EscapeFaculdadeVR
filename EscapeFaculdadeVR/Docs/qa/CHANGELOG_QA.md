# Alterações de QA

## 1.0.0-beta.8

- QA-04. `GameManager`, `TeleportNetwork` e `KeypadController` rejeitam chamadas de campanha durante a suspensão. `CampusMenus` ignora comandos repetidos de pausa e retomada fora da página esperada.
- QA-05. `CampusSound` guarda os emissores de efeitos curtos da cena. A pausa interrompe os efeitos mecânicos, o teleporte e a batida agendada. O rádio e a abertura preservam o ponto da fala.
- QA-06. `CampusMenus` confirma o primeiro cartão por 2,6 segundos e indica a biblioteca. `VRGazeInteractor` evita escrever outra contagem permanente no objeto Status da campanha. O protótipo de toque mantém o contador próprio.
- QA-07. `Game.unity` mostra DEL nos controles e nos quatro painéis. A identificação interna Button_LIM foi mantida para preservar os vínculos do Inspector.
- QA-08. `CampaignOutcomePanel` desativa a placa de confirmação ao apresentar o resultado. A referência é serializada em `Game.unity` e também atribuída por `CampaignSetup`.
- `CampaignPlayModeTests` cobre eventos atrasados, remoção de avisos, comandos rápidos com semente fixa e percurso com a patrulha ativa.

## Histórico

- Confirmação Cardboard por identidade do toque em `VRGazeInteractor`.
- Limpeza de legenda e de feedback nas transições de `CampusMenus`.
- Posição de pausa preservada na retomada e linha de visão verificada no reposicionamento.
- Casos de regressão para sequência rápida de dígitos, 50 ciclos de pausa, reinício durante a pausa e animação interrompida.
- Relatórios de entrega identificados pela versão do APK.
