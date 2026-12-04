# Prompt 03 — Vertical slice por olhar e confirmação

Data: 2026-12-04. Estado: VALIDADO EDITOR e APK atualizado gerado. Gate técnico da vertical slice atendido. Sensores, visor e conforto no dispositivo permanecem NÃO VALIDADOS.

## Implementação

- `VRGazeInteractor`: direção/origem da câmera; Api.IsTriggerPressed em Android, mouse somente em Editor; foco separado de confirmação, limite de um acionamento por quadro, alcance por alvo e camada Interactive.
- RaycastNonAlloc ordenado por distância, sem alocação da lista por quadro; bloqueio pelo primeiro collider sólido, incluindo paredes/vidro fora da camada Interactive. Volumes trigger sem interação não ocultam alvos. Buffer cheio falha de forma segura.
- `VRInteractable`, `VRKeypadTarget`, `VRKeycardTarget` e receivers de mensagens da amostra oficial. Seleção tem um único ponto de entrada; callbacks de retículo não executam gameplay. Materiais compartilham assets; foco usa MaterialPropertyBlock.
- `VRTeleportPoint`: destino independente à altura dos olhos, trava/porta necessária, piso, cápsula de espaço livre e linecast da rota; altera somente posição, preservando orientação. Marcadores de aproximação do painel, corredor e retorno.
- Reutilizados KeypadButton/KeypadController e eventos serializados; senha 4362, limpar, mensagem de erro e abertura da porta. Em DoorController foi acrescentada apenas propriedade pública de leitura IsOpen.
- Cartão de teste reutiliza KeycardCollectible/GameManager, com consumo idempotente. CardCounterText apresenta os valores do manager existente; não mantém pontuação paralela.
- Ajustes exclusivamente na cópia Cardboard; cenas originais, GUIDs e história preservados. Materiais de teste permanecem provisórios; sem art pass ou modelagem final.

## Arquivos

Relativos à raiz Unity:

- Novos `Assets/Scripts/VRInteractable.cs`, `VRGazeInteractor.cs`, `VRTeleportPoint.cs`, `VRKeypadTarget.cs`, `VRKeycardTarget.cs`, `VRPointerMessageReceiver.cs`, `CardCounterText.cs`, com metas gerados pelo Editor.
- Alterados `Assets/_EscapeFaculdade/Scripts/DoorController.cs` e `Assets/Scripts/KeycardCollectible.cs`; campos e métodos anteriores preservados. A nova opção de preservar receiver tem padrão falso e só foi ativada nos cartões Cardboard.
- Novo `Assets/_EscapeFaculdade/Editor/VerticalSliceSetup.cs`.
- Nova suíte Unity Test Framework em `Assets/Tests/PlayMode/`.
- Cena `Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity`, materiais de teste e relatórios/evidências.

## Problemas encontrados durante validação real

1. O asmdef inicial duplicava referências que TestAssemblies injeta nesta versão do Unity. Corrigido antes da execução da suíte.
2. Primeira execução Play Mode: quatro casos interrompidos porque CardboardReticlePointer envia mensagens OnPointerEnter/Exit/Click com receiver obrigatório. Adicionados receivers sem ação, mantendo seleção exclusivamente em VRGazeInteractor. XML inicial preservado.
3. Execução seguinte: três casos aprovados, um falhou com MissingReferenceException ao destruir o objeto ainda observado pelo retículo oficial. A tentativa com `destroyAfterCollect=false` evitou destruição, mas a nova execução demonstrou que desativar a raiz inteira também impede o receiver de OnPointerExit.
4. Adicionada opção explícita `preserveGazeReceiver` em KeycardCollectible: apenas malhas e colisores são desligados após coleta, a raiz receptora continua ativa até unload da cena. Padrão falso mantém comportamento legado; habilitada na cópia Cardboard. A proteção de coleta e o GameManager continuam sendo os originais. Sem patch no SDK externo. XMLs das falhas preservados.

Esses problemas não foram ocultados com LogAssert.ignoreFailingMessages ou por edição de resultados. A suíte foi executada novamente após correções.

## Testes planejados e realmente acionados

Quatro casos Play Mode do Unity Test Framework: foco/clique inválido/porta fechada; senha errada/limpar/correta/repetição; alcance/camada/obstáculo/trigger; fluxo completo com ocupação do destino, rota bloqueada, porta aberta, teleporte, coleta repetida, contador, retorno e reinício.

Resultado final efetivamente executado: quatro testes aprovados, zero falhas, Unity Test Framework encerrado com código 0. Evidência: Evidence/03_playmode_results.xml e 03_playmode.log. Casos anteriores com falha permanecem identificados separadamente; não usar seus nomes como resultado atual.

São testes no Editor com GameObjects, Physics, eventos e corrotinas reais. A confirmação é chamada pelo mesmo método público utilizado pelo input; isso não comprova botão físico ou sensores de smartphone. Capturas 03_door_open.png e 03_card_collected.png foram renderizadas durante Play Mode com Direct3D11 e inspecionadas: porta aberta, corredor acessível, cartão oculto e contador em 1/3. São capturas monoscópicas, sem certificação de conforto em headset.

Callbacks de retículo foram marcados Preserve para manter sua descoberta por SendMessage no IL2CPP. Nenhum erro foi suprimido no Test Framework. O APK atualizado foi gerado por BuildVerticalSlice, sem substituir o arquivo da etapa 02.

## Build verificado

`Builds/Android/EscapeFaculdadeVR-VerticalSlice.apk`, 95.570.490 bytes, SHA-256 `8246c7f4ea11686c330e70181fece0103337a602accedc999f695cd5ed9e1df2`. BuildResult Succeeded com zero erros e 351 avisos herdados; assinatura APK v2 verificada por apksigner. aapt e manifest/hash em Evidence/03_apk_*. Arquiteturas ARMv7 e ARM64, Android mínimo API 26 e target 36. Não é assinatura de release nem comprovação de execução física.

Project Validation da etapa 03: zero erros, um aviso da amostra Hands herdada. Cena inclui rig original inativo para comparação, uma câmera e um AudioListener ativos. As cenas BasicScene, SampleScene e PrototipoInicial continuam iguais ao commit baseline.

Auditoria estática no Editor: 400 objetos, nenhum script ausente, nenhum material inválido detectado; oito referências candidatas de UI permanecem no rig inativo herdado. A emissão dos três callbacks de receiver no C++ gerado por IL2CPP foi verificada em Evidence/03_il2cpp_receivers.txt. Isso verifica preservação no build, não execução em telefone.

Log completo do build: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/unity-slice-build.log`. BuildResult e tamanho real do APK em Evidence/03_build_result.json; não confundir reportTotalBytes (inclui saídas auxiliares) com apkBytes.

## Ferramentas e critérios

Unity CLI, Editor APIs, Unity Test Framework/NUnit, Git e PowerShell; referências técnicas das Aulas 08/09 já lidas com skills Documents/PDF. Nenhuma mídia privada importada ou asset pago utilizado. Qualidade funcional depende da suíte e do APK atualizados; qualidade arquitetônica final permanece nas etapas 04–08.

Critérios atendidos: confirmação separada de foco, oclusão e alcance, teleporte com espaço/rota seguros, código errado/correto/limpar, primeira porta, coleta idempotente, contador e reinício demonstrados em Play Mode; APK atual e evidências verificadas. Arte continua provisória nesta etapa.

Próxima etapa: Prompt 04, catálogo de referências e graybox do mapa fictício inspirado nos vídeos.
