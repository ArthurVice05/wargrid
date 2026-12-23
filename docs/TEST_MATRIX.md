# Execução de 22/12/2026

| Etapa | Resultado | Evidência e limite |
|---|---|---|
| 0 | Passou | Godot Standard 4.8.stable.official.6b1d9928d importou o projeto. PASS CORE cobre exclusividade, alcance, recuperação inválida, remoção cancelada e roubo, contestação, duas conexões distintas, autorização por equipe, sinal B, defesa de 900 ticks, resultado único e empate em 12600 ticks. Domínio isolado. |
| 1 | Passou em PC | PASS DUEL com física nativa, dano, cadência, recarga, movimento limitado, parede, cobertura e consumo de munição nas três armas. Renderização OpenGL Compatibility na Radeon RX 580. Captura em preview.png. Não houve avaliação humana do balanceamento. |
| 1 • controles | Passou em simulação | PASS input + multitouch. Eventos sintéticos de movimento, arrasto, tiro e soltura em 1280, 1440 e 1600 por 720. Sem teste de notch ou aparelho. |
| 1 • Android | Exportado | APK debug de 55.514.424 bytes, pacote com.wargrid.cais03, mínimo API 24, alvo 36, ARM64 e ARMv7. apksigner verificou v2 e v3. ZIP íntegro e cena compilada presente. ADB sem aparelho. |
| 2 | Parcial | Servidor Windows headless e dois processos clientes Godot com tiro automatizado em loopback. Primeira tentativa teve erro de desconexão ao terminar. Após correção, os três processos concordaram em 3 × 1 e depois 2 × 3 sem erros. Validador recusou vetor excessivo, NaN, bits indevidos, slot inválido e sequência repetida. |
| 3–5 | Pendentes | Não há partida CORE WAR integrada, servidor Linux validado, backend, outros mapas ou competição. |

SHA-256 do APK de teste em D:/WargridDev/Wargrid/build/Wargrid.apk

```
158058A51BE59F5C04DE9BA287B7AE93D43FE91B5D1B3323B7016BCA4FFA23E3
```

## Próximas verificações

1. Instalar o APK em Android de entrada, intermediário e avançado. Testar área segura, perda de foco, controles e legibilidade. Medir 15–30 minutos de jogo por aparelho, tempo de carga, RAM, aquecimento e frame time p95/p99. Metas de 33,3 ms e 16,7 ms conforme aparelho, ainda sem medição.
2. Validar dois computadores na LAN e servidor Linux. Cobrir reconexão por identidade, perda, atraso, jitter, versão incompatível, limite de pacotes e resultado idempotente. Medir RTT, banda e tick p50/p95/p99. Não há validação de 24 conexões.
3. Integrar Distrito Zero com seis spawns, quatro terminais, duas centrais e portão B físico. Validar navegação, visibilidade, contestação, queda ao desconectar e sessão reduzida antes da carga sintética.