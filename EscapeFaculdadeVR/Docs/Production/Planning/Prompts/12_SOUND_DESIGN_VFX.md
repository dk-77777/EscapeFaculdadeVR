# PROMPT 12 — Sound design, efeitos e feedback

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Criar imersão sonora e feedback sincronizado com eventos, sem depender de assets pagos.
### Execução
- Faça mapa sonoro por ambiente: ar-condicionado/ventilação, ruído elétrico, ambiente distante; laboratório, corredor, refeitório. Sons de portas, fechaduras, keypad, acerto/erro, gaveta, papel/livros, cartão, terminal, passos do proxy, aviso e vitória. Trilha leve de suspense e perseguição com transições. Não reutilize áudio identificável das gravações nem clone voz real. Use gravações próprias autorizadas, síntese local ou bibliotecas com licença adequada, registre procedência.
- Reuse AudioOneShot e eventos existentes; adicione mixer/categorias se necessário (master, música, ambiente, SFX, voz), spatial blend/atenuação para fontes 3D, volume persistente e prioridade de feedback. Não duplicar sons por clique nem sobrepor diálogos. Use loops sem cortes audíveis e fontes limitadas. Normalize níveis e evite picos/sustos excessivos.
- Conecte eventos do GameManager, puzzles, porta, cartão e perseguição; trate pause/restart/estado final. Sincronize passos com animação proxy quando disponível; se ainda não existir, preparar referências e validar na fase 13. Efeitos econômicos: emissão de leitor, cursor, breve interferência de monitor, partículas discretas quando justificadas. Sem flashes intensos ou câmera forçada.
- Comprima formatos apropriados, use mono para fontes 3D quando adequado, streaming para músicas longas se benéfico; medir CPU/memória e quantidade de fontes. Teste com fones e alto-falante do smartphone em níveis confortáveis.
### Gate
Tabela evento→som, assets licenciados e organizados, áudio sincronizado e opções de volume, relatório de testes e custo. Identifique sons provisórios. Não fazer upload externo nem usar músicas protegidas sem licença.
