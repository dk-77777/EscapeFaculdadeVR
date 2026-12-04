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

Pacotes Unity herdados e assets do template não tiveram licença reclassificada. Bibliotecas Android transitivas mantêm suas licenças próprias; esta tabela não substitui os avisos dos distribuidores. Não foi comprado ou gerado asset pago.
