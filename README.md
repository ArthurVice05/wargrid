# WARGRID • Cais 03

Protótipo de duelo em terceira pessoa para Android horizontal e Windows. Godot Standard 4.8.stable.official.6b1d9928d, GDScript e Compatibility. O documento mestre condiciona a alternativa Unity a autorização específica. Só existe a implementação Godot.

## Jogar neste PC

Abra Jogar.cmd. Para editar, abra Editar.cmd e pressione F5. Também é possível importar game/project.godot no Godot Standard 4.8. Os atalhos usam o executável instalado em D:/WargridDev/engine. Não é preciso ter conta ou iniciar servidor para treinar.

Clique, toque ou pressione Enter para começar. Elimine o bot vermelho em até 45 segundos. O primeiro a três pontos vence ou vale o placar depois de cinco rodadas. Se o tempo acabar, ninguém pontua naquela rodada. Um empate no placar final permanece empate. Toque de novo para reiniciar.

| Ação | PC | Android |
|---|---|---|
| Mover e olhar | WASD e mouse | Analógico à esquerda e arrasto à direita |
| Atirar e mirar | Botões esquerdo e direito | TIRO e MIRA |
| Correr e agachar | Shift e C mantidos | CORRE e BAIXO mantidos |
| Saltar | Espaço | PULO |
| Trocar arma e recarregar | Q e R | ARMA e REC |
| Trocar ombro | F | Ainda indisponível |
| Soltar mouse | Esc | — |

Armas disponíveis em sequência são o rifle TRGL-7, a pistola VPR-9 e a submetralhadora VLT-9. A marca âmbar na mira confirma acerto. O treino usa reserva ilimitada e recarga automática ao esvaziar.

## Arquivos

- game/project.godot, arena.tscn e arena.gd iniciam o jogo.
- game/port.gd, fighter.gd e pad.gd implementam arena, operador e HUD.
- game/duel_net.gd mantém o transporte de desenvolvimento.
- game/core.gd guarda as regras isoladas do CORE.
- game/test_core.gd, test_input.gd e tests/ cobrem regras e integração.
- game/export_presets.cfg configura o APK.
- docs/ reúne arquitetura, licenças, limites e testes.
- preview.png é uma captura do jogo em execução.

## Testar no PowerShell na raiz do repositório

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\tests\check.ps1
powershell.exe -ExecutionPolicy Bypass -File .\tests\network.ps1
```

Para jogar em dois processos, execute a primeira linha abaixo em cada terminal. Use a segunda em um terminal e a terceira em dois outros. Para uma LAN privada, substitua 127.0.0.1 nos três comandos pelo IPv4 do servidor. A partida começa quando o segundo cliente entra. Para outra partida, reinicie os processos.

```powershell
$g='D:/WargridDev/engine/Godot_v4.8-stable_win64_console.exe'
& $g --headless --path game -- --server --ip=127.0.0.1 --port=27831
& $g --path game -- --client --ip=127.0.0.1 --port=27831
```

## Android

Use os templates Standard 4.8 estáveis, JDK 17, Android SDK Platform 36, Build Tools 36.1.0, Platform Tools e Command-line Tools. O editor portátil deste PC já tem os caminhos configurados. Em outra máquina, ajuste os caminhos Java e Android nas configurações de exportação do editor. Com o aparelho autorizado para depuração USB, a última linha instala o APK de desenvolvimento.

```powershell
$env:JAVA_HOME='D:/WargridDev/jdk-17.0.21.1+2'
$env:Path="$env:JAVA_HOME/bin;$env:Path"
New-Item -ItemType Directory -Force build | Out-Null
& 'D:/WargridDev/engine/Godot_v4.8-stable_win64_console.exe' --headless --path game --export-debug Android ../build/Wargrid.apk
& 'D:/WargridDev/engine/editor_data/android-sdk/platform-tools/adb.exe' install -r build/Wargrid.apk
```

O APK entra no treino offline. O teste de rede usa argumentos de linha de comando no desktop. Sem pagamentos, ranking, contas ou publicação. Veja docs/TEST_MATRIX.md para limites e próximos passos.