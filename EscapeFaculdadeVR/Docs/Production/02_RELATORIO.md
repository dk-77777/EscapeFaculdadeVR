# Prompt 02 — Android/Cardboard

Data: 2026-12-04. Resultado: VALIDADO EDITOR no escopo de infraestrutura e APK real gerado. As três cenas originais permanecem preservadas. Sensores, estéreo e conforto no aparelho NÃO VALIDADOS.

## Implementação efetivamente executada

- SDK/NDK/OpenJDK inicialmente ausentes. Instalados com CLI oficial do Unity Hub para 6000.6.7f1, com dependências. O Hub terminou com `All Tasks Completed Successfully`; nenhuma troca de versão do Editor.
- Java Temurin 17.0.18+8, NDK r27c 27.2.12479018, SDK plataformas 34/36/37.0; ADB executou e retornou nenhum dispositivo conectado.
- Cardboard v1.36.0, tag oficial confirmada no remoto como commit `7fb2c0e438d2ef686f51cd59b53da16cc07b1b68`. Manifest e lock atualizados pelo UPM. Removida somente a ferramenta experimental Pipeline após diagnóstico descrito abaixo; demais pacotes preservados.
- HelloCardboard importado por Sample.Import; Treasure em Interactive e retículo com a mesma máscara. Utilitário Configure compilou e executou com retorno 0.
- Android: apenas loader Google.XR.Cardboard.XRLoader; inicialização automática, landscape left, optimized frame pacing desativado, OpenGLES3, IL2CPP, ARM64, min API 26, target API 36, Activity, Internet Require, identificador `com.escapefaculdadevr.prototype`. Input System New já estava habilitado e foi preservado.
- OpenXR de Standalone mantido. Unity migrou a serialização do asset XR ao salvá-lo (`m_Manager`/`m_SettingsPerBuildTarget`); isso não representa troca do loader Standalone.
- Templates Gradle copiados do Editor local; preservados `**DEPS**` e demais placeholders. Dependências e AndroidX/Jetifier conforme guia oficial. Licença do plugin conservada.
- BuildSmoke invocado em Android para compilar exclusivamente HelloCardboard, como APK Development separado da campanha.

## Arquivos criados/modificados

`Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/ProjectSettings.asset`, `ProjectSettings/TagManager.asset`, `Assets/XR/XRGeneralSettingsPerBuildTarget.asset`, novo loader e `.meta`, `Assets/Plugins/Android/` e `.meta`, amostra oficial em `Assets/Samples/Google Cardboard XR Plugin for Unity/1.36.0/Hello Cardboard/`, `Assets/_EscapeFaculdade/Editor/CardboardAndroidSetup.cs` e `.meta`, relatórios/evidências e ASSET_LICENSES.md.

## Validação e limites

Configuração importou/compilou no Editor. Resultados reais em Evidence/02_build_result.json e 02_prototype_build_result.json; logs completos no backup privado `unity-cardboard-build.log` e `unity-cardboard-prototype-build.log`. Sem aparelho conectado, não há teste de estéreo, sensores, visor, toque ou conforto. Nenhum teste de campanha ou performance Android aprovado.

HelloCardboard é somente amostra técnica; não será usado como mapa definitivo. Não houve alteração de BasicScene, SampleScene ou PrototipoInicial.

## Ferramentas e fontes

Unity CLI/Editor APIs, UPM, Unity Hub CLI, Git, PowerShell, ADB e consulta à documentação oficial. As skills PDF/Documents já foram aplicadas às referências acadêmicas; nenhuma skill de modelagem ou UI é necessária nesta configuração técnica.

