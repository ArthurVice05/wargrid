# WARGRID — Prompt mestre para o Codex

> Copie este documento integralmente para o Codex ou coloque-o na raiz do repositório e peça que seja usado como especificação do projeto. Nome WARGRID e CORE WAR são provisórios. As telas conceituais anexadas pelo proprietário são referências visuais, não assets 3D implementáveis nem uma especificação de valores finais.

## 1. Papel, objetivo e forma de trabalho

Atue como uma equipe sênior de game design, desenvolvimento de jogos 3D mobile, engenharia de multiplayer em tempo real, backend, segurança de jogos, UI/UX, otimização de Android e QA. Você deve implementar um jogo ORIGINAL de tiro tático em terceira pessoa, chamado provisoriamente WARGRID. Seu objetivo é construir um produto comercial com arquitetura evolutiva, mas começar por uma vertical slice realmente jogável, testável e pequena.

WARGRID concorre no mercado de shooters mobile leves. Não copie código, personagens, mapas, interfaces, marcas, armas identificáveis, músicas ou outros assets de jogos existentes. Use somente assets próprios, primitivas procedurais e recursos com licença comercial comprovada. A proposta é criar uma categoria própria: combate competitivo rápido, conquista móvel de um objetivo tecnológico, defesa e evolução dinâmica do cenário.

Antes de editar: inspecione o repositório, instruções AGENTS.md, arquivos existentes, licenças e ambiente; não sobrescreva trabalho existente. Se vazio, crie a estrutura. Apresente um plano curto e implemente em etapas verificáveis. Não se limite a um plano, snippets ou telas estáticas. Faça commits lógicos quando permitido; não publique, compre serviços ou insira chaves sem autorização. Após cada etapa, execute os testes disponíveis e informe o que passou, o que não passou e o que depende de testes reais em aparelhos. Se a engine ou SDK de exportação não estiver instalado, prepare o projeto íntegro e informe o bloqueio, sem alegar que compilou.

## 2. Escolha de tecnologia e condição de licenciamento

**Padrão: Godot 4.x estável, edição Standard, GDScript tipado.** Use a versão estável validada no ambiente; preferencialmente 4.8 estável se compatível e testada, ou 4.7.2 estável se necessário. Registre a versão exata no README e não atualize automaticamente. Para o primeiro alvo Android de entrada, use renderer Compatibility (OpenGL ES) inicialmente; avalie Mobile/Vulkan em aparelhos compatíveis com benchmark real. Não habilite Forward+ como padrão mobile. Use recursos 3D nativos, cenas `.tscn`, recursos `.tres`, `CharacterBody3D`, `AnimationTree`, `NavigationAgent3D` quando pertinente, `Control` para UI e `InputMap` para controles. Use ENetMultiplayerPeer/UDP no multiplayer de gameplay e build dedicado Linux headless. GDScript é escolhido para reduzir a dependência de runtimes adicionais em mobile. O backend de negócio será TypeScript/Node.js e PostgreSQL, não parte da simulação em tempo real.

**Alternativa Unity, apenas se o proprietário confirmar por escrito que possui autorização aplicável da Unity para o modelo de real money gaming:** Unity 6 LTS em versão suportada, C#, URP mobile, Input System, cenas/prefabs, ScriptableObjects e servidor Linux Dedicated Server. Se essa alternativa for autorizada, escolha um único stack de netcode após uma prova de conceito (ex.: Photon Fusion em Server Mode, com licenciamento/hosting confirmado; ou Netcode for Entities se a equipe absorver DOTS). Não utilizar Host Mode ou Shared Mode nas competições. Não desenvolver duas engines simultaneamente. Toda a especificação de gameplay a seguir continua válida.

A escolha Godot foi feita por sua licença MIT e autonomia de uso, não por uma alegação de que é objetivamente mais rápida que Unity. Incluir avisos de licença da engine e de terceiros no projeto. Referências oficiais: https://godotengine.org/license/ ; https://docs.godotengine.org/en/stable/ ; https://unity.com/legal/terms-of-service ; https://unity.com/legal/editor-terms-of-service/software . Não assumir que a engine, lojas de apps ou meios de pagamento autorizam monetização financeira.

## 3. Visão de produto e universo

