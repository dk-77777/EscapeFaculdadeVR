# Beta.11 · EscapeFaculdadeVR

VALIDADO EDITOR. A mira padrão usa 1,2 s em dígitos e DEL, 1,5 s em objetos, OK e TP, 2 s na fuga, 2,5 s na pausa e 3 s no menu. A opção clássica conserva 3 s.

VRGazeInteractor concentra os limiares e revalida o foco. CampusMenus, ClassroomOpening e Game.unity mostram o perfil, a instrução do interruptor, o destino e a transição curta. O anel lê o progresso dessa mesma fonte. Atualizados testes da campanha, README e PUZZLES. Usei unity-game-testing e impeccable para revisar controles e contraste, Unity 6000.6.7f1 em lote e Test Framework. Base c59b20d, sem patrulha.

O relógio do primeiro teste começava com a mira já sobre o próximo ponto alinhado. Corrigi o roteiro para tirar o olhar antes de cada medição. O jogo manteve o foco natural. Aviso CS0618 no teste antigo de busca de objetos.

## Verificações

VR11A.xml registrou 5/7, incluindo persistência após recarregar, 50 pausas, DEL, foco prolongado e troca de alvo. VR11B.xml passou 4/4 na repetição e nos testes de alcance e obstáculos. Na mesma rota sem atalhos, 47 confirmações até a fuga custaram 68 s no padrão contra 141 s no clássico. Os roteiros duraram 116,37 s e 190,05 s com esperas técnicas e reinício. A referência beta.10 durou 190,85 s. Sem duplicações observadas. Evidências em Docs/qa/evidence/VR11*.

Próxima etapa — Beta.12, voz e ambiente. PENDENTE no visor físico, inclusive conforto e atualização com preferências salvas.
