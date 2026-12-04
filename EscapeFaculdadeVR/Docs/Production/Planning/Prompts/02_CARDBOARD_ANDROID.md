# PROMPT 02 — Infraestrutura Cardboard e primeiro APK

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Validar Android/Cardboard isoladamente, preservando a base OpenXR existente para eventual comparação. Leia Aula 06 integralmente e documentação oficial da versão instalada do plugin: https://developers.google.com/cardboard/develop/unity/quickstart.
### Execução
- Valide compatibilidade com o Editor local (histórico 6000.6.7f1, aula 6.3 LTS) e Android Build Support, SDK/NDK e OpenJDK. Use dependência Git oficial `https://github.com/googlevr/cardboard-xr-plugin.git` com revisão/tag compatível registrada, não escolha versão arbitrariamente. Não alterar versões do Unity sem justificativa e autorização.
- Em cópia/branch segura, configure Cardboard especificamente no Android; evite conflito entre loaders. Preserve outros perfis utilizáveis quando possível. Importe HelloCardboard e faça build de teste separado antes de alterar a cena própria. Confira rastreamento 3DoF, renderização estéreo, retículo e input de confirmação.
- Aplique as configurações da aula como baseline (ver guia), confirmando requisitos atuais: landscape, OpenGLES3, IL2CPP, ARM64, API mínima 26/target 35+, Activity, Input System, XR startup. Use Project Validation. Gradle: edite somente o necessário para o plugin instalado, preserve placeholders, evite dependências duplicadas, confirme AndroidX/Jetifier conforme necessário.
- Crie cópia `Escape_Cardboard_Prototype.unity` da cena de protótipo (nome adaptável ao projeto). Prepare Player/Main Camera/Tracked Pose Driver/CardboardReticlePointer conforme amostra. Evite duas câmeras/rigs ativos. Desative dependência de mãos, poke ou controladores na campanha Cardboard; preserve assets originais. Configure Scene List para build da cena correta, sem confundir com SampleScene.
- Teste no Editor e compile APK de smoke test; quando celular conectado/autorizado, instalar e testar pelo fluxo normal Unity/ADB. Verifique visor, orientação, alinhamento de olhos, botão/toque real e funcionamento de ajustes do visor.
### Gate
APK de teste existente, log de build, versão/plugin, configuração documentada. Não alegue sucesso no celular sem teste. Se incompatibilidade impedir build, preserve a base e documente alternativa suportada. Não avance para mapa final sem base XR operacional.