- Plataforma primária: Android em orientação horizontal; iOS depois de validação, desktop para desenvolvimento e testes.
- Gênero: shooter 3D tático em terceira pessoa (TPS).
- Identidade: stylized tactical low-poly, cores de interface carvão, cinza, oliva e âmbar. CORE mecânico hexagonal, luz âmbar, escala consistente entre mãos, pedestal e terminal. Personagens adultos originais, silhuetas legíveis, modelos otimizados, ambientes industriais estilizados. Sem gore.
- Partidas rápidas, com aproximadamente 2–7 minutos. Sem gás, sem círculo de dano, sem poderes especiais, sem paredes de gelo, sem habilidades de herói, sem pay-to-win, sem veículos no MVP e sem loot aleatório que altere partidas competitivas.
- Respeitar equilíbrio entre acessibilidade e domínio técnico: controles simples, mira, recuo consistente, movimentação e decisões estratégicas. Cosmetic skins não alteram hitboxes, dano, visibilidade injusta, velocidade e demais atributos.
- Lore: após colapso das redes de energia e comunicação, regiões foram abandonadas. Equipes independentes competem pelo controle de dispositivos CORE capazes de reativar infraestrutura. Possuir o CORE não garante domínio; é preciso conectá-lo a dois terminais distintos e assumir uma central de comando.
- Tagline: Capture. Defenda. Domine.

## 4. Modo principal: CORE WAR

### 4.1 Configuração padrão

- 24 jogadores reais, seis esquadrões de quatro; suportar configuração reduzida de treino e testes (2 equipes de 2, 4 equipes de 3 etc.), sem mudar a lógica.
- Duração máxima inicial: 420 segundos (7 minutos); tempo oficial do servidor.
- Um único CORE físico por partida. Quatro terminais de conexão A, B, C, D. Duas centrais de comando N1 e N2.
- Equipes começam em posições previamente balanceadas, com equipamento padronizado ou orçamento tático virtual equivalente. Rotas alternativas e tempo de deslocamento comparáveis. Nada de personagens com poderes ou bônus pagos.
- Jogador eliminado definitivamente não retorna durante a rodada CORE WAR. Jogador derrubado pode ser reanimado por companheiro antes de expirar o tempo de recuperação. Para a primeira vertical slice, implementar eliminação simples; reanimação é etapa posterior. Não inventar respawn infinito para aumentar engajamento.
- Nenhuma aliança deliberada entre equipes adversárias no competitivo; oferecer meios de denúncia e análise. Não introduzir bots em competição remunerada. Bots identificados são exclusivos de treino/offline.

### 4.2 Fluxo oficial da partida

1. **Preparação:** lobby, confirmação de equipe, seleção de loadout permitido, carregamento e contagem regressiva. Servidor valida os participantes e posiciona as equipes.
2. **Captura:** CORE inicialmente disponível em um pedestal central. Jogador habilitado pode interagir a curta distância com linha de visão. Servidor aceita um único participante em caso de concorrência, registra timestamp/tick e emite evento. Não pode existir cópia do CORE.
3. **Transporte:** o dispositivo acompanha visualmente o portador. O portador mantém corrida e movimentação normais; para o primeiro balanceamento, usa apenas arma secundária enquanto carrega. Pode largar o CORE voluntariamente, com ação explícita e cooldown curto configurável. Se for eliminado ou desconectar, o CORE cai em posição válida do servidor. Se cair em local inacessível, o servidor o move para último ponto navegável seguro (fallback para suporte central); emitir evento auditável.
4. **Primeiro terminal:** equipe escolhe A/B/C/D. Portador instala o CORE no terminal e inicia sincronização. O dispositivo fica fisicamente ancorado. O servidor sinaliza qual terminal está em disputa. Defesa é obrigatória por 20 segundos acumulados de controle válido, sem adversário vivo e habilitado dentro da zona definida; exigir ao menos um aliado vivo na zona. Raio inicial a validar: 7 metros de gameplay. Personagens derrubados não contam. O relógio de partida continua durante contestação. Barra de progressão pausa quando contestada; não há progresso offline.
5. **Roubo:** adversário pode tomar a zona. Quando não houver defensor habilitado nela, um rival pode realizar interação de remoção por 2 segundos ininterruptos, validada pelo servidor. Cancelar por morte, desconexão, afastamento ou nova contestação. Ao retirar o CORE, perder apenas a progressão parcial daquela instalação. Uma conexão já concluída permanece vinculada à equipe que a completou. A equipe original também pode retirar/abortar para recuar. Todas as transições são atômicas e versionadas.
6. **Segundo terminal:** conduzir o CORE a um terminal *diferente* daquele já autenticado pela mesma equipe. Repetir defesa por 20 segundos válidos. Uma equipe não pode contar o mesmo terminal duas vezes; outras equipes ainda podem autenticá-lo. Ao concluir duas conexões, equipe ganha autorização para N1/N2. Não ganhar dano, velocidade, resistência nem armas superiores.
7. **Domínio:** transportar até uma central de comando escolhida. Somente equipe com duas autorizações próprias pode instalar o CORE nessa central. Defender sob as mesmas condições por 30 segundos válidos. Ao finalizar, servidor encerra a partida imediatamente e registra vencedor e resultado único. Qualquer adversário que tomar o CORE deve concluir suas próprias conexões, não herdando progresso alheio.
8. **Encerramento:** vitória somente por domínio completo, incluindo quando apenas uma equipe sobreviver. Ao esgotar o limite sem domínio, encerrar sem vencedor (resultado DRAW/NO_WINNER). Não escolher vencedor aleatoriamente nem por soma de kills. Modo casual pode exibir destaques e contribuição individual independentemente de vitória.

