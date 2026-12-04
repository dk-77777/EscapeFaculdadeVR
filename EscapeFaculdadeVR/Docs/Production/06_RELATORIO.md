# Prompt 06 — Mobiliário e props

Data: 2026-12-04. Estado: VALIDADO EDITOR.

O piloto recebeu duas fileiras de bancadas com 12 estações no laboratório e quatro na sala inicial. A montagem usa tampo claro, pernas escuras, monitores sem marca com pedestal de metal, teclado, mouse, gabinetes, cabos, cadeiras azuis, quadro branco, ar-condicionado e projetor. Vasos e placas genéricas ocupam as laterais do corredor. A biblioteca de mobiliário também contém cadeira giratória, conjunto de refeitório com quatro cadeiras metálicas, ventilador, estante, livros, mesa, gaveteiro, papel e cartão. Luminárias, rodapés e venezianas são reutilizados do kit da etapa 05.

Os itens que servirão aos enigmas têm uma malha própria e um ponto de montagem para interação. O monitor, o teclado e o quadro do laboratório também têm nomes próprios na cena. Os colliders físicos são simplificados e ficam separados da malha, sem Rigidbody nos móveis. Pistas, recompensa e interações serão ligadas no Prompt 09. A representação provisória do primeiro cartão foi ocultada no piloto para evitar que parecesse parte do monitor. O graybox mantém o proxy original.

## Arquivos e evidências

- Fonte Blender editável em `SourceArt/Environment/FurnitureKit.blend` na raiz Git. Geradores locais em `Tools/Production/build_furniture.py` e `bpy_kit.py`.
- 25 FBX em `Assets/_EscapeFaculdade/Art/Environment/Furniture`, 26 prefabs em `Prefabs/Environment/Furniture` incluindo o conjunto de refeitório, dez materiais URP provisórios.
- `FurnitureSetup.cs` monta e revisa o piloto. `ProductionBaselineAudit.cs` registra a inspeção. `Game_ArtPilot.unity` recebe os móveis e preserva o painel, a porta, os eventos e a rede de teleporte. O Git guarda o checkpoint sem móveis em `ebb58a6`.
- `Evidence/06_blender_inventory.json` e `06_unity_inventory.json` registram cada item, dimensões importadas em metros, triângulos, colisores, UVs e materiais. A escala segue o FBX calibrado na etapa 05. São 16.330 triângulos no conjunto de 25 modelos, sem contar a duplicação de instâncias. A renderização de comparação do refeitório é uma montagem temporária no Editor. A integração permanente está na etapa 08.
- A comparação com os vídeos fica em `EscapeFaculdadeVR_Referencias_20261204/analysis/06_comparacao_privada.jpg`, fora do Git. As imagens da pasta Evidence mostram a geometria original no Blender e no Unity.

## Ferramentas e procedimentos

Blender 5.2.2 LTS via bpy e CLI para modelagem, UVs, FBX e render Cycles. Unity 6000.6.7f1 via CLI e Editor scripts para importação, prefabs, cena e captura. Unity Test Framework, Python/Pillow, PowerShell, apply_patch e Git completam a revisão. Unity MCP não consta entre as ferramentas da sessão. Blender MCP não se conectou no diagnóstico anterior, e a modelagem foi realizada em Blender local. O catálogo atual não traz uma skill genérica aplicável de mobiliário ou VR. As referências acadêmicas foram lidas com as skills PDF e Documents na etapa 01.

Peças produzidas no projeto a partir das referências observacionais fornecidas, com medidas aproximadas. Não foram incorporados modelos, texturas ou identidades visuais de terceiros. Ver [procedência](ASSET_LICENSES.md).

## Ajustes e limites

A comparação e a medição apontaram custo desnecessário nas bordas das teclas. O teclado passou de 8.208 para 1.008 triângulos, uma diferença de 7.200 por instância. Giramos as cadeiras em direção às mesas na montagem. Cadeiras giratórias pretas, estantes, livros, gaveteiros e kit completo do refeitório ficam disponíveis para a integração da etapa 08. Não foram acrescentados computadores com logotipos, adereços de marca ou aparência de pessoas reais.

Mapas PBR, iluminação e acabamento ficam nas etapas seguintes. As capturas são monoscópicas. Legibilidade em visor e desempenho em smartphones continuam pendentes de testes físicos, sem modelo de aparelho obrigatório.

## Validação

O Editor importou os 25 FBX com as contagens de triângulos conferidas e UV0/UV1 presentes. A auditoria do piloto encontrou 3.253 objetos, uma câmera e 198 colliders, sem scripts ausentes, referências quebradas ou materiais inválidos. A revisão visual incluiu laboratório, sala inicial, corredor, detalhe de bancada e a montagem temporária do refeitório. Os originais, a vertical slice e o graybox têm diff vazio.

Cinco testes Play Mode aprovados, zero falhas e saída 0. A suíte percorreu os 16 nós com retorno após a instalação dos móveis e executou as quatro regressões da vertical slice. Resultados em [06_playmode_results.xml](Evidence/06_playmode_results.xml) e logs de Blender/Unity no backup local. Nenhum APK foi gerado na etapa 06.

Próxima etapa: Prompt 07, biblioteca de texturas e materiais URP.
