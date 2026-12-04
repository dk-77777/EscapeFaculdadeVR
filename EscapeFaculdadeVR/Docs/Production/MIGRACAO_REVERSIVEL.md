# Migração reversível para Android/Cardboard

Este documento é a entrega de diagnóstico exigida pelo Prompt 01, não substitui o planejamento oficial.

1. Baseline: commit `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e`, backup Git verificado e arquivo de fontes conferido contra os 1472 blobs Git. Manter BasicScene, SampleScene, PrototipoInicial e todos os GUIDs.
2. Antes de mudar XR, confirmar SDK/NDK/JDK no Editor 6000.6.7f1. AndroidPlayer existe, porém seus três subdiretórios padrão estão ausentes. Não instalar outra versão do Editor nem aplicar atualizações automáticas.
3. Executar Prompt 02 em checkpoint próprio: consultar documentação oficial e tag do Cardboard, validar compatibilidade e importar HelloCardboard. Não remover pacotes OpenXR nem modificar perfis de outras plataformas sem necessidade demonstrada.
4. Configurar loader Cardboard apenas no Android e validar projeto. Documentar orientação, gráficos, entrada, API, IL2CPP/ARM64 e Gradle de acordo com a versão realmente instalada. Não confundir pacote presente com loader ativo.
5. Compilar smoke APK separado da campanha, registrar log e SHA-256. Só então criar cópia da cena própria para adaptação de rig/câmera; conservar original intacto.
6. Retículo/teleporte entram no Prompt 03 após gate do APK. Olhar não executa ação; paredes e portas bloqueiam o raio; uma confirmação executa uma ação.
7. Reversão sem perda: abrir baseline em outra pasta com `git clone <caminho-do-backup>/baseline.bundle <nova-pasta>` e selecionar o commit baseline; ou criar worktree a partir do commit. Nunca usar reset/clean destrutivo na cópia com trabalho do usuário. Para comparar, usar git diff por arquivo, não substituir diretórios inteiros.

## Riscos encontrados

- Android está configurado com OpenXR, não Cardboard. Rig atual usa mãos/controladores e locomoção do template.
- SampleScene é a única cena ativa no build; não é a campanha.
- API mínima/target 34 e identificador padrão `com.DefaultCompany.VRTemplate` precisam ser revistos no Prompt 02.
- Amostras XRI 3.5.1/XR Hands 1.8.1 coexistem com pacotes 3.6.1/1.9.0. Nome de pasta não comprova incompatibilidade; testar antes de migrar.
- ProfessorChaseSimple move diretamente ao alvo, sem desvio de parede ou verificação de captura por linha de visão.
- GameManager soma quantidade, sem IDs distintos nem estado terminal global. KeycardCollectible protege repetição apenas na mesma instância.
- LightFlicker não oferece opção de conforto. Estes itens pertencem às etapas 09, 10 e 13; não foram alterados na auditoria.