### 4.3 Estado e invariantes

Modele explicitamente `MatchPhase` (WAITING, COUNTDOWN, LIVE, FINISHED, VOID), `CoreState` (AVAILABLE, CARRIED, DROPPED, DOCKED_RELAY, DOCKED_COMMAND, CAPTURED_FINAL), `TeamState` (alive_count, authorized_relays set, command_eligible), `TerminalState` (dock, owning_team, progress_ticks, contested), `PlayerState` e `MatchResult`. Transições centrais em serviço/regra de domínio testável e separado da UI. Nunca mais de um portador ou um terminal ancorado. Nunca duas finalizações. Progresso exclusivamente por ticks do servidor, nenhum cronômetro do cliente determina vencedor. Persistir sequência de eventos com `match_id`, `server_tick`, `event_seq`, tipo, participantes, versão da regra e resultado. Tratar eventos duplicados, empate de chegada, reconexão, perda de pacotes, partida cancelada e falhas de processo.

### 4.4 Pressão de Rede, substituta do gás

- Não reduzir área jogável nem causar dano ambiental. A importância do CORE induz o deslocamento.
- Inicialmente divulgar zona aproximada de localização em intervalos configuráveis; à medida que tempo aumenta, reduzir intervalo e melhorar precisão **do objetivo**, não revelar posição real de todos os adversários. Proposta: do início até 2min sinal por setor; 2–4min atualizações mais frequentes; 4–6min destacar terminais ativos; último minuto sinal mais preciso do CORE. Usar servidor para calcular dados visíveis, evitar wallhack por replicação excessiva.
- Informação sobre terminal sincronizando aparece a todas as equipes. Na defesa final, emitir alerta CONTROLE DA REDE AMEAÇADO.
- Evolução física: conectores e elementos pré-modelados ativados ao concluir terminais (portão, ponte, elevador, luz, passagem). Criar `DynamicRoute` com condição declarativa; transições replicadas, colisões e navmesh/rotas consistentes, efeitos visuais baratos. Após aberto, acesso é para todos, não benefício secreto ou pago. No MVP, implementar apenas um portão real no Distrito Zero, ativado pela conclusão do terminal B; posteriormente mapear outros terminais a rotas equivalentes.
- Recusa de progresso/esconder CORE não vence. Ao expirar tempo sem objetivo completo, empate. Avaliar métricas de empates, tempo de primeira captura e concentração de confrontos antes de alterar regras.

## 5. Outras modalidades e economia de jogo

| Modo | Jogadores | Regras iniciais |
|---|---:|---|
| Treino | 1 + bots identificados | Aprender controles, mira e fluxo do CORE; sem ranking real, reconexão opcional. |
| X1 Duel | 2 | Arena simétrica; melhor de 5 rounds, 30–45s cada, equipamento igual, eliminação ou zona de desempate objetiva. Empate de round se necessário, sem sorte. |
| X2 Double | 4 | Dupla contra dupla, rounds curtos e objetivo simples. |
| X4 Squad | 8 | 4v4 em arena simétrica, rounds com conquista de zona ou eliminação; usar o mesmo motor de combate. |
| Core War | 24 | Seis equipes de quatro; regras seção 4. |
| Championship | variável | Chaveamento, classificação, regras fixadas por versão, pontuação auditável, competições patrocinadas condicionadas à conformidade. |

