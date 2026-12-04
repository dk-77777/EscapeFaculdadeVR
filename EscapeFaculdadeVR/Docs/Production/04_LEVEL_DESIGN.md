# Level design — planta conceitual

1 unidade Unity = 1 metro de gameplay. Todas as dimensões, conexões e posições são estimadas/inventadas, não medições da faculdade. Os vídeos orientam aparência e materiais. `Evidence/04_floorplan.png` e SVG são derivados do JSON exportado pela própria cena.

| Área | Dimensão estimada | Origem visual | Função |
|---|---|---|---|
| Sala inicial | 8 × 6 m | Laboratório filmado, adaptado | Enigma original 4362 abre a primeira porta |
| Corredor | 3 × 22,8 m | Corredor filmado; percurso inventado | Distribuição, retorno e futura patrulha |
| Laboratório | 9,6 × 7,2 m | Variação do laboratório filmado | Enigma/cartão 1 na etapa 09 |
| Biblioteca | 9,6 × 6,4 m | Fictícia | Enigma/cartão 2 na etapa 09 |
| Sala do professor | 7,2 × 6 m | Fictícia | Enigma/cartão 3 na etapa 09 |
| Refeitório | 12 × 6 m | Refeitório filmado, adaptado | Área lateral de ambientação, sem quinto enigma |
| Hall de saída | 6 × 4 m | Fictício | Terminal de três cartões e saída na etapa 09 |

Altura dos olhos: 1,6 m. Forro estimado: 3,1 m. Passagens laterais: 1,4 m; refeitório: 1,8 m; porta inicial herdada: aproximadamente 0,9 m. Aproximação por teleporte; sem locomoção contínua forçada. Mobiliário desta etapa é proxy e respeita os eixos de circulação. O professor é cápsula genérica, sem pessoa real e sem IA nesta etapa.

## Nós e dependências

`Evidence/04_campus_plan.json` contém coordenadas e 15 arestas bidirecionais. Cada destino tem olhos a 1,6 m, marcador ao chão, alcance máximo de 8 m e clearance de cápsula. O grafo limita destinos aos vizinhos do nó atual; linha de visão, obstáculos físicos e espaço livre são conferidos novamente na confirmação. A rotação não é alterada ao transportar o jogador. Marcadores escondem apenas renderers/colliders, mantendo receivers vivos para o retículo oficial.

| Aresta | Condição / linha de visão projetada |
|---|---|
| start ↔ painel | Livre, centro da sala inicial |
| painel ↔ entrada | Porta inicial aberta por 4362; passagem central |
| entrada ↔ lab_hub | Livre, eixo do corredor |
| lab_hub ↔ lab_entrada ↔ lab_puzzle | Vão oeste; eixo central entre bancadas |
| lab_hub ↔ biblioteca_hub | Livre, eixo do corredor |
| biblioteca_hub ↔ biblioteca_entrada ↔ biblioteca_puzzle | Vão leste; aproximação frontal |
| biblioteca_hub ↔ professor_hub | Livre, eixo do corredor |
| professor_hub ↔ professor_entrada ↔ professor_puzzle | Vão oeste; frente da mesa |
| professor_hub ↔ refeitorio_hub | Livre, eixo do corredor |
| refeitorio_hub ↔ refeitorio_entrada ↔ refeitorio_meio | Vão leste; corredor livre entre mesas |
| refeitorio_hub ↔ hall | Passagem de 3 m; sem nó externo nesta etapa |

A condição da porta inicial está no destino `entrada`; a passagem física continua bloqueada pelo collider fechado em ambos os sentidos. Não existe atalho direto para hall. A porta final permanece fechada: os três cartões amarelos e o terminal são apenas proxies, não concedem progresso. A implementação dos três enigmas/cartões e do terminal pertence à etapa 09. Todos os 16 nós e retornos foram incluídos no teste de navegação; o JSON de conectividade sozinho não substitui o teste de física.

## Referências e confiança

Catálogo privado: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Referencias_20261204/analysis/04_catalogo_privado.json`, 30 amostras existentes, com ambiente, objeto, material, proporção relativa, confiança e intervalo aproximado. Timestamps de amostragem não são PTS exatos. Moodboard privado: `04_moodboard_privado.jpg`, conferido visualmente. Nenhuma mídia acadêmica foi copiada para Assets/Git ou enviada a serviços externos.

Fatos visíveis: portas de vidro com perfil claro e faixa vermelha, puxador metálico curvo, piso tátil em barras/pontos, bancadas claras, monitores escuros, cadeiras azuis, forro modular e luminárias retangulares; corredor claro com rodapé cinza e janelas internas; refeitório com mesas claras, cadeiras metálicas, colunas, venezianas/janelas e ventiladores. Relações de escala são estimativas; topologia, biblioteca, sala do professor e saída são decisões de gameplay. Sem reprodução de sinalizações sensíveis ou identificação/modelagem das pessoas filmadas.

## Checklist

- Sete áreas presentes na cena de trabalho, com piso, teto, paredes, vãos e colisores.
- Cenas originais e vertical slice preservadas; nenhum art pass definitivo nesta etapa.
- Sala inicial conserva painel, senha e eventos existentes.
- Rotas de ida e volta previstas para todos os ambientes; sem quinto puzzle obrigatório.
- Proxies de cartões, terminal, mesas e antagonista identificados por nome.
- Aparência final, materiais, áudio, puzzles adicionais e IA dependem das etapas seguintes.
- Estéreo, sensores, conforto e desempenho em aparelhos continuam NÃO VALIDADOS.
