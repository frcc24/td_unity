# 🛠️ Guia de Configuração - Tower Defense Unity

Este guia detalha como configurar o projeto Tower Defense no Unity Editor.

## 📋 Pré-requisitos

- Unity 2021.3 LTS ou superior
- Conhecimento básico do Unity Editor
- TextMeshPro instalado (Window > TextMeshPro > Import TMP Essential Resources)

## 🎯 Configuração Inicial

### 1. Importação dos Scripts

1. Copie toda a pasta `Scripts` para `Assets/Scripts` no seu projeto Unity
2. Aguarde a compilação dos scripts
3. Verifique se não há erros no Console

### 2. Configuração de Layers

Vá em **Edit > Project Settings > Tags and Layers** e configure:

```
Layer 7: TerrenoValido
Layer 8: Obstaculos  
Layer 9: Inimigos
Layer 10: Torres
Layer 11: Projeteis
```

### 3. Configuração de Tags

Adicione as seguintes tags em **Edit > Project Settings > Tags and Layers**:

```
Enemy
Tower
Projectile
Caminho
```

### 4. Configuração de Physics2D

Em **Edit > Project Settings > Physics2D**, configure a **Layer Collision Matrix**:

- **Inimigos** não colidem com **Inimigos**
- **Torres** não colidem com **Torres**
- **Projéteis** colidem apenas com **Inimigos**
- **TerrenoValido** colide com **Torres** (para placement)

## 🏗️ Criação de Prefabs

### Torre Canhão

1. Crie um GameObject vazio: `TorreCanhao`
2. Adicione componentes:
   - `SpriteRenderer` (sprite da torre)
   - `CircleCollider2D` (IsTrigger = false)
   - `TorreCanhao` script
   - `AudioSource`
3. Configure Layer: `Torres`
4. Configure Tag: `Tower`
5. Crie um child object `PontoDisparo` para origem dos projéteis
6. Salve como prefab em `Assets/Prefabs/Torres/`

### Torre Flecha

1. Crie um GameObject vazio: `TorreFlecha`
2. Adicione componentes:
   - `SpriteRenderer` (sprite da torre)
   - `CircleCollider2D` (IsTrigger = false)
   - `TorreFlecha` script
   - `AudioSource`
3. Configure Layer: `Torres`
4. Configure Tag: `Tower`
5. Crie um child object `PontoDisparo`
6. Salve como prefab em `Assets/Prefabs/Torres/`

### Inimigo Lento

1. Crie um GameObject: `InimigoLento`
2. Adicione componentes:
   - `SpriteRenderer` (sprite do inimigo)
   - `Rigidbody2D` (Gravity Scale = 0, Freeze Rotation Z)
   - `CapsuleCollider2D` (IsTrigger = false)
   - `InimigoLento` script
3. Configure Layer: `Inimigos`
4. Configure Tag: `Enemy`
5. Crie child objects:
   - `BarraVida` (UI Canvas com Slider)
   - `EfeitosVisuais` (para partículas)
6. Salve como prefab em `Assets/Prefabs/Inimigos/`

### Inimigo Rápido

1. Siga os mesmos passos do Inimigo Lento
2. Use sprite diferente
3. Salve como `InimigoRapido`

### Projétil Canhão

1. Crie um GameObject: `ProjetilCanhao`
2. Adicione componentes:
   - `SpriteRenderer` (sprite do projétil)
   - `Rigidbody2D` (Gravity Scale = 0)
   - `CircleCollider2D` (IsTrigger = true)
   - `ProjetilCanhao` script
3. Configure Layer: `Projeteis`
4. Configure Tag: `Projectile`
5. Adicione `TrailRenderer` para efeito visual
6. Salve como prefab em `Assets/Prefabs/Projeteis/`

### Projétil Flecha

1. Siga os mesmos passos do Projétil Canhão
2. Use sprite de flecha
3. Configure velocidade maior
4. Salve como `ProjetilFlecha`

## 📊 Criação de ScriptableObjects

### Torre Configs

1. **Assets > Create > Tower Defense > Torre Config**
2. Configure para Torre Canhão:
   ```
   Nome Torre: "Canhão"
   Tipo Torre: Canhao
   Prefab Torre: (arraste o prefab TorreCanhao)
   Prefab Projetil: (arraste o prefab ProjetilCanhao)
   Custo: 100
   Valor Venda: 50
   Dano: 50
   Alcance: 3.0
   Fire Rate: 1.0
   ```

3. Configure para Torre Flecha:
   ```
   Nome Torre: "Flecha"
   Tipo Torre: Flecha
   Prefab Torre: (arraste o prefab TorreFlecha)
   Prefab Projetil: (arraste o prefab ProjetilFlecha)
   Custo: 50
   Valor Venda: 25
   Dano: 20
   Alcance: 2.5
   Fire Rate: 3.0
   ```

### Inimigo Configs

1. **Assets > Create > Tower Defense > Inimigo Config**
2. Configure para Inimigo Lento:
   ```
   Nome Inimigo: "Tanque"
   Tipo Inimigo: Lento
   Prefab Inimigo: (arraste o prefab InimigoLento)
   Vida Maxima: 100
   Velocidade: 1.0
   Recompensa: 20
   ```

3. Configure para Inimigo Rápido:
   ```
   Nome Inimigo: "Corredor"
   Tipo Inimigo: Rapido
   Prefab Inimigo: (arraste o prefab InimigoRapido)
   Vida Maxima: 30
   Velocidade: 3.0
   Recompensa: 15
   ```

### Wave Configs

