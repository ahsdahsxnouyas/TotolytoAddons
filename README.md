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

### 📚 Yuri (Impostor)
Ele não mata: ele bota as pessoas de **recuperação**.
- **Botão de matar:** em vez de matar, bota o alvo de recuperação. Aparece "📚 RECUPERAÇÃO" no nome dele (pro Yuri e pra vítima, ou pra todo mundo, se configurado).
- Quem está de recuperação passa a próxima reunião **estudando e não pode votar**.
- Se a pessoa pegar recuperação muitas vezes (padrão: 3), ela **reprova** e morre.
- Proteções (Medic, Miku cantando etc.) bloqueiam a recuperação.

### 🔪 Larper (Tripulante)
Tem botão de kill... mas só faz a animação. Não mata ninguém. Super inútil kkk.
- **Botão de kill:** faz a animação (o alvo toma escudo), reseta o cooldown e não acontece nada.
- Ele recebe "Você \"matou\" X! ...só que não." e o alvo pode receber um aviso de que foi só larp (configurável).
- Fora isso é tripulante normal: faz tasks, vota e ganha com a crew.

### 💸 IMPOSTOr (Impostor)
Ao invés de matar, ele cobra **imposto**. (No código a classe se chama `Cobrador`, pra não confundir com a classe `Impostor` do Lotus.)
- **Botão de kill:** cobra imposto do alvo (só a animação, ninguém morre) e ganha R$1. Só dá pra taxar cada pessoa uma vez por rodada.
- **Imposto de voto:** na reunião seguinte, quem pagou imposto perde o voto e o IMPOSTOr ganha +1 voto por cada um (configurável).
- **Faca:** com R$ suficiente (padrão: 3), o próximo kill é de verdade e gasta o dinheiro. Se colocar 0, ele nunca mata.
- Proteções (Medic, Miku cantando etc.) bloqueiam a cobrança.

## Como compilar
1. Abra o `TotolytoAddons.csproj` e troque `AmongUsDirectory` pelo caminho da sua pasta do Among Us com o Lotus instalado.
2. Rode `dotnet build`.
3. Em Debug, a DLL é copiada sozinha pra `<AmongUs>/addons/`. Senão, copie `bin/Debug/net6.0/TotolytoAddons.dll` pra essa pasta.
