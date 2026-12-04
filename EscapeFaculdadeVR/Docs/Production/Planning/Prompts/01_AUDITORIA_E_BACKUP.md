# PROMPT 01 — Auditoria técnica e preservação da base

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Mapear o projeto local e produzir uma baseline segura antes de qualquer migração. Não começar o mapa ou a modelagem.
### Execução
- Localize o repositório e a raiz Unity pela presença de `Assets`, `Packages`, `ProjectSettings`; leia AGENTS.md e os guias de Docs, inclusive DOCX se disponíveis. Registre git status, branch, último commit e mudanças locais. Preserve arquivos não rastreados do usuário; faça backup/checkpoint não destrutivo, sem vídeo privado em Git.
- Descubra Unity Hub, versão do Editor instalada, módulos Android, caminhos SDK/NDK/JDK, Blender, FFmpeg, MCPs e skills. Leia as quatro aulas incluídas. Não faça atualização automática.
- Inspecione manifest/lock, loaders por plataforma, XR settings, Player/Build Settings e perfis. Confirme se o Cardboard está ausente ou presente. Examine as cenas BasicScene, SampleScene e PrototipoInicial, os scripts próprios, eventos serializados, rig, portas, keypad e recursos de template. Verifique compilação e Console se houver Editor.
- Produza matriz existente/integrado/validado/pendente, com evidência de caminho ou resultado de teste. Identifique riscos de migração para Android 3DoF, referências faltantes, incompatibilidades e dependências. Não confunda OpenXR com Cardboard.
### Entrega e gate
`Docs/Production/STATUS.md`, `01_RELATORIO.md`, inventário de cenas/scripts/pacotes, plano de migração reversível, baseline de testes. Não alterar gameplay ou XR ainda. Se não puder abrir Editor, registrar o bloqueio e não afirmar compilação bem-sucedida. Próximo prompt somente com baseline e backup verificados.