1. **Assets > Create > Tower Defense > Wave Config**
2. Configure Wave 1:
   ```
   Nome Wave: "Wave 1"
   Numero Wave: 1
   Tempo Preparacao: 3.0
   Intervalo Entre Ondas: 5.0
   Bonus Completar Wave: 50
   
   Inimigos:
   - Inimigo Config: InimigoLento
     Quantidade: 5
     Delay Spawn: 0
     Intervalo Spawn: 2.0
     Multiplicador Vida: 1.0
     Multiplicador Velocidade: 1.0
     Multiplicador Recompensa: 1.0
   ```

## 🎮 Configuração da Cena

### 1. Criação do Caminho

1. Crie um GameObject vazio: `Caminho`
2. Configure Tag: `Caminho`
3. Crie child objects para waypoints: `Waypoint_01`, `Waypoint_02`, etc.
4. Posicione os waypoints formando o caminho desejado
5. Use Gizmos para visualizar (opcional)

### 2. Terreno

1. Crie sprites para áreas válidas de colocação de torres
2. Configure Layer: `TerrenoValido`
3. Adicione `Collider2D` nas áreas válidas

### 3. GameManager Setup

1. Crie um GameObject vazio: `GameManager`
2. Adicione o script `GameManager`
3. Configure as referências:
   - Spawner Inimigos
   - UI Manager
   - Tower Placement Controller
4. Configure valores iniciais (vidas, moedas)

### 4. Spawner Setup

1. Crie um GameObject: `SpawnerInimigos`
2. Adicione o script `SpawnerInimigos`
3. Configure:
   - Ondas: (arraste os WaveConfigs criados)
   - Ponto Spawn: (primeiro waypoint)
   - Caminho: (todos os waypoints em ordem)
   - Layer Terreno Valido
   - Layer Obstaculos

### 5. Tower Placement Setup

1. Crie um GameObject: `TowerPlacementController`
2. Adicione o script `TowerPlacementController`
3. Configure:
   - Configs Torres: (arraste os TorreConfigs)
   - Layer Terreno Valido
   - Layer Obstaculos
   - Materiais de preview
   - Prefab Indicador Alcance

## 🖥️ Configuração da UI

### Canvas Principal

1. Crie um Canvas: `UI_Main`
2. Configure Canvas Scaler para Scale With Screen Size
3. Reference Resolution: 1920x1080

### HUD

Crie os seguintes elementos UI:

```
UI_Main/
├── HUD/
│   ├── TopPanel/
│   │   ├── VidasText (TextMeshPro)
│   │   ├── MoedasText (TextMeshPro)
│   │   ├── WaveText (TextMeshPro)
│   │   └── PontuacaoText (TextMeshPro)
│   ├── ControlPanel/
│   │   ├── BotaoPausar (Button)
│   │   ├── BotaoVelocidade1x (Button)
│   │   ├── BotaoVelocidade2x (Button)
│   │   └── BotaoVelocidade3x (Button)
│   └── TowerPanel/
│       ├── BotaoTorreCanhao (Button)
│       ├── BotaoTorreFlecha (Button)
│       ├── CustoTorreCanhao (TextMeshPro)
│       └── CustoTorreFlecha (TextMeshPro)
```

### Painéis de Estado

```
UI_Main/
├── PainelMenu/
├── PainelPausa/
├── PainelGameOver/
├── PainelVitoria/
└── PainelNotificacao/
```

### UI Manager Setup

1. Adicione `UIManager` script ao Canvas
2. Configure todas as referências dos elementos UI
3. Conecte os botões aos métodos apropriados

## 🔧 Configurações Finais

### Audio

1. Importe clips de áudio
2. Configure AudioSource nos prefabs
3. Ajuste volumes e configurações 3D

### Efeitos Visuais

1. Configure Particle Systems para:
   - Explosões de projéteis
   - Morte de inimigos
   - Colocação de torres
2. Configure Trail Renderers nos projéteis

### Object Pool

1. Crie um GameObject: `ObjectPool`
2. Adicione o script `ObjectPool`
3. Configure pools para:
   - Projéteis
   - Efeitos de partículas
   - Números de dano (opcional)

### Event Manager

1. Crie um GameObject: `EventManager`
2. Adicione o script `EventManager`
3. Configure como DontDestroyOnLoad

## ✅ Teste e Validação

### Checklist de Teste

- [ ] Torres podem ser colocadas em áreas válidas
- [ ] Torres detectam e atacam inimigos
- [ ] Projéteis causam dano aos inimigos
- [ ] Inimigos seguem o caminho corretamente
- [ ] Sistema de vidas funciona
- [ ] Sistema de moedas funciona
- [ ] Ondas spawnam corretamente
- [ ] UI atualiza corretamente
- [ ] Game Over funciona
- [ ] Vitória funciona
- [ ] Save/Load funciona

### Debug

1. Ative Gizmos na Scene View
2. Verifique logs no Console
3. Use o Profiler para performance
4. Teste em diferentes resoluções

## 🚀 Otimização

### Performance

1. Configure Object Pooling para todos os objetos frequentes
2. Use Sprite Atlas para reduzir draw calls
3. Otimize colliders (use formas simples)
4. Configure Quality Settings apropriadas

### Mobile

1. Configure Input para touch
2. Ajuste UI para diferentes resoluções
3. Otimize shaders para mobile
4. Configure build settings para plataforma alvo

## 📝 Notas Importantes

- Sempre teste após cada configuração
- Mantenha prefabs organizados
- Use naming conventions consistentes
- Documente mudanças importantes
- Faça backup antes de grandes alterações

---

**Este guia cobre a configuração básica. Consulte o README.md para informações detalhadas sobre extensibilidade e customização.**

