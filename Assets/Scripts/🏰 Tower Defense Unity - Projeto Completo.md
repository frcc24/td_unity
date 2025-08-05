# 🏰 Tower Defense Unity - Projeto Completo

Um jogo de Tower Defense completo desenvolvido em Unity com C#, incluindo sistema de torres, inimigos, projéteis, ondas e gerenciamento de jogo.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Características](#características)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Sistemas Implementados](#sistemas-implementados)
- [Como Usar](#como-usar)
- [Configuração](#configuração)
- [Scripts Principais](#scripts-principais)
- [Extensibilidade](#extensibilidade)
- [Requisitos](#requisitos)

## 🎯 Visão Geral

Este projeto implementa um jogo de Tower Defense completo com:

- **Objetivo**: Defender uma base contra ondas de inimigos usando torres estrategicamente posicionadas
- **Mecânica**: Colocar torres ao longo de um caminho fixo para eliminar inimigos
- **Progressão**: Sistema de ondas com dificuldade crescente
- **Recursos**: Sistema de moedas para comprar e melhorar torres

## ✨ Características

### 🏗️ Sistema de Torres
- **Torre Canhão**: Alto dano, baixa velocidade de ataque
- **Torre Flecha**: Baixo dano, alta velocidade de ataque
- Sistema de upgrade e venda
- Detecção automática de inimigos
- Configuração via ScriptableObjects

### 👾 Sistema de Inimigos
- **Inimigo Lento**: Alta vida, baixa velocidade
- **Inimigo Rápido**: Baixa vida, alta velocidade
- Sistema de movimento por waypoints
- Configuração flexível de atributos

### 🚀 Sistema de Projéteis
- **Projétil Canhão**: Projétil pesado com efeitos visuais
- **Projétil Flecha**: Projétil rápido e preciso
- Sistema de pooling para otimização
- Detecção de colisão e aplicação de dano

### 🌊 Sistema de Ondas
- Configuração de ondas via ScriptableObjects
- Spawn automático de inimigos
- Sistema de boss
- Dificuldade progressiva

### 🎮 Gerenciamento de Jogo
- Sistema de vidas e moedas
- Estados de jogo (Menu, Jogando, Pausado, Game Over)
- Sistema de pontuação
- Save/Load automático

### 🖥️ Interface de Usuário
- HUD completo com informações do jogo
- Menu de seleção de torres
- Painéis de pausa e game over
- Sistema de notificações

## 📁 Estrutura do Projeto

```
TowerDefenseUnity/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/           # Interfaces, enums, utilitários
│   │   │   ├── IDano.cs
│   │   │   ├── IDestrutivel.cs
│   │   │   ├── Enums.cs
│   │   │   ├── Utils.cs
│   │   │   ├── ObjectPool.cs
│   │   │   ├── EventManager.cs
│   │   │   └── SaveSystem.cs
│   │   ├── Game/           # Game loop, controladores
│   │   │   ├── GameManager.cs
│   │   │   ├── SpawnerInimigos.cs
│   │   │   └── TowerPlacementController.cs
│   │   ├── Inimigos/       # Scripts de inimigos
│   │   │   ├── InimigoBase.cs
│   │   │   ├── InimigoLento.cs
│   │   │   └── InimigoRapido.cs
│   │   ├── Torres/         # Lógica de torres
│   │   │   ├── TorreBase.cs
│   │   │   ├── TorreCanhao.cs
│   │   │   ├── TorreFlecha.cs
│   │   │   └── CameraShake.cs
│   │   ├── Projeteis/      # Scripts de projéteis
│   │   │   ├── ProjetilBase.cs
│   │   │   ├── ProjetilCanhao.cs
│   │   │   └── ProjetilFlecha.cs
│   │   ├── UI/             # Interface do usuário
│   │   │   └── UIManager.cs
│   │   └── Data/           # ScriptableObjects
│   │       ├── TorreConfig.cs
│   │       ├── InimigoConfig.cs
│   │       └── WaveConfig.cs
│   ├── Prefabs/
│   │   ├── Inimigos/
│   │   ├── Torres/
│   │   └── Projeteis/
│   ├── Art/
│   ├── Audio/
│   └── Scenes/
```

## 🔧 Sistemas Implementados

### 1. Sistema de Torres
- **TorreBase**: Classe base com detecção de inimigos e lógica de ataque
- **Configuração**: ScriptableObjects para fácil balanceamento
- **Upgrade**: Sistema de melhoria de torres
- **Placement**: Controlador para posicionamento estratégico

### 2. Sistema de Inimigos
- **Movimento**: Sistema de waypoints para navegação
- **Vida**: Sistema de HP com barra de vida
- **Recompensas**: Moedas ao derrotar inimigos
- **Tipos**: Diferentes classes com características únicas

### 3. Sistema de Projéteis
- **Pooling**: Otimização de performance com object pooling
- **Física**: Movimento realista com velocidade configurável
- **Dano**: Sistema de aplicação de dano aos inimigos
- **Efeitos**: Suporte a efeitos visuais e sonoros

### 4. Sistema de Ondas
- **Configuração**: Ondas definidas via ScriptableObjects
- **Progressão**: Dificuldade crescente automática
- **Boss**: Suporte a inimigos especiais
- **Timing**: Controle preciso de spawn e intervalos

### 5. Gerenciamento
- **GameManager**: Controlador central do jogo
- **Estados**: Máquina de estados para fluxo do jogo
- **Recursos**: Sistema de moedas e vidas
- **Persistência**: Save/Load de progresso

### 6. Utilitários
- **ObjectPool**: Sistema de pooling para performance
- **EventManager**: Sistema de eventos desacoplado
- **SaveSystem**: Persistência de dados
- **Utils**: Funções utilitárias diversas

## 🚀 Como Usar

### 1. Configuração Inicial
1. Importe todos os scripts para o projeto Unity
2. Configure as layers para inimigos, torres e terreno
3. Crie os prefabs baseados nos scripts fornecidos
4. Configure os ScriptableObjects de torres, inimigos e ondas

### 2. Setup da Cena
1. Crie um GameObject vazio para o GameManager
2. Adicione o SpawnerInimigos e configure o caminho
3. Configure a UI com os elementos necessários
4. Adicione o TowerPlacementController

### 3. Configuração de Prefabs
1. **Torres**: Adicione TorreBase ou subclasses aos prefabs
2. **Inimigos**: Configure InimigoBase com Rigidbody2D e Collider2D
3. **Projéteis**: Adicione ProjetilBase com Rigidbody2D

### 4. ScriptableObjects
1. Crie TorreConfig para cada tipo de torre
2. Configure InimigoConfig para cada tipo de inimigo
3. Defina WaveConfig para as ondas do jogo

## ⚙️ Configuração

### Layers Recomendadas
- **Layer 7**: Terreno válido para torres
- **Layer 8**: Obstáculos
- **Layer 9**: Inimigos
- **Layer 10**: Torres
- **Layer 11**: Projéteis

### Tags Necessárias
- **"Enemy"**: Para inimigos
- **"Tower"**: Para torres
- **"Projectile"**: Para projéteis
- **"Caminho"**: Para waypoints do caminho

### Configurações de Física
- Configure as collision layers para evitar colisões desnecessárias
- Projéteis devem colidir apenas com inimigos
- Inimigos não devem colidir entre si

## 📜 Scripts Principais

### Core
- **Enums.cs**: Enumerações do jogo (TipoTorre, TipoInimigo, EstadoJogo)
- **IDano.cs**: Interface para objetos que causam dano
- **IDestrutivel.cs**: Interface para objetos que podem ser destruídos
- **Utils.cs**: Funções utilitárias (distância, formatação, etc.)

### Game
- **GameManager.cs**: Gerenciador principal do jogo
- **SpawnerInimigos.cs**: Controlador de spawn de ondas
- **TowerPlacementController.cs**: Sistema de colocação de torres

### Torres
- **TorreBase.cs**: Classe base para todas as torres
- **TorreCanhao.cs**: Torre de alto dano
- **TorreFlecha.cs**: Torre de alta velocidade

### Inimigos
- **InimigoBase.cs**: Classe base para todos os inimigos
- **InimigoLento.cs**: Inimigo tanque
- **InimigoRapido.cs**: Inimigo veloz

### Projéteis
- **ProjetilBase.cs**: Classe base para projéteis
- **ProjetilCanhao.cs**: Projétil pesado
- **ProjetilFlecha.cs**: Projétil rápido

## 🔄 Extensibilidade

### Adicionando Novas Torres
1. Crie uma nova classe herdando de `TorreBase`
2. Implemente os métodos virtuais necessários
3. Crie um TorreConfig correspondente
4. Adicione o tipo ao enum `TipoTorre`

### Adicionando Novos Inimigos
1. Crie uma classe herdando de `InimigoBase`
2. Configure os atributos específicos
3. Crie um InimigoConfig correspondente
4. Adicione ao enum `TipoInimigo`

### Adicionando Novos Projéteis
1. Herde de `ProjetilBase`
2. Implemente comportamentos específicos
3. Configure no sistema de pooling
4. Associe às torres correspondentes

### Sistema de Efeitos
- Implemente `IDano` para efeitos de dano
- Use o EventManager para comunicação
- Aproveite o ObjectPool para performance

## 📋 Requisitos

### Unity
- **Versão**: Unity 2021.3 LTS ou superior
- **Plataforma**: 2D
- **Rendering**: Universal Render Pipeline (opcional)

### Dependências
- **TextMeshPro**: Para UI avançada
- **2D Physics**: Para colisões
- **Audio**: Para efeitos sonoros

### Performance
- Object Pooling implementado para projéteis
- Sistema de eventos desacoplado
- Otimizações de rendering para mobile

## 🎮 Controles

### Teclado
- **ESC**: Pausar/Retomar jogo
- **1, 2, 3**: Velocidade do jogo (1x, 2x, 3x)
- **T**: Toggle painel de torres
- **Q**: Selecionar Torre Canhão
- **W**: Selecionar Torre Flecha

### Mouse
- **Clique Esquerdo**: Colocar torre / Selecionar torre
- **Clique Direito**: Cancelar seleção

## 🏆 Características Avançadas

### Sistema de Save
- Progresso automático
- Estatísticas persistentes
- Configurações do jogador

### Sistema de Eventos
- Comunicação desacoplada
- Fácil extensão
- Debug facilitado

### Object Pooling
- Performance otimizada
- Redução de garbage collection
- Configuração flexível

### Audio
- Efeitos sonoros
- Música de fundo
- Controle de volume

## 🐛 Debug e Testes

### Gizmos
- Visualização de alcance das torres
- Caminho dos inimigos
- Áreas de spawn

### Logs
- Estados do jogo
- Eventos importantes
- Erros de configuração

### Estatísticas
- Performance em tempo real
- Contadores de objetos
- Métricas de jogo

---

**Desenvolvido para Unity 2021.3 LTS+**  
**Linguagem: C#**  
**Arquitetura: Modular e Extensível**  
**Performance: Otimizada para Mobile**

