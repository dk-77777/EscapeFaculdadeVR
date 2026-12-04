# PROMPT 06 — Modelagem 3D e prefabs de mobiliário

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Preencher o cenário com objetos coerentes com as gravações, sem aparência de primitives ou assets aleatórios.
### Execução
- Priorize objetos mais visíveis: bancadas brancas longas com pernas escuras, monitores pretos e suportes prateados, teclado, mouse, gabinetes/cabos simplificados, cadeiras azuis e giratórias pretas, ar-condicionado, quadro branco, projetor, luminárias. No refeitório: mesas brancas, cadeiras metálicas cinza, ventiladores de parede, vasos, venezianas. Adicione rodapés, placas genéricas e itens acadêmicos discretos. Use livros, armários e mesas coerentes para ambientes fictícios.
- Use Blender MCP/bpy para modelar variantes reutilizáveis com pivô na base, escala consistente, UV e materiais provisórios. Assets gratuitos externos só com licença registrada; converta apenas materiais importados para URP conforme Aula 07. Não copie cenas demonstrativas, câmeras ou luzes de pacotes. Evite inserir marcas sem autorização.
- Para objetos estáticos, colliders simplificados quando necessários; para props de puzzle, separar raiz, malha visual, collider e ponto de interação. Não colocar Rigidbody em cada móvel. Criar prefabs para variações, repetir módulos com pequenas diferenças de posicionamento evitando desordem. Reserve objetos interativos visíveis e alcançáveis.
- Use baixa complexidade de geometria, baking e compartilhamento de materiais; mantenha cabos, cadeiras e detalhes repetidos baratos. Verifique silhueta, proporção e legibilidade em headset. Estude ângulos de câmera semelhantes aos vídeos, não apenas renders isolados.
### Gate
Inventário de prefabs com origem, licença, dimensões aproximadas e triângulos; modelos editáveis; laboratório e corredor mobiliados, kit de refeitório pronto. Sem erros/magenta e sem quebrar navegação. Relatório de objetos faltantes com justificativa.
