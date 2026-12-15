# Procedência de assets e dependências adicionadas

| Recurso | Autor / fonte | Versão e licença | Alterações |
|---|---|---|---|
| Google Cardboard XR Plugin for Unity e HelloCardboard | Google LLC, https://github.com/googlevr/cardboard-xr-plugin | v1.36.0, commit 7fb2c0e438d2ef686f51cd59b53da16cc07b1b68; Apache-2.0, texto em Licenses/Cardboard_LICENSE.md | Pacote por UPM com tag fixa. Amostra importada para smoke test; layer Interactive e máscara do retículo configuradas. Original do pacote permanece no cache UPM. |
| Gradle templates | Unity Editor 6000.6.7f1, instalação existente | Templates de build da ferramenta; dependências conforme guia oficial Cardboard | Cópia dos templates do Editor, preservando placeholders; quatro dependências e AndroidX/Jetifier adicionados para Cardboard |
| Vídeos e aulas acadêmicas | Material fornecido pelo usuário | Referência privada; sem autorização de redistribuição | Não importados em Assets/Git. Frames e textos extraídos mantidos fora do repositório. |
| Kit arquitetônico, fonte Blender, FBX, prefabs e render neutro | Autoria original deste projeto, gerada localmente com bpy | Sem assets externos incorporados; não altera a licença geral do repositório | 17 módulos, incluindo calibração; referências privadas usadas apenas para análise visual. Sem marcas ou pessoas copiadas. Gerador em Tools/Production/build_architecture.py; fonte fora de Assets em SourceArt/Environment/ArchitectureKit.blend. |
| Mobiliário, fonte Blender, FBX, prefabs e capturas | Autoria original deste projeto, gerada localmente com bpy | Geometria original sob a licença geral do repositório | 25 modelos e 26 prefabs. Referências privadas consultadas para silhueta, proporção e paleta. Fonte SourceArt/Environment/FurnitureKit.blend. |
| Mapas PBR e materiais da etapa 07 | Autoria original, gerada localmente pelo script Tools/Production/build_surface_textures.py | Mapas originais sob a licença geral do repositório | 19 mapas de ruído periódico e relevo, sem uso de pixels das referências. Paleta e grau de acabamento interpretados a partir dos vídeos. |
| Tons temporários da etapa 09 | Autoria original, sintetizada localmente por Tools/Production/build_placeholder_tones.py | Áudio original sob a licença geral do repositório | Três WAVs mono para erro, abertura e coleta. |
| Sons e loops da etapa 12 | Autoria original, sintetizada localmente por Tools/Production/build_campus_audio.py | Áudio original sob a licença geral do repositório | 20 WAVs mono. Sem música de terceiros, voz clonada ou áudio das gravações acadêmicas. |
| Professor da abertura | Arte criada com ImageGen a partir do retrato fornecido pelo usuário | Uso no personagem do projeto | PNG transparente. O retrato de referência não foi adicionado nesta revisão. |
| Armários da circulação do refeitório | Modelagem própria no Blender a partir dos vídeos da faculdade | Licença geral do projeto | 16 portas em uma malha de 2.692 triângulos. Dimensões e posição aproximadas. |
| [Potted Plant 02](https://polyhaven.com/a/potted_plant_02) | Rico Cilliers | [Poly Haven CC0](https://polyhaven.com/en/license) | Vaso, terra e folhas reduzidos a 2.175 triângulos. |
| [Desk Lamp Arm 01](https://polyhaven.com/a/desk_lamp_arm_01) | Yann Kervran e Kuutti Siitonen | [Poly Haven CC0](https://polyhaven.com/en/license) | Luminária articulada de 2.399 triângulos com material próprio para a lâmpada. |
| [Office Notepads](https://polyhaven.com/a/office_notepads) | Ulan Cabanilla | [Poly Haven CC0](https://polyhaven.com/en/license) | Pilha A4 de 12 triângulos. |
| [Book Encyclopedia Set 01](https://polyhaven.com/a/book_encyclopedia_set_01) | John Malcolm | [Poly Haven CC0](https://polyhaven.com/en/license) | Primeiro volume, 380 triângulos, usado nas mesas de estudo. |
| [Coffee Cart 01](https://polyhaven.com/a/CoffeeCart_01) | Joe Seabuhr | [Poly Haven CC0](https://polyhaven.com/en/license) | Carrinho, acessórios e canecas no refeitório, 7.128 triângulos por conjunto. |
| [Classic Laptop](https://polyhaven.com/a/classic_laptop) | Arrangemonk | [Poly Haven CC0](https://polyhaven.com/en/license) | Notebook do refeitório, 2.859 triângulos, tela própria. |
| [Stationery Supplies](https://polyhaven.com/a/stationery_supplies) | Mateusz Sadek | [Poly Haven CC0](https://polyhaven.com/en/license) | Porta-canetas e caneta, 260 e 120 triângulos. |
| Equipamentos de acesso, balcão, gavetas, bilhete, pranchetas, etiquetas e placa de saída | Modelagem própria no Blender | Licença do projeto | Malhas em `Art/Environment/Oficina`. |
| Professor da patrulha | Modelo e textura facial já presentes em `Art/Professor/Referencia` | Mantida a procedência dos originais | Materiais religados ao prefab e iluminação pelo shader Vigia. |
| Voz do professor na beta.7 | Gravações fornecidas por Gustavo, arquivos 07 a 11, 13 e 15 | Uso no jogo. A gravação original permanece fora do repositório. | Filtragem, volume e reverberação curta. Os derivados em `Audio/Campus` usam WAV mono a 32 kHz. |
| Dez efeitos da beta.7 | Síntese própria em `Tools/Production/feedback_campus.py` | Licença do projeto | Tecla, retrocesso, erro, acerto, fechadura, trilho, credencial, deslocamento, pulso e batida distante. |

Pacotes Unity herdados e assets do template não tiveram licença reclassificada. Bibliotecas Android transitivas mantêm suas licenças próprias; esta tabela não substitui os avisos dos distribuidores. Não foi comprado ou gerado asset pago.

## Betas 12 e 13

Geração local original do projeto. Tools/Production/noite.py cria os loops adicionais e efeitos. Tools/Production/campus13.py gera SourceArt/Environment/Detalhes.blend e Campus.bytes, sem partes externas. Incluídos no projeto local. Sem nova licença de terceiros nem permissão de publicação inferida. Professor*.wav mantém as condições anteriores da voz de Gustavo. Nenhuma referência dos vídeos faz parte das malhas.
