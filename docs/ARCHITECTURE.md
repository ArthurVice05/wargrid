# Arquitetura do protótipo

O nó arena compõe cenário, dois CharacterBody3D, câmera, entrada e som. port gera geometria com materiais compartilhados e caixas estáticas. fighter executa simulação a 30 Hz, cápsula, gravidade, raycast a partir dos olhos, dano por altura, recuo e dispersão por índice de tiro. Não há reserva finita no treino. O ombro deslocado mira no ponto projetado do raio. Som de tiro sintetizado. Sombras direcionais só no desktop. O alvo mobile de 30 FPS ainda exige medição.

## Protocolo duel-1

ENet UDP 27831, loopback por padrão. O primeiro e o segundo peer recebem slots distintos. A versão é negociada por RPC confiável no canal 1. Inputs no canal 0 sem retransmissão e ordenados incluem sequência, vetor, yaw, pitch e sete bits de ação. O servidor descarta sequência antiga, saltos grandes, valores não finitos, vetor acima de 1 e flags fora da faixa. Aplica no máximo um comando por jogador por tick. Após seis ticks sem input, neutraliza. A ordem de simulação alterna por rodada. Snapshots completos a 15 Hz omitem o adversário se o raio entre olhos estiver bloqueado. Resultado confiável no canal 1. O servidor decide colisão, vida, munição, acertos e placar. O cliente ainda aguarda o snapshot para mover. Sem rewind, predição, reconciliação ou interpolação de rede específica.

Somente desenvolvimento em rede confiável. Sem autenticação, proteção criptográfica de transporte, rate limit por IP, reserva segura de slot ou persistência. Ao desconectar, pausa e uma nova dupla inicia outra partida. Não exponha a porta à internet. Antes de produção, implementar identidade, autorização, reconexão por 30 s, expiração, controle de tráfego, logs persistentes, métricas e testes de atraso e perda. O backend de negócio futuro não recebe tiros.

## CORE WAR

core.gd é um domínio isolado em memória. O chamador fornece distância e visibilidade validadas, equipes vivas distintas na zona e candidato de remoção. Um portador ou uma instalação, remoção em 60 ticks, conexão em 600, comando em 900, empate em 12600. O sinal de portão B é lógico. Ainda faltam mapa, geometria do portão, posicionamento de queda no terminal, integração ao servidor, transporte com secundária, telemetria e persistência. O Duel é uma arena separada do mapa de 24 jogadores.

## Licenças

Código do projeto, modelos de caixas, materiais e áudio procedurais criados para este protótipo. As imagens conceituais não são distribuídas como assets. Godot 4.8 Standard utiliza MIT. Consulte GODOT-LICENSE.txt e GODOT-COPYRIGHT.txt nesta pasta. Manter os avisos da engine e componentes na distribuição final.