Casual gratuito, treino, ranqueado e torneios são experiências distintas. MMR por modalidade com modelo inicial documentado (ex.: Elo Duel; rating de equipe separado), partidas de colocação, filas por região e faixa de habilidade; não tentar preencher sala por bots disfarçados. Diferenças de input (toque, controle, mouse/teclado) identificadas e filas competitivas separadas quando necessário. Definir políticas de ping, desconexão e reconexão com testes. Skins, cosméticos, emblemas e passe de temporada sem vantagem de gameplay. Orçamento tático virtual e igual por partida; parâmetros provisórios 1000 CR, armas e proteção em configuração, sem compra via dinheiro. Sem caixas de loot pagas. A inspiração na tensão de extração se limita a decisões e transporte; um modo Raid com economia virtual persistente pode ser estudado depois, não é MVP.

## 6. Controles, combate e câmera

- TPS com câmera de ombro configurável, zoom/ADS simples, rotação por arrasto, sensibilidade, controle de FOV seguro para acessibilidade competitiva, joystick esquerdo, botões contextuais à direita. Suportar mouse/teclado para QA desktop: WASD, mouse, disparo, recarga, sprint, agachar, interação, alternar armas. Mapear tudo por InputMap. Controles mobile multi-touch testáveis, HUD responsivo em proporções 16:9, 18:9, 20:9 e áreas seguras/notch. Sem controles que escondam objetivo.
- Movimento: caminhar, correr, agachar, salto/transposição simples, colisão cápsula, gravidade, camera collision e sem atravessar paredes. Não introduzir parkour complexo no MVP. Separar estado de input, simulação, visual e som.
- Armas fictícias: pistola, rifle de assalto simples, submetralhadora; escopeta e precisão depois. Configurar dano, cadência, carregador, recarga, recuo recuperável, alcance e dispersão determinística por seed oficial; não usar RNG para vantagem material. Validar balanceamento em testes. Dano por região corporal simples, vida inicial 100, proteção padronizada, kits limitados; sem simulação anatômica complexa. Sem armas/skins com stat premium. Não usar nomes e réplicas de armas reais como requisito.
- Tiro hitscan no MVP, com raycast validado pelo servidor, munição e cooldown do servidor, compensação de latência limitada e documentada, hit feedback só confirmado após validação. Não confiar em cliente para hit, dano ou eliminações. Predição e reconciliação locais com snapshots e interpolação remota; garantir movimento estável sob latência. Audio direcional, passos, som do CORE e sinais de conexão; audição aproximada sem radar perfeito. Sem revelar automaticamente inimigos fora de visão/sons percebidos. Para MVP usar feedback simples e asset licenciado/placeholder; não copiar efeitos sonoros de outros jogos.
- Operadores não têm classes fixas: qualquer um transporta, defende e interage. Usar marcações de aliados, pings e comunicação textual ou ping rápido no MVP; voz é fase posterior com moderação.

## 7. Mapas e direção de arte

Crie mapas data-driven, com `MapDefinition` contendo ID, tamanho, spawns, neutral_core_locator, relays, command_centers, dynamic_routes, colisões, bounds, minimapa, referências de navegação e versão/hash. Validar por script que há seis spawns distintos, quatro terminais com IDs A–D, duas centrais N1/N2, um CORE, caminhos navegáveis e pontos seguros. Layouts conceituais devem ser originais. A imagem de mapa não é geometria de produção. Usar grid de métricas, modularidade, LOD, oclusão, colisores simples, sem arte aumentar hitbox.

### Distrito Zero (primeiro mapa jogável)

Porto industrial fictício: armazéns, contêineres, pátios de carga, ruas de serviço, central tecnológica e posições elevadas moderadas. Zonas iniciais periféricas, CORE em instalação central, terminais A–D distribuídos, N1/N2 nas áreas opostas. Proposta inicial de área 220–280 m por lado, sujeita a playtest. Ao menos duas rotas entre objetivos relevantes, caminhos de tempo comparável a partir do spawn, nenhum spawn com visão/disparo imediato sobre outro. Terminal B abre portão para uma passagem alternativa. Greybox completo com geometria original nativa, materiais simples, navmesh e marcadores claros. Só refinar arte depois de validar gameplay e performance.

### Black Signal

