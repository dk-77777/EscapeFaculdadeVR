# Alterações de QA

## RC2 · 15/12/2026

[QA-09 a QA-13](BUG_TRACKER.md). Alterações em CampusActivities, CampusMenus e VRInteractable. A fonte campus13.py regenera Detalhes.blend e Campus.bytes. CampaignPlayModeTests verifica cores, pausa, dicas, mensagem do rádio e coleta. CampusNavigationTests confere o novo total de triângulos. O guia dos enigmas, o roteiro de demonstração e os arquivos de entrega acompanham a versão. Nenhuma mudança de planta, personagem ou rota.

## 1.0.0-beta.10

- Removida a instância de patrulha da cena Game e os quatro eventos que a controlavam. O professor da abertura e as falas gravadas permanecem. A coleta do primeiro cartão conserva a música de suspense e a indicação da biblioteca.
- O modelo 3D fica arquivado no projeto. O comando de arte verifica o próprio prefab sem exigir uma instância na cena da campanha.
- O teste de campanha usa a cena original da partida sem desabilitar a patrulha por código. Outra verificação espera no corredor depois da primeira coleta e testa a viagem de ida e volta ao hall.

## 1.0.0-beta.9

- O jogador continua olhando por três segundos. Cada chegada dá seis segundos de tolerância. Se o professor avistar o jogador ao fim desse prazo, ele se vira para o jogador e dá outro aviso de seis segundos antes de avançar. Um TP disponível em carregamento tem prioridade sobre a captura. Desviar a mira cancela essa proteção.
- As rondas alternam entre laboratório, biblioteca, sala do professor e refeitório, com desvios laterais de até 1,35 m. O professor patrulha a 0,76 m/s e persegue a 1,10 m/s. A visão exige linha livre a até 5,6 m. As salas seguem seguras. O hall fica fora da ronda. Com os três cartões, o jogador também pode usar o último trecho e o terminal sem iniciar outra perseguição.
- A lanterna segue a câmera. A penumbra e o apagão usam o mesmo passe transparente, com atenuação por distância e um feixe alternativo quando a profundidade está indisponível. A iluminação pré-calculada continua sob esse efeito. A sombra de contato aos pés do professor acompanha a direção da lanterna.
- O material do personagem 3D usa regiões de `ProfessorAbertura.png` para o rosto, pele, camisa e calça. O restante da cabeça conserva a textura do FBX. A malha, o esqueleto e a passada continuam os mesmos.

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
