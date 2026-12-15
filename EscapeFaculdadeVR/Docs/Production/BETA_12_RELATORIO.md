# Beta.12 · EscapeFaculdadeVR

VALIDADO EDITOR nos sete testes. Abertura, rádio e interfones usam as gravações de Gustavo com ambiente incorporado e trava em fonte separada.

CampusMenus, CampusSound, ClassroomOpening, CampusAtmosphere, Game, Penumbra.shader e Resources/Noite. As 12 gravações mantêm canais, frequência e número de amostras. Escuta A/B mono em volume nivelado, RMS variou no máximo 0,40 dB e pico máximo dos arquivos tratados ficou em −1,21 dBFS. Mantive o sinal direto próximo na abertura e os dois emissores instalados no corredor. O áudio de saída termina em “Hum, muito bem”. O prazo do dia 4 permanece escrito. As cópias A/B locais VRAB*.wav ficam em Temp, fora do Git.

Audio Mixer do Unity com margem de 2 dB, música a 56% durante fala. Três camadas e cinco efeitos originais de Tools/Production/noite.py. Semente 1204, mínimo de 13 s, um evento por ponto. Lanterna com borda irregular e detalhe em dois vidros, luz de monitor e vaso deslocado. Reuso de iluminação e sombras de contato. Nenhum agente humanoide. Ferramentas Python, NumPy, unity-game-testing e Unity em lote.

## Verificações

VR12A.xml passou 7/7. Erros sucessivos, pausa, retomada, abertura, vitória e reinício, corredor seguro, 16 nós, semente igual e diferente. Pico parcial da mistura na abertura 0,09135, sem saturação na amostra. Não cobre a mistura inteira. Capturas VR12A_sala e sem_depth mostram leitura do quadro nas duas configurações. RTX 3050, 261 quadros, média 5,32 ms, p95 6,29 ms, memória Unity 939 MiB. Contadores de desenhos e triângulos retornaram zero em lote e não são válidos. OpenXR desktop indisponível.

Próxima etapa — Beta.13, ambientes. PENDENTE som em fones e alto-falante físico, estéreo e desempenho no celular.