Estação de pesquisa fictícia no deserto, com antenas, cânions, corredores elevados e laboratórios; ativar passarela ou acesso interno. Testar linha de visão longa e alternativas protegidas sem vantagem inicial injusta.

### Nova Esperança

Cidade fictícia brasileira abandonada nas montanhas, escadarias, praça central e subestação elétrica. Ênfase em verticalidade, travessias, corredores e telhados acessíveis controlados. Não reproduzir local real.

### White Zone

Complexo hidrelétrico fictício em montanhas nevadas, casas de máquinas, pontes, galerias, túneis e represa. Ativação de passagem suspensa ou portão de serviço. Neve faz parte do cenário, nunca é habilidade ou parede de gelo.

Os três mapas adicionais serão primeiro definições/greyboxes após validação do Distrito Zero; não fingir que existem cenários acabados. Arena Duel é separada, simétrica e pequena; Arena Squad reutiliza kits modulares. Cada mapa tem minimapa estilizado, legenda e identificadores de objetivos. Testar seis posições de entrada com mapa de tempo de deslocamento e ajustar valores; rota de terminal não precisa ser caminho obrigatório.

## 8. Interface e fluxo de telas

Implementar inicialmente navegação funcional, não somente imagens. Referenciar as imagens individuais do projeto quando disponibilizadas no repositório. Não use screenshots completas como fundo de uma falsa UI. Crie componentes e widgets reais; use arte própria, ícones legíveis e layout mobile horizontal. Identidade: carvão #141A20, âmbar #FFAC26, oliva, branco quente, azul para aliados, cor distinta/ícone para inimigos, verde para central desbloqueada. Use contraste e sinais não dependentes só de cor.

Telas: splash, login visitante de desenvolvimento/consentimentos, tutorial, lobby principal, montagem de squad/convidar, seletor de modos, casual versus ranqueado, seleção de mapa, arsenal, perfil e ranking, clãs/amigos, matchmaking/cancelar, loading, preparação de partida, gameplay e minimapa, mapa tático expandido, objetivo disponível, carregar, defesa e progresso (20s), contestação, roubo, terminal 2/2, abertura de nova rota, defesa da central (30s), espectador/reconexão, resultado vitória/derrota/empate/cancelado e replay, campeonatos/chaveamento, configurações (som, sensibilidade, FPS, qualidade, controles), denúncia e suporte. Telas de competição remunerada apenas como mockup inerte de demonstração e desabilitadas por padrão; não exibir chamadas reais para depositar/apostar ou promessas financeiras.

HUD: timer oficial, equipe e saúde, munição, retículo, objetivo contextual, estado do CORE, status das duas conexões (0/2, 1/2, 2/2), sinais de disputa, barra de defesa visível com contagem restante, minimapa legível, comandos touch e configurações. Mostrar CORE ROUBADO / ACESSO LIBERADO / CENTRAL EM DISPUTA como eventos curtos. Não usar countdown incompatível com 20s/30s. Resultados: equipe vencedora, estatísticas reais validadas, terminais 0–2, eliminações consistentes com jogadores, duração e rating calculado pelo backend, replay/denúncia. Não fabricar resultados de partidas reais.

## 9. Arquitetura técnica

Separar rigorosamente três domínios:

1. **Cliente mobile/desktop**: entrada, apresentação, renderização, previsão e interpolação; sem autoridade de vida, posição válida, dano, objetivo ou resultado.
2. **Game Server dedicado Linux headless**: instância Godot rodando mesma lógica de gameplay, sem GPU, autoridade exclusiva de simulação, estado e relógio; transporte UDP/ENet. Inicialmente uma partida por processo, parametrizar `match_id`, mode, map_id, bind address/port, max_players, tick_rate, build_version e session tokens. Para dev permitir local/loopback e offline real, não usar P2P em partidas oficiais. Infra local com processos e scripts; worker pool/orquestrador simples quando necessário; Kubernetes/Agones só quando métricas justificarem.
3. **Backend de negócio**: monólito modular TypeScript/Node.js (Fastify ou equivalente já usado no repositório), PostgreSQL, migrations, OpenAPI, testes. Redis opcional para fila e presença, sem torná-lo obrigatório no MVP. REST com autenticação e WebSocket para lobby/presença quando necessário, nunca para replicação rápida de gameplay. CI, observabilidade, backups, logs estruturados, Docker Compose somente para desenvolvimento. Separar módulos internamente: Identity, Profiles, Social, Inventory, Matchmaking, Sessions, Competition, Results, Ranking, Moderation, ReplayMetadata, ComplianceGate. Não implementar dez microsserviços antes do primeiro jogo. Posteriormente isolar domínios de grande escala e qualquer módulo financeiro legalmente aprovado.

