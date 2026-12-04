# Kit arquitetônico — escala, pivôs e uso

Fontes originais geradas localmente em Blender 5.2.2 LTS, sem assets de terceiros ou mídia privada nos arquivos. Fonte editável na raiz Git: SourceArt/Environment/ArchitectureKit.blend; gerador determinístico: Tools/Production/build_architecture.py. O .blend fica fora de Assets para não exigir Blender na máquina que importa o projeto Unity. FBX são os assets de intercâmbio efetivamente importados.

## Inventário

| Módulo | Dimensão nominal aproximada | Uso |
|---|---|---|
| WallPlain_3m | 3 × 3,1 × 0,16 m | Parede clara e rodapés nos dois lados |
| WallWindow_3m | 3 × 3,1 m | Janela interna, peitoril, cabeçalho e perfis |
| WallDoor_1_4m | 1,6 × 3,1 m; vão 1,4 × 2,25 m | Portal com colisores separados nos jambos/lintel |
| DoorFrame_0_9m | 1,08 × 2,28 m | Batente claro da primeira porta |
| GlassDoorLeaf_0_9m | Folha 0,88 × 2,17 m | Vidro, faixa vermelha genérica, dobradiças e puxadores curvos |
| Floor_3m | 3 × 3 m; topo no zero | Piso ocre provisório |
| Ceiling_0_6m | 0,6 × 0,6 m | Forro em grid; peças de borda recortadas por escala |
| Ceiling_3m | 3 × 3 m | Conjunto de 25 painéis; opção de módulo maior |
| Luminaire_1_2m | 1,2 × 0,3 m | Carcaça, difusor e canais |
| Column_0_4m | 0,4 × 3,1 × 0,4 m | Coluna clara, base cinza |
| Skirting_3m | 3 × 0,12 m | Rodapé independente |
| Louver_3m | 3 × 1,8 m | Venezianas horizontais, para refeitório posterior |
| CoveredBeam_3m | 3 × 0,25 × 0,35 m | Circulação coberta posterior |
| TactileBars_0_6m | Repetição de 0,6 m | Três barras metálicas elevadas; sem collider fino redundante |
| TactileDots_0_6m | 0,6 × 0,6 m | Alerta em 36 pontos de oito lados |
| WindowExterior_3m | 3 × 1,8 m | Grade externa de esquadrias claras |
| UnitCalibration | 0,5 × 1 × 1,5 m | Apenas verificação de eixos, excluído dos prefabs de produção |

As medidas são decisões de produção, não medições da faculdade. Rodapés/puxadores podem exceder a espessura nominal da parede/folha. Inventário exato de triângulos, malhas, bounds importados, UV0/UV1 e colisores em Evidence/05_blender_kit.json e 05_unity_kit.json. São 17 módulos exportados, 16 prefabs reutilizáveis e nove materiais compartilhados URP.

## Contrato técnico

- Origem no centro inferior/plano de encaixe; folha da porta com origem na dobradiça esquerda inferior. Piso com superfície superior em Y=0; forro e luminárias com origem no plano de instalação. Não tratar todos os pivôs como centro de bounds.
- FBX exportado com unidade métrica e eixos -Z/Y; coordenadas da origem ajustadas e verificadas no Unity. Calibração assimétrica exige centro (0,25; 0,5; 0,75), tamanho (0,5; 1; 1,5) e tolerância de 1 mm. Falha impede a montagem.
- UV0 planar métrico, sem imagens externas; UV1 gerado pelo importador Unity. Escalas de preenchimento alteram proporções de UV e precisam de ajuste de tiling quando receberem mapas detalhados na etapa 07. Forro usa grid de 0,6 m e somente bordas cortadas; vãos mantêm colliders separados.
- Bevel discreto aplicado na origem, normais recalculadas e triângulos conferidos após importar. Partes unidas por material para reduzir renderers por módulo. Vidro em material transparente econômico, sem sombra projetada; collider da folha é independente da transparência.
- Prefabs em Assets/_EscapeFaculdade/Prefabs/Environment/Architecture. Meshes/FBX em Art/Environment/Architecture; materiais em Art/Environment/Materials. Reexportar substitui FBX, preservando seus metas/GUIDs. Não remover metas ou regenerar a cena inteira ao iterar.
- Modelos não contêm câmeras/luzes de pacotes importados. A câmera e luzes da biblioteca estão somente na fonte .blend/renderer de inspeção, não nos FBX.

## Piloto

Game_ArtPilot é cópia do graybox. Sala inicial, laboratório lateral e corredor receberam os módulos; painel, portas lógicas, eventos e rede de teleporte foram preservados. Os demais ambientes continuam graybox até integração da etapa 08. Bancadas são proxies claros até etapa 06. Não há personagem definitivo.

Planta é a da etapa 04. Janelas internas oferecem continuidade visual; o céu de fundo ainda é o do projeto, sem alegar reconstrução do exterior. Não foi copiada planta real ou sinalização sensível. Materiais são provisórios: microtextura, reflexos e iluminação de produção pertencem às etapas 07/10. Montagem por instâncias estáticas; custo real em dispositivo e agrupamento final serão tratados na etapa 14.

## Referências técnicas consultadas

- [Exportação FBX, API oficial Blender](https://docs.blender.org/api/dev/bpy.ops.export_scene.html): parâmetros de unidade, eixos e seleção. O comportamento foi conferido na versão instalada, não presumido a partir do nome do formato.
- Referência arquitetônica: três vídeos fornecidos, catálogo privado da etapa 04. Comparação lado a lado privada em EscapeFaculdadeVR_Referencias_20261204/analysis/05_comparacao_privada.jpg. As capturas públicas contêm somente geometria do jogo.
