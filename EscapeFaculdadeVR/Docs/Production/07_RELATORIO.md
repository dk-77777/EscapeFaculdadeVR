# Prompt 07 — Materiais e texturas URP

Data: 2026-12-04. Estado: VALIDADO EDITOR. A medição em smartphones e os reflexos do cenário final seguem pendentes.

Foram produzidos 19 mapas originais de 512 ou 1.024 pixels, gerados localmente com NumPy e Pillow. O piso ocre e o piso cinza recebem variação discreta de cor, normal e acabamento. A parede clara, o forro e o metal escovado usam mapas próprios. O restante da biblioteca cobre laminado, plásticos preto e azul, rodapé, papel, tecido, borracha, vidro, telas, faixa vermelha e piso tátil. Os materiais são aproximações da aparência registrada nos vídeos. A composição física do prédio permanece desconhecida.

Os mapas de cor são importados em sRGB e os mapas de normal no modo Normal Map. As máscaras lineares usam vermelho para metal, verde para oclusão e alfa para suavidade, calculada por `1 − roughness`. O canal de oclusão é discreto e a cor não incorpora iluminação. Plástico, paredes e pisos são dielétricos. Vidro usa transparência do URP sem sombra projetada, enquanto o collider da folha mantém o bloqueio. As telas têm emissão baixa. [Documentação oficial de mapas combinados do URP](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/shaders-in-universalrp-channel-packed-texture.html)

## Implementação e arquivos

- `Tools/Production/build_surface_textures.py` gera os mapas em `Assets/_EscapeFaculdade/Art/Environment/Textures/Surface`. A interpolação de ruído e as derivadas de relevo usam bordas periódicas. Nenhuma gravação entrou nos mapas.
- `SurfaceMaterialsSetup.cs` configura texturas, materiais, prefabs táteis e a amostra de piso cinza no piloto. Reutiliza os assets URP existentes do kit sem trocar GUIDs. Os novos materiais ficam em `Art/Environment/Materials/Surfaces`.
- `Game_ArtPilot.unity` recebe a amostra de piso cinza. Os materiais compartilhados já atendem às instâncias de arquitetura e mobiliário. O refeitório completo será integrado na etapa 08. A iluminação final é a etapa 10.
- `Evidence/07_texture_budget.json` contém a lista de mapas, resolução, hash, tamanho PNG e estimativa de memória. O inventário Unity e as capturas da etapa ficam na mesma pasta. A comparação privada de vídeos e capturas fica fora do Git.

## Orçamento preliminar

19 texturas somariam 12.932.824 bytes, cerca de 12,3 MiB, se todas estivessem residentes com toda a cadeia de mipmaps ETC2. O cálculo soma blocos 4 × 4 por nível e usa 8 bytes para ETC2 RGB e 16 para ETC2 RGBA. A configuração Android usa ETC2 diretamente e mantém mipmaps e texturas não legíveis pela CPU. Máscaras combinadas e mapas de grão compartilhados reduzem a quantidade de texturas. A maioria dos props usa somente mapa de cor. O número não inclui render targets, shaders, UI, cubemaps, outras texturas nem memória total de GPU. O APK final e aparelhos reais podem ter resultados diferentes.

O tiling parte dos UVs métricos da modelagem. Os módulos inteiros de piso de 3 m fecham ciclos de repetição. Módulos de borda escalados comprimem moderadamente o grão, o que foi avaliado nas capturas. A revisão de material usa a iluminação neutra do piloto. Reflexos do ambiente final e profiling em dispositivo são etapas posteriores.

## Ferramentas e testes

Python com NumPy e Pillow na geração e comparação, Unity 6000.6.7f1 CLI para importação, materiais, auditoria e captura, Unity Test Framework para regressão, Git e PowerShell. Unity MCP segue indisponível nesta sessão. Não foi preciso editar as malhas Blender nesta etapa. Não foram usadas texturas externas ou geração de imagem, pois os mapas exigem repetição e canais físicos controlados. As skills PDF e Documents já foram utilizadas na leitura das referências acadêmicas.

O Unity aprovou a configuração das 19 texturas e de 22 materiais, incluindo a verificação de que o raycast bate na folha fechada. A inspeção encontrou uma câmera e 198 colliders, sem scripts ausentes, referências quebradas ou materiais inválidos detectados. Cinco testes Play Mode passaram com saída 0, incluindo a rota de ida e volta nos 16 nós do piloto e as quatro regressões da vertical slice. Após essa suíte, ajustei somente os pixels dos mapas de cor de pisos e parede. O hash dos 19 mapas foi conferido após a geração. As capturas sob luz neutra mostram o efeito dos materiais e a leitura do painel através da cena. Evidências em [auditoria de materiais](Evidence/07_material_audit.json), [auditoria do piloto](Evidence/07_editor_audit.json) e [testes de Play Mode](Evidence/07_playmode_results.xml).

Na primeira comparação, o grão dos pisos ficou mais forte do que nos vídeos. Reduzi o contraste do ocre e do cinza, reduzi a variação da pintura clara e escureci levemente o cinza. O ajuste conservou geometria, importadores, colisores e configuração Android. O acabamento observado nos vídeos também depende dos reflexos das luminárias, que serão tratados na iluminação. A cena do refeitório ainda contém o mobiliário do graybox. O piso de amostra tem UV esticado pela geometria provisória e será substituído por módulos com UV métrico na integração.

O Unity reimportou os mapas ajustados e refez as capturas com saída 0. A revisão final manteve os resultados da auditoria, a faixa vermelha legível e a continuidade visual através do vidro. A comparação privada foi atualizada. Os logs completos estão no backup em unity-surfaces.log, unity-surfaces-tests.log e unity-surfaces-final-review.log. O Console mantém avisos do XR Management e da câmera de revisão no URP. O protótipo e o graybox foram preservados. Nenhum APK foi gerado nesta etapa.

Próxima etapa: Prompt 08, integração do mapa completo.