### 9.1 Estrutura de repositório indicativa

```
wargrid/
  AGENTS.md
  README.md
  docs/
    GAME_DESIGN.md
    ARCHITECTURE.md
    NETWORK_PROTOCOL.md
    SECURITY_THREAT_MODEL.md
    PERFORMANCE_BUDGET.md
    ASSET_LICENSES.md
    ROADMAP.md
    TEST_MATRIX.md
  game/
    project.godot
    export_presets.cfg
    scenes/{bootstrap,ui,player,weapons,objectives,maps,server,tests}/
    scripts/{domain,gameplay,network,ui,ai,config,server,tests}/
    resources/{maps,weapons,modes,ui}/
    assets/{models,materials,animations,audio,icons}/
  backend/
    src/modules/
    migrations/
    tests/
    openapi/
  infra/
    compose.yaml
    scripts/
  tests/
    integration/
    load/
  .github/workflows/
```

Conservar convenções existentes caso o repo já tenha estrutura. Não versionar `.godot/`, builds, caches, SDKs, `.env`, chaves, dados sensíveis ou assets não licenciados. Git LFS apenas se necessário para assets grandes. Interface `MatchTransport`, `GameSessionProvider` e contratos DTO versionados; evitar abstrações excessivas e não prometer port automático de engine. Backend não recebe comandos de tiro.

### 9.2 Rede e segurança

- Proposta inicial tick server 30 Hz, snapshot 15–30 Hz conforme profiling; inputs sequenciados e timestamp/tick limitado; eventos críticos confiáveis/ordenados em canais separados; snapshots/movimentação não confiáveis sequenciados. Ajustar em teste; cliente não pode avançar tempo de simulação. Usar delta/quantização e interest management por zona/visibilidade quando necessário.
- Handshake com identidade autenticada, token de sessão curto, `match_id`, expiração, build/protocolo compatível, autorização equipe/slot, replay protection. Usar canal seguro adequado para autenticação/credenciais; não mandar senha, token longo ou dados financeiros por UDP em claro. Em produção documentar proteção autenticada contra spoofing/tampering e revisar solução criptográfica com especialista; ENet sozinho não é segurança criptográfica. Limitar input rate, tamanhos de mensagens, tipos, RPCs autorizadas, desafios de conexão. Somente cliente autorizado envia input de si; dados não confiáveis são rejeitados no servidor.
- Servidor recalcula velocidade, colisão, linha de visão, cadência, munição, dano, hitboxes, equipes, permissões, posição e interação com CORE. Limites de rewind e validadores; proibir disparos falsos e progressão instantânea. Nunca replicar a todos dados de inimigos invisíveis por conveniência. Interesse por zona e visibilidade para minimizar informação indevida. Emulação de perda/atraso/jitter.
- Game Server envia resultado por canal autenticado de serviço, com chave por ambiente, `match_id`, build, rule_version, roster, resultados, audit hash e idempotency key. Backend aceita apenas instância autorizada e uma conclusão por partida; não confia no cliente em nenhuma estatística de premiação/ranking. Resultados contestáveis, retenção de replay e logs de evidência; documentar limites, não alegar anti-cheat infalível.
- Reconexão segura: prazo inicial 30s configurável quando aplicável, mantém identidade e slot, sem duplicar personagem, CORE cai se desconecta durante transporte, jogador vulnerável conforme regra; falha integral do servidor gera resultado VOID conforme política documentada. Adicionar teste de concorrência de take/drop/dock, timeout e reconexão.
- Telemetria: tick duration p50/p95/p99, packet loss, RTT, jitter, CPU/memória por sessão, FPS/frame time cliente, tamanho de update, match fill, motivos de término e fraude suspeita. Logs sem segredos e dados pessoais desnecessários.

### 9.3 Dados e endpoints de negócio (mínimo evolutivo)

