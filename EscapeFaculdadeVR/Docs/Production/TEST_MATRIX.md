# Baseline de testes

Ambiente: Windows local, Unity 6000.6.7f1, Direct3D11, target ativo StandaloneWindows64. Data 2026-12-04. Resultados são restritos ao ambiente indicado.

| ID | Caso | Resultado | Evidência |
|---|---|---|---|
| B01 | Integridade das fontes/extração | APROVADO, 27 arquivos | 01_planning_manifest.json; 01_preservation_verification.json |
| B02 | Backup Git íntegro | APROVADO | git bundle verify; hash em 01_preservation_verification.json |
| B03 | Arquivo de fontes baseline recuperável | APROVADO, 1472 blobs conferidos | 01_preservation_verification.json |
| B04 | GUIDs meta duplicados em arquivos versionados | APROVADO, zero | 01_repository_inventory.json |
| B05 | Compilação/entrada do método Editor | APROVADO após correção da API do auditor | 01_unity_audit.log; retorno 0 |
| B06 | Abrir Basic/Sample/Prototipo | APROVADO; zero scripts ausentes | 01_editor_audit.json |
| B07 | Referências de UI herdadas | PENDENTE: 31 Sample, 8 protótipo | 01_editor_audit.json, propriedades exatas |
| B08 | Shader/material inválido no escopo varrido | Zero detectados; não é QA visual completo | 01_editor_audit.json |
| B09 | Captura baseline | EXECUTADA e inspecionada; graybox | 01_prototype_baseline.png |
| B10 | Código errado/limpar/correto/repetição em Play Mode | NÃO EXECUTADO | Não usar título de commit antigo como prova |
| B11 | Atravessar porta e colisões em runtime | NÃO EXECUTADO | Exige Play Mode e entrada funcional |
| B12 | Cardboard estéreo/rastreamento/clique | NÃO VALIDADO | Plugin ainda ausente; dispositivo não testado |
| B13 | Build APK | NÃO EXECUTADO | Ferramentas Android incompletas |
| B14 | Conforto/legibilidade/performance smartphone | NÃO VALIDADO | Aparelho/visor não testados |
| B15 | Campanha, 4 puzzles, 3 cartões, IA, vitória/reset | PENDENTE | Não integrados à cena atual |

Nenhum teste funcional foi substituído por leitura de código. A auditoria não limpa referências ou corrige gameplay fora do escopo do Prompt 01.
