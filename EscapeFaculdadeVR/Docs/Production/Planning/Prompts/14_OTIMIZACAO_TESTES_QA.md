# PROMPT 14 — Otimização Mobile VR e quality gate completo

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Validar funcionamento e conforto, medir gargalos no aparelho-alvo e corrigir problemas reais antes da entrega.
### Execução
- Defina aparelho de teste, versão Android, visor e taxa de atualização; registrar em relatório. Use Unity Profiler/Frame Debugger/Android logs quando acessíveis. Meça frame time CPU/GPU, memória, draw calls, triângulos, texturas, áudio, carregamento e estabilidade térmica. Defina orçamento a partir das medições e capacidade do aparelho; não prometer 60/72/90 FPS sem teste. Busque manter frame time compatível com taxa do aparelho.
- Otimize por evidência: light baking, SRP Batcher/instancing quando compatíveis, redução de materiais/overdraw, atlas, mipmaps/compressão, LOD para objetos grandes, occlusion/frustum culling, colisores econômicos, transparência e luz dinâmica. Evite trocar qualidade facial (não existe modelo final) ou reduzir legibilidade. Compare antes/depois em mesmos pontos.
- Teste integral: inicialização estéreo, orientação, acionamento, menus, alcance, oclusão, teleportes, portas, todos os códigos, pistas, coleta distinta, terminal incompleto/completo, professor proxy, derrota, vitória, restart, ausência de referências faltantes, offline quando viável, áudio/legendas, opção reduzir flashes. Teste com novo usuário sem instruções externas, conforto e duração; não simule testes humanos.
- Verifique Android build, Console, logs, erros, warnings relevantes, assets magenta e referências serializadas. Revise privacidade (não incluir vídeos/fontes privadas), licenças, conteúdo do pacote e Git. Teste regressões após cada otimização.
### Gate
`TEST_MATRIX.md` com caso/resultado/evidência/ambiente, métricas antes/depois, bugs críticos corrigidos, registro de limitações. Sem dispositivo: marcar NÃO VALIDADO e entregar instruções para teste real; nunca marcar qualidade final garantida.
