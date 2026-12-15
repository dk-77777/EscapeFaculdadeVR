# Beta.13 · EscapeFaculdadeVR

VALIDADO EDITOR nos trajetos, na campanha e na revisão comparativa dos sete ambientes.

Blender 5.2.2 com bpy em lote após indisponibilidade do MCP local. Tools/Production/campus13.py e SourceArt/Environment/Detalhes.blend geram malhas por área. CampusDetails, CampusMenus, Detalhes.shader e Campus.bytes usam normais, UV plana por face e cores com um material compartilhado. Sem colisores adicionais. Mochila e apagador, periféricos, cadernos, lixeiras, livros, caneca, bandejas com café e ferragens. Reaproveitei os móveis e os avisos. A entrada USB interativa será integrada na beta.14.

Conferi catálogo, aulas 06–09 e amostras privadas 007, 002 e 011. Preservados laboratório com bancadas claras e cadeiras azuis, corredor com piso tátil, janelas internas, refeitório com colunas e mesas. Ângulos aproximados. Dimensões e adições estimadas, biblioteca, gabinete e hall ficcionais.

## Verificações

VR13A.xml passou 3/3. Pausa durante animação, erro, vitória, reinício, 16 destinos e ligações de ida e volta. VR13A_pre/pos em Docs/qa/evidence compara os mesmos ângulos sem a máscara noturna. Sem obstruções observadas. 6.488 triângulos adicionais em sete lotes potenciais. ProfilerRecorder no Editor RTX 3050, 261 amostras, média 5,45 contra 5,32 ms, p95 6,44 contra 6,29 ms, memória 942 contra 939 MiB. Contadores de GPU zerados no modo lote. Custo real no Android PENDENTE.

Próxima etapa — Beta.14, atividades de ADS.
