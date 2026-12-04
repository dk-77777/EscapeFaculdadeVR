# PROMPT 07 — Texturas, materiais URP e fidelidade visual

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Reproduzir a sensação dos materiais observados sem importar imagens com pessoas como texturas e sem depender de shaders pesados.
### Execução
- Crie biblioteca de materiais: piso ocre polido de laboratório/corredor, piso cinza polido do refeitório, parede clara lisa, forro modular, rodapé, laminado branco, plástico preto/azul, metal escovado, vidro, borracha, papel, tecido e telas emissivas. Piso tátil direcional/alerta e faixa vermelha genérica. Identificação do material exato é hipótese; ajuste visual por frames.
- Busque materiais gratuitos com licença comprovada (ex.: Poly Haven/ambientCG quando acessíveis) ou produza localmente texturas procedurais seamless. Sem downloads de procedência desconhecida. Registre licença. Não use frames completos como base color, não bake luz/reflexos da gravação na textura. Defina tiling coerente com escala.
- Configure URP Lit/Simple Lit conforme custo; Base Color em sRGB, normal map no importador correto, metallic/smoothness e AO quando necessários, converta roughness para smoothness corretamente. Não aplicar metallic em plástico/parede. Vidro com transparência/ordenação testadas; sem reflexos caros. Emission moderada. Atlas onde benéfico, compressão Android adequada e mipmaps. Começar com 512–1024 px para props, 1–2K para superfícies importantes; medir em dispositivo.
- Aplique materiais aos módulos e mobiliário, confira UV stretching, seams, texel density, reflexos e repetição. Compare ambiente neutro aos frames, ajustar cores e roughness. Não adicionar mofo, sangue ou destruição; aparência limpa e acadêmica.
### Gate
Material library reutilizável, texturas e licenças registradas, render de comparação e orçamento preliminar de memória/materiais. Sem magenta, UV quebrada ou reflexos exagerados. Testar vertical slice novamente.
