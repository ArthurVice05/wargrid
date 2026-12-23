# WARGRID | Alto da Bola

Treino local para Windows e Android em Unity 6000.7.1f1. A migração é específica para o jogo gratuito. Nenhuma integração financeira ou nuvem foi adicionada. O histórico do protótipo Godot permanece no Git. O APK chamado Wargrid.apk na pasta da versão anterior não contém esta atualização.

## Regras da partida

O menu escolhe de zero a 31 bots no total. Os lugares são preenchidos alternadamente, começando pelo adversário. Para 16 × 16 há um jogador, 15 aliados azuis e 16 rivais vermelhos. Zero é treino livre. Recruta, Tático e Veterano alteram a distância de percepção, o erro de mira e o tempo de reação.

O campo central mede 38 × 56 m. A área entre os muros tem aproximadamente 164 × 160 m. Os times começam em extremos opostos. As casas, lajes, alambrados, caixas-d'água, traves e refletores são geometria procedural. As fotos do campo da Rocinha orientaram a composição. Ruas, distâncias, largadas e objetivos são adaptações para a arena.

1. Pegue o CORE no círculo central com E ou USAR. O portador fica com a pistola. X ou SOLTAR larga o dispositivo.
2. Instale em dois terminais diferentes entre A, B, C e D. Defenda cada um por 20 segundos, dentro do anel de 7 m. A presença de um rival interrompe o avanço. Para roubar, mantenha USAR por dois segundos sem defensores na área.
3. Repita na central N1 ou N2 por 30 segundos. Ao fim de sete minutos sem domínio, há empate. A eliminação do jogador encerra a sessão local de treino.

## Controles

| Ação | PC | Toque |
|---|---|---|
| Movimento e câmera | WASD e mouse | Analógico e arrasto |
| Tiro e mira | Botões esquerdo e direito | TIRO e MIRA |
| Correr, agachar, pular | Shift, C, espaço | CORRER, BAIXO, PULO |
| Recarregar, alternar, ombro | R, Q, F | REC, ARMA, ombro fixo |
| Instalar ou soltar | E, X | USAR, SOLTAR |
| Selecionar e lançar | 1–4 ou T, depois G | TIPO, depois LANÇAR |
| Pausa e menu | Esc | II |

O rifle começa com 30 + 90, a pistola com 12 + 36 e a submetralhadora com 36 + 108. O primeiro número no HUD é o carregador e o segundo é a reserva restante. Uma recarga parcial só transfere o que falta. Se a reserva acabar, troque de arma.

A carga inicial inclui duas fumaças de 13 segundos, uma molotov de 7 segundos, duas granadas de luz e uma de fragmentação. O efeito de fumaça usa texturas geradas em memória e planos orientados à câmera. O teste de visão dos bots cruza o segmento até o alvo com o volume da nuvem. O efeito é uma aproximação para mobile.

## Desenvolvimento

- O ponto de entrada é Unity/Assets/Wargrid/Match.cs. Morro.cs gera o cenário. Operator.cs controla o corpo e a busca de caminhos na malha de ruas. Interface.cs trata o menu, os controles e o HUD. Grenades.cs simula os lançamentos. Rules.cs contém munição e domínio.
- Execute `pwsh -File tests/UnityRules.ps1` para testar a lógica sem abrir o Editor. Esse teste usa System.Numerics para armazenar posições.
- Com o Editor fechado, execute `pwsh -File tests/BuildUnity.ps1 Configure` para criar a cena e rodar as verificações. Depois use o argumento Windows ou Android. O script aceita -Editor com o caminho de outra instalação da mesma versão.
- A opção -wargridCheck no executável Windows abre o menu, instancia 32 operadores e exercita os quatro arremessáveis. As capturas vão para WARGRID_BUILD ou para a pasta persistente do aplicativo.

O treino Unity não implementa multiplayer online. O servidor ENet do protótipo anterior não é compatível com esta simulação. O modo 16 × 16 aqui representa personagens simulados localmente. O teste de 32 operadores não mede desempenho térmico em Android.