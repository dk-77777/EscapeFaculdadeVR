# Prompt 10 — Iluminação e direção artística

Data: 2026-12-04. Estado: VALIDADO EDITOR. O bake e oito testes Play Mode foram concluídos.

O estado normal usa luminárias retangulares estáticas alinhadas ao forro. O efeito da luz em paredes, pisos e superfícies grandes usa lightmaps sem direcionalidade para economizar memória. Receptores pequenos e móveis ficam com probes. Dois probes de reflexão de 64 px cobrem corredor e refeitório. Vidro e detalhes muito finos ficam fora do bake por malha. As emissões de painéis e luminárias são herdadas do passe de materiais. A iluminação preserva a leitura da faculdade e dá contraste ao piso e ao mobiliário.

Suspense começa depois da coleta do primeiro cartão e reduz a luz geral mantendo a rota visível. Alerta aquece a luz guia perto da saída e já pode ser acionado pelo controlador de perseguição. O jogo preserva o controle da cabeça e do teleporte. A opção de conforto começa no modo reduzido, pode ser alternada no início pelo retículo e persiste localmente. Nenhum estado usa estroboscopia, pós-processamento de tela cheia, tremor ou blur. O script LightFlicker existente tem intervalos curtos, por isso não foi ligado aos estados do jogo.

## Arquivos e ferramentas

- CampusLighting.cs controla estados, transição e preferência. LightingProductionSetup.cs monta, assa, mede e captura. ProductionBaselineAudit.cs adiciona a auditoria da etapa.
- Game.unity inclui o rig em Lighting, probes, opção em UI e evento do primeiro cartão. A cena recebe configuração do bake e dados estáticos. Os prefabs de origem e as cenas antigas seguem como referência.
- Evidence/10_cost_*.json e as imagens por área registram a comparação. Testes ficam na suíte Play Mode da campanha e continuam usando as mesmas rotas e confirmações.
- Unity CLI 6000.6.7f1, Unity Test Framework, render Direct3D11, Unity Progressive Lightmapper, PowerShell, apply_patch e Git. Unity MCP segue indisponível. Não há malhas ou imagens produzidas por IA nesta etapa. [API oficial de Lightmapping](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Lightmapping.html)
- O perfil URP de desempenho permite uma luz adicional por objeto, em modo por vértice, com sombras adicionais desativadas. HDR continua desativado nesse perfil. No cenário, tanto a luz geral quanto a luz guia dinâmica mantêm sombras em tempo real desligadas.

## Método de medição

A medida do Editor é a mediana de sete renderizações de câmera a 1.024 × 576 com leitura de um pixel e duas passagens de aquecimento. A posição e o alvo da câmera são iguais antes, durante normal e em suspense. O tempo inclui submissão, sincronização e leitura de volta para a CPU. É um teste comparativo monoscópico do mesmo computador, não FPS de jogo, medida de GPU isolada ou garantia de conforto em aparelho. Também são registrados luzes em execução, luzes estáticas, probes, lightmaps e quantidade de renderers com lightmap.

| Medida no corredor | Antes | Normal | Suspense |
|---|---:|---:|---:|
| Mediana da renderização e leitura | 11,583 ms | 6,593 ms | 3,053 ms |
| Luzes em tempo real / com sombras | 1 / 1 | 2 / 0 | 2 / 0 |
| Lightmaps carregados no Editor | 0 | 3 | 3 |

Os tempos são amostras pontuais com a mesma câmera. A diferença entre os dois estados novos não foi isolada de ruído do Editor. A cena final usa 60 luzes baked, 48 pontos de probes de luz e dois probes de reflexão. Há dois lightmaps de 512 × 512 e um de 256 × 256 nas configurações de importação ativas. A auditoria registrou 7.396 objetos, uma câmera, 372 colliders e nenhum script, referência ou material inválido detectado.

O primeiro bake deixou forro e paredes muito escuros. Acrescentei preenchimento indireto estático alternado e um difusor emissivo próprio da cena principal. O segundo bake terminou, e as 14 capturas normal/suspense e a captura de alerta foram conferidas. Permanecem diferenças de reflexo e discretas junções entre módulos em relação ao piso filmado. A comparação com os vídeos fica em `EscapeFaculdadeVR_Referencias_20261204/analysis/10_iluminacao_privada.jpg`. Os dados baked foram salvos em `Assets/_EscapeFaculdade/Scenes/Game/`. Sem teste em Android ou novo APK nesta etapa.

O Unity carregou os lightmaps em Play Mode, confirmou a opção de conforto pelo retículo e aplicou alerta sem girar a câmera. A coleta do primeiro cartão entrou em suspense durante a campanha completa. A primeira versão do auxiliar de teste só reconheceu colliders diretamente no alvo, enquanto o painel tem o collider no filho. Corrigi a busca sem alterar o controle do jogo. A suíte final passou com oito testes e saída 0. [Resultado Play Mode](Evidence/10_playmode_results.xml)

Próxima etapa: Prompt 11, interface, narrativa e acessibilidade.
