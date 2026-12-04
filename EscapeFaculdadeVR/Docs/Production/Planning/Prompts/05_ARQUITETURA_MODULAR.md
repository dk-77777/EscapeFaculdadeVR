# PROMPT 05 — Kit arquitetônico e primeiro environment art pass

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Construir a linguagem arquitetônica da faculdade a partir dos vídeos, inicialmente laboratório e trecho de corredor.
### Execução
- Use Blender MCP ou bpy/CLI para criar kit modular editável: parede lisa clara, módulos de janela interna e externa quadriculada, vãos, porta de vidro com batente e puxador, faixa vermelha genérica, rodapés cinza, piso, teto modular, luminárias, colunas, venezianas e módulos de circulação coberta. Piso tátil deve ter silhueta e repetição coerentes com frames, com geometria econômica ou normal map. Não reproduzir detalhes de segurança real.
- Defina grid modular consistente, escala realista aproximada, pivôs encaixáveis, normais e UVs coerentes; use bevels discretos onde perceptíveis, não cubos crus. Vidros com transparência econômica e colliders separados; maçanetas sem interseções. Portas com pivô de dobradiça separado. Use geometria real para silhuetas importantes; não esconder defeitos com luz dramática.
- Exporte FBX ou formato comprovadamente compatível, com escala/orientação validadas. Organize fontes editáveis e prefabs em `Assets/_EscapeFaculdade/Art/Environment` e `Prefabs/Environment` (adaptar convenção existente). Materiais provisórios URP. Preserve GUIDs e não importe `.blend` dependente de máquina sem estratégia de exportação.
- Monte primeiro laboratório e corredor usando módulos, com janelas mostrando continuidade visual. Não alterar progressão ou referências do puzzle. Compare screenshots em ângulos aproximados às gravações; cheque reflexos, espessuras, junções e ausência de buracos. Use instâncias e colliders simples.
### Gate
Kit reutilizável, fontes editáveis, prefabs montados e ambiente piloto reconhecível. Render neutro e comparação lado a lado com frames mantida privada; relatório de escala, triângulos e correções. Nenhum personagem final nesta etapa.
