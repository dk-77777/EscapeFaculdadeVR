# Economia de contexto durante a produção

O planejamento oficial e os critérios de aceite continuam no ZIP incorporado ao projeto. A revisão do ECC em 2026-12-04 selecionou práticas de trabalho que podem ser aplicadas com as ferramentas já em uso. Nenhum pacote, hook ou conector adicional foi instalado nessa avaliação.

- No início de cada etapa, abrir o prompt correspondente, o estado da produção e os arquivos afetados. Voltar às referências privadas quando a revisão depender delas.
- No fim da etapa, guardar o checkpoint Git, o resultado dos testes, um resumo da evidência e a dependência seguinte. Usar esse checkpoint como fronteira para resumir contexto. [ECC strategic-compact](https://github.com/affaan-m/ECC/tree/main/skills/strategic-compact)
- Agrupar leituras independentes. Rodar uma instância do Unity por projeto e evitar rebuild quando o teste funcional que já passou continua aplicável. Manter falhas e sua correção rastreáveis.
- Na etapa 14, medir alterações com a mesma cena, câmera, resolução, percurso e amostra. Comparar com o baseline e manter os testes de gameplay verdes. Separar resultados de Editor, build e headset. [ECC benchmark-optimization-loop](https://github.com/affaan-m/ECC/tree/main/skills/benchmark-optimization-loop)
- Medição de créditos depende dos dados do provedor. Dados de uso não são substituídos por estimativas de custo de outro cliente. [ECC context-budget](https://github.com/affaan-m/ECC/tree/main/skills/context-budget)

Impeccable segue útil na interface. As skills PDF e Documents serviram à leitura das fontes acadêmicas. Unity Test Framework, Unity CLI e Blender CLI continuam produzindo os resultados verificáveis. A instalação completa do ECC acrescentaria componentes redundantes neste fluxo. A análise não mediu economia em créditos.
