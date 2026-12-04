# PROMPT 10 — Iluminação, atmosfera e polimento visual

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Elevar o realismo sem descaracterizar a faculdade ou comprometer conforto/desempenho em smartphone.
### Execução
- Trabalhe primeiro com iluminação neutra de referência: luminárias retangulares, paredes claras, piso com brilho moderado, monitores e janelas coerentes. Use luzes estáticas/baked quando adequado, light probes para objetos dinâmicos, reflection probes econômicos. Verifique UV2 e vazamentos de luz. Evite espelhos reais e luz dinâmica por luminária.
- Crie estados normal, suspense e alerta/perseguição: normal limpo, suspense com luzes parcialmente reduzidas e pontos de luz guiando rota, alerta com iluminação de emergência moderada. Integre `LightFlicker` apenas se confortável, com opção desligar; evite estroboscopia, câmera tremendo, motion blur e cortes forçados. Nenhuma violência gráfica.
- Ajuste URP por plataforma, contraste, exposição e emissões com pós-processamento mínimo. Preserve legibilidade dos enigmas e marcadores. Faça renders de cada ambiente em estado normal e suspense e compare com referência. Corrija clipping, sombras ruins, transparências e materiais saturados.
- Verifique performance comparativa antes/depois em Editor e Android quando possível. Reduza luzes dinâmicas e efeitos antes de comprometer taxa de quadros. Documente configurações e estados, sem prometer desempenho não medido.
### Gate
Estados de iluminação funcionando sem ocultar pistas ou teleportes; screenshots neutros e de suspense, opção de conforto e relatório de custo. Arte fiel à referência dentro das limitações do aparelho.
