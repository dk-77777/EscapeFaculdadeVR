# Prompt 09 — Enigmas, cartões e fuga

Data: 2026-12-04. Estado: VALIDADO EDITOR. Sete testes Play Mode aprovados.

A cena principal liga quatro enigmas, três cartões identificados e a saída. A interação usa o retículo e a mesma confirmação das etapas anteriores. Os teclados mantêm as funções de limpar e confirmar. A abertura de uma gaveta revela o cartão correspondente. A coleta esconde o visual e o collider sem destruir o receptor do retículo.

| Área | Pistas dentro do jogo | Solução e resultado |
|---|---|---|
| Sala inicial | Quatro operações do quadro, de cima para baixo | 4362 abre a porta inicial |
| Laboratório | Monitor, post-it, quadro e marca sob o teclado. O teclado pode ser erguido por confirmação | 8217 abre a gaveta do cartão LAB |
| Biblioteca | Livros numerados e sequência escrita Java, Redes, Banco de Dados, IA | 7529, após coletar LAB, libera BIB |
| Sala do professor | Nota combina o dia 4 com o caderno de revisão 03 | 403, após coletar BIB, abre o arquivo Plano_Anti_IA_FINAL_v7. O arquivo indica a gaveta 03, que libera PROF |
| Saída | O terminal mostra o total de cartões | Com LAB, BIB e PROF, o terminal abre a porta. Confirmar a placa no pátio encerra a partida |

A senha 403 é uma decisão de implementação deste prompt. A nota especifica a concatenação e os dois dígitos do caderno. O arquivo mantém a localização do cartão mestre como revelação após o código. A saída exige a confirmação depois da abertura, para evitar vitória por tocar no terminal ou por chegar cedo ao hall. A derrota chama o mesmo GameManager e apresenta uma ação de reinício. A perseguição do professor continua reservada à etapa 13.

## Arquivos

- Game.unity recebeu as ligações, pistas, painéis, gavetas, cartões, terminal e painel de resultado.
- GameManager, KeycardCollectible, VRKeycardTarget, VRInteractable e KeypadController preservam as APIs anteriores. A cena antiga mantém a coleta sem ID. A campanha valida três IDs e trava interações depois de vitória ou derrota, deixando o reinício disponível.
- VRActionTarget.cs adapta ações à confirmação. CampaignOutcomePanel.cs posiciona o painel de resultado no cenário sem girar a câmera. CampaignSetup.cs configura a cena. ProductionBaselineAudit.cs executa sua auditoria.
- CampaignPlayModeTests.cs cobre campanha, erro, ordem, coleta repetida, terminal incompleto, vitória, derrota e reinício. CampusNavigationTests seleciona o keypad original por nome, pois a cena agora tem quatro painéis.
- Tools/Production/build_placeholder_tones.py gera três tons originais mono. Os WAVs da pasta Audio/Prototype são feedback temporário de erro, abertura e coleta. O tratamento de áudio completo fica na etapa 12.

## Ferramentas e validação

Unity CLI 6000.6.7f1, Unity Test Framework, physics raycasts, render Direct3D11, PowerShell, apply_patch, Git e Python para os tons. As fontes de história e de enigmas foram os documentos já presentes no repositório e o prompt oficial. Unity MCP segue indisponível. A etapa não exigiu Blender, textos acadêmicos novos ou skills de design de interface.

A auditoria final compilou e verificou 7.326 objetos, uma câmera e 371 colliders, sem scripts ausentes, referências quebradas ou materiais inválidos detectados. Cada painel e o terminal exibem o resultado local. A auditoria, as capturas e o XML da suíte ficam em Evidence/09_*. Os logs completos ficam no backup local.

No primeiro teste, o painel do laboratório interceptou o raio antes do cartão. Reposicionei as duas gavetas para separar as linhas de visão do painel e da recompensa. A captura também mostrou pistas pequenas demais. Ajustei a escala dos textos em unidades do mundo e o apoio da nota na bancada. A execução anterior aos avisos locais concluiu a campanha, a derrota e o reinício com sete testes aprovados. A rodada final também verifica a mensagem de cartão anterior na biblioteca e a recusa do terminal incompleto.

A rodada final aprovou sete testes e zero falhas. O fluxo completo foi executado por raycast e o mesmo método de confirmação usado pelo jogo, incluindo senhas incorretas, bloqueio da biblioteca sem LAB, rejeição de cartão duplicado, terminal com dois cartões, abertura com três e confirmação de saída. A derrota e o reinício foram acionados e verificados no Unity. As capturas do laboratório, biblioteca, arquivo, porta aberta e vitória foram inspecionadas. O estado de derrota foi acionado pelo teste, pois a IA ainda não foi integrada. A versão desta etapa não foi instalada em smartphone. [Resultados finais](Evidence/09_playmode_results.xml)

Próxima etapa: Prompt 10, iluminação e direção artística.