- [Quickstart oficial](https://developers.google.com/cardboard/develop/unity/quickstart)
- [Release v1.36.0](https://github.com/googlevr/cardboard-xr-plugin/releases/tag/v1.36.0)
- [Manifest da versão](https://github.com/googlevr/cardboard-xr-plugin/blob/v1.36.0/package.json)

O manifest do plugin declara Unity 6000.0.58f2 como mínimo; o quickstart informa 6000.0.23f1+. Foi mantido o Editor existente 6000.6.7f1; números mínimos não substituem teste real.

## Primeiro APK e correções posteriores

HelloCardboard ARM64: BuildResult Succeeded, APK real com 55.936.397 bytes, SHA-256 `cc19ecc418e07f8b5237fae1a60b078443b4a60c042f04e12f94ea5ecbfdf4cf`. Inspeção por aapt confirmou package identifier, min SDK 26, target 36 e arm64-v8a. `BuildReport.totalSize` inclui outros arquivos de saída e não corresponde ao tamanho do APK.

O relatório da amostra contém 1 erro e 360 avisos; não é build limpo. A exceção veio do pacote experimental com.unity.pipeline ao consultar StandaloneBuildSubtarget durante build Android. Diagnosticada e removida a dependência opcional sem referências de gameplay encontradas; URP preservado. Ver DECISOES.md para reversão. O novo build confirmará a correção.

Após o primeiro APK, criada `Assets/_EscapeFaculdade/Scenes/Escape_Cardboard_Prototype.unity` como cópia real. Rig original mantido inativo dentro da cópia, Player completo da amostra inserido, botões XRI desativados para evitar entrada concorrente. Eventos e scripts do keypad preservados; interação Cardboard do keypad pertence ao Prompt 03. Scene List aponta somente para a cópia. Project Validation efetivamente executada: zero erros, um aviso global da amostra Hands Interaction Demo. Uma câmera e um AudioListener ativos; Cardboard no Android, OpenXR em Standalone.

Conforme orientação posterior do usuário, objetivo é compatibilidade ampla sem smartphone específico. Confirmadas libs ARMv7/ARM64 no AAR; cópia configurada para ambas. Ausência de dispositivo não bloqueia trabalho validável por Editor/build, mas sensores, estéreo e conforto permanecem NÃO VALIDADOS.

## Resultado verificado do protótipo

- `Builds/Android/EscapeFaculdadeVR-Cardboard-prototype.apk`: 95.570.602 bytes, SHA-256 `0eae767f0b1b3a5620ab8b91c08b0279353dbf11e39fad4878f9cd8881fa405e`.
- BuildResult Succeeded, zero erros, 351 avisos. O erro de callback experimental desapareceu. Avisos de shaders/pacotes herdados continuam registrados; não chamar o build de completamente sem avisos.
- aapt confirmou min API 26, target API 36 e código nativo `arm64-v8a` + `armeabi-v7a`; resultado em Evidence/02_apk_badging.txt. APK Development, sem assinatura de release fornecida pelo usuário.
- Log completo local: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/unity-cardboard-prototype-build.log`, SHA-256 `6bd03d55bf1bbaad8c6946d8212da7512314ffcada6e36a5b93c5b46e2978433`.
- Auditoria visual efetivamente executada com Direct3D11 e retorno 0; Evidence/02_prototype_baseline.png inspecionado. Graybox preservado, sem materiais magenta detectados. Não é arte final nem captura estereoscópica.
- Cópia com 389 objetos, duas câmeras totais (uma no rig inativo), exatamente uma ativa, nenhum script ausente e zero materiais inválidos detectados. As oito referências candidatas de UI persistem no rig antigo inativo e foram preservadas para comparação.
- Unity salvou campos de serialização atuais e caches de variantes nos assets URP/GraphicsSettings; configurações de render herdadas e GUIDs mantidos, sem atualização de versão do URP/Editor. A ativação incidental de UnityConnect foi revertida ao valor original desativado.

Gate técnico do Prompt 02 atendido: plugin fixado, amostra e cópia reais, APK/log/hash, configuração e validação verificáveis. Próxima etapa: Prompt 03, implementar e testar interação, teleporte, keypad e cartão no Editor; teste físico continua pendente.
