# Totolyto Addons

Addon para o [Lotus](https://github.com/Lotus-AU/LotusContinued) (mod de Among Us), baseado no [SampleLotusAddon](https://github.com/Lotus-AU/SampleLotusAddon).

## Roles

### 🎤 Hatsune Miku (Tripulante)
Ela canta.
- **Cantar (botão de pet):** começa um show. Enquanto ela canta, **ninguém perto dela pode ser morto** (o ataque falha e aparece o escudo).
- Número de shows, cooldown, duração e alcance são configuráveis.
- Nas reuniões ela manda uma musiquinha no chat (dá pra desligar).

### 🤡 Totolyto (Neutro)
É burro e trola.
- **Trolar (botão de pet):** pega o jogador mais perto e teleporta ele pra uma vent aleatória do mapa.
- **Burro:** tem uma chance (configurável) do voto dele ir pra outra pessoa aleatória. Ele recebe um aviso no chat.
- Nas reuniões ele fala alguma besteira no chat.
- **Vitória:** se for expulso na votação, ele ganha sozinho (opcional).

## Como compilar
1. Abra o `TotolytoAddons.csproj` e troque `AmongUsDirectory` pelo caminho da sua pasta do Among Us com o Lotus instalado.
2. Rode `dotnet build`.
3. Em Debug, a DLL é copiada sozinha pra `<AmongUs>/addons/`. Senão, copie `bin/Debug/net6.0/TotolytoAddons.dll` pra essa pasta.