Tabelas/entidades: users, profiles, teams, team_members, friends, clans, inventories, cosmetics, mode_rules, maps, matchmaking_tickets, game_sessions, match_participants, match_results, objective_events, ratings, tournaments, tournament_rounds, reports, replay_metadata. IDs UUID, constraints, integridade referencial, timestamps UTC e migrations. Idempotência para formação de sala e envio de resultado, transações e controle de versão. APIs indicativas: `POST /auth/dev-session` somente dev; `GET /me`; `GET /modes`; `GET /maps`; `POST /matchmaking/tickets`; `GET /matchmaking/tickets/:id`; `DELETE /matchmaking/tickets/:id`; `GET /sessions/:id`; `POST /internal/matches/:id/results` autenticado serviço; `GET /matches/:id`; `GET /rankings`; `GET /tournaments`; `POST /reports`. Contratos, códigos de erro estruturados, validação de schema, authN/authZ e testes. Nada de endpoints de depósito, saque ou transferência de dinheiro nesta entrega.

## 10. Diretriz para modelo de competições remuneradas

O objetivo comercial de longo prazo é oferecer uma arena de competições de habilidade: adultos elegíveis podem disputar X1, equipes e campeonatos com inscrições/premiações, se e somente se o modelo for juridicamente viável e aprovado por engine/provedores/lojas. A plataforma não é oponente da partida e o jogo deve permanecer divertido sem dinheiro. Não fazer roleta, probabilidades, loot boxes pagas, créditos de aposta, mensagens de ganho fácil ou indução a recuperar perdas. Não utilizar menores em competições financeiras.

**MVP: desabilitar completamente dinheiro real, inclusive Pix, cartão, depósito, saque, custódia, liquidação e endpoints reais.** Use somente treinamento gratuito, competições fictícias/demo com saldo virtual sem valor monetário e premiação não resgatável; toda interface de dinheiro real deve ser mockup claramente sinalizado como não disponível, oculto por padrão e sem CTA real. `REAL_MONEY_COMPETITIONS_ENABLED=false` como estado padrão, fail closed; não criar caminho de bypass ou flag que ative fluxos de pagamento inexistentes.

Documentar em `docs/COMPETITION_COMPLIANCE.md` pré-requisitos para eventual fase futura: parecer jurídico específico por jurisdição, aceite escrito da engine quando necessário, lojas/distribuição, adquirentes e instituições de pagamento, impostos, KYC/maioridade, controle geográfico, proteção e segregação de fundos, ledger auditável, antifraude, prevenção de conluio, verificação de resultado, limites, autoexclusão, contestação, LGPD e regras transparentes de inscrição, prêmios e cancelamento. Validar essas condições com profissionais qualificados; não implementar/promover operações antes das aprovações. Manter os limites entre gameplay e domínio financeiro, de modo que jogos, rankings e testes não dependam de carteira monetária. Não assumir que predominância da habilidade constitui autorização automática. Esta seção é requisito de produto e governança, não parecer jurídico.

## 11. Performance e qualidade visual

Metas de engenharia, não garantias: download inicial 150–250 MB, Android de entrada com 2 GB RAM como alvo de pesquisa (validar Android/CPU/GPU real, ABI e disponibilidade de memória; 3–4 GB pode ser mínimo inicial), 30 FPS estáveis com frame time ~33 ms, 60 FPS em aparelho intermediário com ~16,7 ms, partida carregada em até 10s após assets locais, RTT regional desejado <80ms, 24 jogadores visíveis/simulados com estabilidade comprovada e 30 Hz servidor dentro do orçamento de 33,3ms/tick. Nunca atingir meta por cortar integridade competitiva. Medir em pelo menos um aparelho de entrada, um intermediário e um bom, sessões de 15–30 minutos para aquecimento e consumo. Documentar aparelhos, versão, resolução, qualidade, FPS p95/p99 frame time, RAM, thermal throttling, tamanho do APK/AAB, carga de servidor por partida.

- Modelos low-poly, geometria modular, atlases, texturas ETC2/ASTC quando suportadas com fallback, materiais compartilhados, iluminação pré-calculada, LOD, culling, meshes combinados por setor com critério, instancing, pooling de efeitos, limites para partículas/decais, sombras simples, render scale, sem reflexos/volumetria pesados por padrão. Reduzir draw calls; não usar efeitos que escondam elementos competitivos exclusivamente em qualidade baixa. UI em escala adequada.
- Carregamento de assets assíncrono quando suportado, loading visível, pré-carregar recursos pequenos, descarregar mapas, separar pacote base e mapas adicionais por manifest/version/hash/CDN na fase futura. Não incluir todos os mapas acabados no pacote base. Comprimir áudio e texturas. Não baixar assets inesperados durante rodada; verificar integridade. Evitar alocações por frame e RPC de alta frequência com objetos grandes. Validar servidor headless sem áudio/GPU.

