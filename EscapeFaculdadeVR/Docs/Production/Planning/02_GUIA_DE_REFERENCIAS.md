# Guia das fontes e decisões

## Aulas — prioridade técnica
| Arquivo | Trechos relevantes | Uso |
|---|---|---|
| Aula 06 — Google Cardboard XR Plugin.pdf | pp. 6–16: plugin, HelloCardboard, layer, Android e Gradle | VR estereoscópica, sensores, retículo, build Android |
| Aula 07 — AR Foundation e Google ARCore XR Plugin (1).pdf | pp. 12–16: importação de luminária, conversão URP, pivô, prefab, collider | Somente técnicas reutilizáveis de assets, materiais, prefabs; não importar AR Session/ARCore/AR Transformer para o Escape |
| Aula 08 — Teleporte e Coleta por Reticulo em RV.docx | pp. 3–14: 3DoF, destinos, VRTeleportPoint, VRGazeInteractor, Layer Interactive; restante: coleta e testes | Olhar + confirmação, teleporte, coleta sem duplicidade |
| Aula 09 — Interação com Objetos e Disparo de Projéteis em RV.docx | pp. 3–4: estados; pp. 10–15: VRGazeInteractor, texto 3D, objeto filho da câmera, bloqueio de cliques | Estado contextual, feedback e conclusão. A arma de brinquedo do exercício não é requisito do nosso jogo; não incluir combate ou arma. |

Configuração usada na Aula 06: Unity 6.3 LTS ou compatível; Cardboard 1.36.0 validado no ambiente didático; Android, OpenGLES3, landscape left, min API 26, target API 35+, IL2CPP, ARM64, Internet Access Require, Input System (New), Activity, XR inicializado ao iniciar e optimized frame pacing desativado. Gradle: consultar a aula e documentação oficial da versão em uso (preservar `**DEPS**`, não duplicar dependências). Esses são valores de referência, não garantias para Unity 6000.6.7f1. Validar e documentar divergências.

## Vídeos reais (observações dos frames)
Os arquivos foram conferidos localmente. Duração total aproximada 30,4 s. São gravações parciais, com rotação de apresentação; respeitar orientação do vídeo ao extrair quadros. Não usar as pessoas das imagens como referência de personagens. Os tempos abaixo são pontos úteis de amostragem, não medições arquitetônicas.

| Vídeo (final do nome) | Duração | Intervalos e elementos observados |
|---|---:|---|
| 21.21.48.mp4 | 12,33 s | 0–2 s: porta de vidro, puxador metálico, faixa vermelha, piso tátil; 2–6 s: janelas internas, monitores pretos e suportes prateados, bancadas brancas, cadeiras azuis, ar-condicionado e forro; 6–11 s: janela externa quadriculada, bandeira, quadro branco, piso ocre brilhante, cadeiras pretas e bancada. |
| 21.21.50.mp4 | 4,33 s | 0–2 s: corredor comprido, paredes claras, rodapé cinza, linhas de piso tátil metálico escuro, forro em módulos, luminárias; 2–4 s: janelas internas e conexão visual com laboratório, faixa vermelha e porta de vidro. |
| 21.21.55.mp4 | 13,73 s | 0–2 s: área de circulação coberta, plantas, portas de vidro, faixa tátil; 2–6 s: refeitório, mesas brancas, cadeiras metálicas cinza, piso cinza polido, colunas; 6–13 s: janelas com lâminas horizontais, ventiladores de parede, luminárias retangulares, fileiras de mesas e piso tátil. |

## Direção de arte (estimativa, não amostragem calibrada)
- Paredes claras/bege #E4DFD2; piso ocre #BC946B; piso cinza #A5A5A1; laminado branco #F2F0E9; detalhes vermelhos #CE2028; cadeiras azuis #1658A6; computadores #303235; metal #B8BDBF. Ajustar pela iluminação e balanço de branco dos frames. Não inferir tipo exato de piso, tamanho ou marca por cor.
- Assinatura visual: faixas táteis longitudinais, vidro com esquadria clara e faixa vermelha, janelas voltadas ao corredor, forro modular, monitores pretos repetidos sobre bancadas brancas e refeitório organizado. Luz neutra/familiar primeiro; suspense depois. Elementos sem referência (biblioteca, sala fictícia do professor, saída) recebem design coerente, explicitamente inventado para o jogo.
- Não há levantamento completo da planta ou medidas. Usar módulos estimados e escalas humanas; representar um mapa fictício inspirado na arquitetura, não copiar planta exata, acessos restritos ou sistemas de segurança reais. Não presumir que refeitório se conecta diretamente ao corredor gravado.

## Baseline do GitHub (observação anterior; reconferir localmente)
Repositório: https://github.com/dk-77777/EscapeFaculdadeVR (branch main). Unity 6000.6.7f1; URP 17.6.0, XR Interaction Toolkit 3.6.1, OpenXR 1.18.0; pacote Cardboard não identificado no manifest consultado. `Assets/_EscapeFaculdade/Scenes/PrototipoInicial.unity` contém sala de 8×6 m, corredor de 10 m, keypad 4362 e porta; `SampleScene.unity` estava habilitada no EditorBuildSettings. Não há prova de Play Mode/Android funcionando. Preserve a cena inicial; adapte uma cópia. `Assets/Scripts/` contém GameManager, KeycardCollectible, ExitTerminal, ProfessorChaseSimple, SequencePuzzle, SequenceButton, ObjectiveText, LightFlicker, AudioOneShot, DelayedEvent, LookAtPlayer, OneShotEventTrigger, SlidingObjectController e WaypointMover; `_EscapeFaculdade/Scripts/` contém DoorController, KeypadButton e KeypadController. O script de perseguição move diretamente ao alvo, podendo ignorar obstáculos. Verificar versões atuais e referências no Inspector antes de modificar.

## Gameplay original (Docs/PUZZLES.md e DIALOGOS_E_EVENTOS.md)
1. Sala inicial: operações 2+2, 5−2, 3×2, 8÷4 → 4362; abre primeira porta.
2. Laboratório: pistas monitor 8, post-it 2, quadro 1, teclado 7 → 8217; cartão 1.
3. Biblioteca: Java 7, Redes 5, Banco de Dados 2, IA 9 na ordem indicada → 7529; cartão 2.
4. Sala fictícia do professor: senha derivada de pista interna (a documentação não fixa valor); arquivo `Plano_Anti_IA_FINAL_v7` indica gaveta 03; cartão 3.
5. Terminal final exige três cartões; fuga e vitória. Mensagens planejadas incluem “Você não deveria estar aqui”, “Eu sei onde vocês estão” e a piada final “O trabalho ainda é pra dia 4”. Usar professor fictício/proxy e falas sem imitar pessoa real. Toda resposta deve ser dedutível dentro do jogo.

## Escopo da vertical slice
Sala inicial inspirada no laboratório dos vídeos + trecho de corredor, com primeira porta, teleporte, retículo, coleta de teste, visual fiel e APK validado. O laboratório do puzzle 2 pode ser outro ambiente coerente, sem duplicar a mesma sala como se fosse um levantamento real. Refeitório é expansão inspirada no vídeo, não um quinto puzzle obrigatório. Modelagem do personagem final adiada.