## 12. Testes e aceitação da primeira vertical slice

Criar testes automatizados das regras puras e testes de integração headless. Se a engine permitir, usar script de testes sem serviços de terceiros ou framework leve aprovado; documentar como executá-lo. Testar:

- CORE único; dois jogadores tentando capturar simultaneamente; drop, pickup, instalação, roubo, cancelamento e recuperação de local inválido.
- Progresso de terminal 20s apenas em ticks válidos, pausa quando contestado, retomada, queda do portador; mesmo terminal não conta duas vezes; equipes não herdam autorização; central só após dois terminais; 30s de defesa e finalização única; timeout sem vencedor. Abertura de portão replicada e colisão atualizada.
- Validação de input, velocidade, tiro/cadência, munição, colisão, ações fora de alcance, cliente tentando escrever vitória/dano/objetivo; servidor rejeita eventos inválidos. Desconexão, reconexão, perda, atraso, jitter e build incompatível. Logs sem segredos.
- 2 processos clientes reais em LAN + servidor dedicado de dev, arena Duel funcional; depois core simulado com equipes reduzidas. Teste de carga sintético com 24 conexões (claramente distinguir bots/harness de 24 jogadores humanos), verificar CPU/RAM/tick e registrar limites. Não declarar produção pronta sem playtest real.
- UI: navegar do lobby a treino/partida e resultado; touch/mouse, proporções diferentes, estados de pausa/reconexão. Mobile build exportável apenas se SDK/template disponível; verificar no aparelho.
- Sem compras, saldo resgatável, pagamentos ou saques ativos; qualquer interface demo indica estado (sem valor real). Sem credenciais hardcoded. Verificar arquivo de licenças, assets originais e testes do backend.

## 13. Ordem obrigatória de implementação

**Fase 0 — Bootstrap e documentação:** inspecionar engine, criar projeto, input, cenas, scripts de bootstrap, documentação de regras e arquitetura, UI placeholder honesta, configuração mobile e testes unitários do estado CORE. Alvo: projeto abre e executa localmente.

**Fase 1 — Primeira vertical slice offline e jogável:** arena Duel greybox, personagem TPS, câmera, controles desktop/touch, 3 armas fictícias, hit/vida/recarga, HUD; bot claramente identificado apenas para treino. Sem backend obrigatório. Build/teste local. Não se limitar a mocks estáticos.

**Fase 2 — Multiplayer autoritativo mínimo:** servidor headless, 2 clientes em LAN, handshake de dev, input, snapshots, validação de combate, resultado e reconexão básica, scripts de execução, testes de adversarial inputs. Medir RTT e tick.

**Fase 3 — CORE WAR vertical slice completa:** Distrito Zero greybox, 1 CORE, 4 terminais, 2 centrais, 6 spawns, captura/carregamento/roubo, defesa 20s, comando 30s, portão dinâmico, UI e resultado; suporte para teste com duas equipes reduzidas e harness de 24 conexões. Não assumir que 24 humanos simultâneos já está validado.

**Fase 4 — Backend e operações:** lobby/autenticação real quando definido, matchmaking, sessões, resultado autorizado, ranking, perfis e torneos gratuitos, replay de eventos. Docker local e CI. Módulos e contratos testados, sem carteiras financeiras.

**Fase 5 — Conteúdo e produção:** arenas X2/X4, balanceamento, mais mapas, cosméticos e clãs; Android/iOS conforme SDK e testes de hardware; melhorar anti-cheat e observabilidade. Somente depois considerar escala, campeonatos com terceiros e requisitos regulatórios financeiros.

Comece Fase 0 e Fase 1 agora. Ao terminar, entregar: árvore de arquivos, instruções exatas para abrir o projeto, como jogar com teclado e toque, como iniciar testes, como gerar Android quando SDK disponível, status de testes reais e próximos passos. Continue nas fases seguintes quando os critérios de aceitação anteriores estiverem atendidos; se houver impedimento, explique-o e implemente o restante que não depender dele. Não tente entregar um jogo com qualidade de lançamento, servidores globais e competições financeiras numa única execução. O que importa é uma fundação executável e verificável.
