# 🏗️ Arquitetura do Sistema - Tower Defense Unity

Este documento detalha a arquitetura e design patterns utilizados no projeto Tower Defense.

## 📋 Visão Geral da Arquitetura

O projeto segue uma arquitetura modular baseada em componentes, utilizando princípios SOLID e design patterns para garantir escalabilidade e manutenibilidade.

### Princípios Fundamentais

- **Separação de Responsabilidades**: Cada classe tem uma responsabilidade específica
- **Baixo Acoplamento**: Componentes independentes comunicam-se via eventos
- **Alta Coesão**: Funcionalidades relacionadas agrupadas logicamente
- **Extensibilidade**: Fácil adição de novos tipos de torres, inimigos e funcionalidades

## 🏛️ Estrutura de Camadas

```
┌─────────────────────────────────────┐
│              UI Layer               │ ← Interface do Usuário
├─────────────────────────────────────┤
│           Game Layer                │ ← Lógica de Jogo
├─────────────────────────────────────┤
│          Entity Layer               │ ← Torres, Inimigos, Projéteis
├─────────────────────────────────────┤
│           Core Layer                │ ← Sistemas Base e Utilitários
├─────────────────────────────────────┤
│           Data Layer                │ ← Configurações e Persistência
└─────────────────────────────────────┘
```

## 🔧 Design Patterns Implementados

### 1. Singleton Pattern
**Usado em**: GameManager, EventManager, ObjectPool

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
```

**Benefícios**:
- Acesso global aos gerenciadores principais
- Garantia de única instância
- Persistência entre cenas

### 2. Observer Pattern (Event System)
**Usado em**: EventManager, GameManager eventos

```csharp
public class EventManager : MonoBehaviour
{
    private Dictionary<string, Action> eventDictionary;
    
    public void StartListening(string eventName, Action listener)
    {
        // Implementação do observer
    }
    
    public void TriggerEvent(string eventName)
    {
        // Notifica todos os observers
    }
}
```

**Benefícios**:
- Comunicação desacoplada entre componentes
- Fácil adição de novos listeners
- Redução de dependências diretas

### 3. Object Pool Pattern
**Usado em**: Projéteis, Efeitos Visuais

```csharp
public class ObjectPool : MonoBehaviour
{
    private Dictionary<string, Queue<GameObject>> poolDictionary;
    
    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        // Reutiliza objetos existentes
    }
    
    public void ReturnToPool(string tag, GameObject objectToReturn)
    {
        // Retorna objeto para reutilização
    }
}
```

**Benefícios**:
- Redução de garbage collection
- Melhor performance
- Controle de memória

### 4. Strategy Pattern
**Usado em**: Diferentes tipos de torres e inimigos

```csharp
public abstract class TorreBase : MonoBehaviour
{
    protected virtual void DetectarInimigo() { }
    protected virtual void Atirar() { }
    protected virtual void AtualizarCooldown() { }
}

public class TorreCanhao : TorreBase
{
    protected override void Atirar()
    {
        // Estratégia específica do canhão
    }
}
```

**Benefícios**:
- Fácil adição de novos tipos
- Comportamentos intercambiáveis
- Código reutilizável

### 5. Template Method Pattern
**Usado em**: Classes base (TorreBase, InimigoBase, ProjetilBase)

```csharp
public abstract class InimigoBase : MonoBehaviour
{
    // Template method
    public void InicializarInimigo()
    {
        ConfigurarAtributos();
        ConfigurarMovimento();
        ConfigurarVisuais();
        IniciarComportamento();
    }
    
    protected abstract void ConfigurarAtributos();
    protected virtual void ConfigurarMovimento() { }
    protected virtual void ConfigurarVisuais() { }
}
```

**Benefícios**:
- Estrutura consistente
- Pontos de extensão definidos
- Reutilização de código comum

### 6. Factory Pattern (Implícito)
**Usado em**: SpawnerInimigos, TowerPlacementController

```csharp
public class SpawnerInimigos : MonoBehaviour
{
    private void SpawnarInimigo(InimigoConfig config, float multVida, float multVelocidade, float multRecompensa)
    {
        GameObject inimigo = Instantiate(config.prefabInimigo, posicaoSpawn, Quaternion.identity);
        // Configuração específica baseada no tipo
    }
}
```

**Benefícios**:
- Criação centralizada de objetos
- Configuração consistente
- Fácil manutenção

## 🔗 Fluxo de Comunicação

### 1. Inicialização do Jogo
```
GameManager.Awake()
    ↓
GameManager.Start()
    ↓
InicializarJogo()
    ↓
ConfigurarEventos()
    ↓
EstadoJogo.Menu
```

### 2. Início de uma Wave
```
UIManager.IniciarJogo()
    ↓
GameManager.IniciarJogo()
    ↓
SpawnerInimigos.IniciarWaves()
    ↓
ExecutarWave(WaveConfig)
    ↓
SpawnarGrupoInimigos()
```

### 3. Colocação de Torre
```
UIManager.SelecionarTorre()
    ↓
TowerPlacementController.SelecionarTorre()
    ↓
Input.MouseClick
    ↓
TentarColocarTorre()
    ↓
GameManager.RegistrarTorreColocada()
```

### 4. Combate
```
TorreBase.DetectarInimigo()
    ↓
TorreBase.Atirar()
    ↓
ObjectPool.SpawnFromPool(Projétil)
    ↓
ProjetilBase.OnTriggerEnter2D()
    ↓
InimigoBase.ReceberDano()
    ↓
EventManager.TriggerEvent("EnemyKilled")
```

## 📊 Diagrama de Classes Principais

```
GameManager
├── SpawnerInimigos
├── UIManager
└── TowerPlacementController

TorreBase (Abstract)
├── TorreCanhao
└── TorreFlecha

InimigoBase (Abstract)
├── InimigoLento
└── InimigoRapido

ProjetilBase (Abstract)
├── ProjetilCanhao
└── ProjetilFlecha

ScriptableObject
├── TorreConfig
├── InimigoConfig
└── WaveConfig
```

## 🔄 Ciclo de Vida dos Objetos

### Torres
1. **Criação**: TowerPlacementController.ColocarTorre()
2. **Inicialização**: TorreBase.Start()
3. **Execução**: TorreBase.Update() → DetectarInimigo() → Atirar()
4. **Destruição**: TowerPlacementController.VenderTorre()

### Inimigos
1. **Spawn**: SpawnerInimigos.SpawnarInimigo()
2. **Inicialização**: InimigoBase.Start() → DefinirCaminho()
3. **Movimento**: InimigoBase.Update() → MoverParaProximoWaypoint()
4. **Morte**: InimigoBase.Morrer() → GameManager.RegistrarInimigoDerrota()

### Projéteis
1. **Spawn**: ObjectPool.SpawnFromPool()
2. **Movimento**: ProjetilBase.Update() → MoverParaAlvo()
3. **Colisão**: ProjetilBase.OnTriggerEnter2D() → AplicarDano()
4. **Retorno**: ObjectPool.ReturnToPool()

## 🎯 Interfaces e Contratos

### IDano
```csharp
public interface IDano
{
    int ObterDano();
    void AplicarDano(IDestrutivel alvo);
}
```

### IDestrutivel
```csharp
public interface IDestrutivel
{
    void ReceberDano(int quantidade);
    bool EstaVivo();
    void Morrer();
}
```

### IPoolable
```csharp
public interface IPoolable
{
    void OnObjectSpawn();
    void OnObjectReturn();
}
```

## 📈 Escalabilidade e Extensibilidade

### Adicionando Novos Tipos de Torre

1. **Criar Script**: Herdar de `TorreBase`
2. **Implementar Métodos**: Override dos métodos virtuais
3. **Criar Config**: Novo `TorreConfig` ScriptableObject
4. **Atualizar Enum**: Adicionar ao `TipoTorre`
5. **Configurar UI**: Adicionar botão no `UIManager`

### Adicionando Novos Sistemas

1. **Criar Namespace**: Organizar em namespace apropriado
2. **Implementar Interfaces**: Usar interfaces existentes quando possível
3. **Registrar Eventos**: Usar `EventManager` para comunicação
4. **Configurar Pool**: Adicionar ao `ObjectPool` se necessário

### Adicionando Novos Estados de Jogo

1. **Atualizar Enum**: Adicionar ao `EstadoJogo`
2. **Implementar Lógica**: No `GameManager`
3. **Atualizar UI**: No `UIManager`
4. **Configurar Transições**: Entre estados

## 🔧 Configuração e Dados

### ScriptableObjects
- **Vantagens**: Configuração visual, serialização automática, reutilização
- **Uso**: Configurações de torres, inimigos, waves
- **Localização**: `Assets/Scripts/Data/`

### Sistema de Save
- **Formato**: JSON via `JsonUtility`
- **Localização**: `Application.persistentDataPath`
- **Dados**: Progresso, configurações, estatísticas

### Configurações de Jogo
- **Layers**: Separação lógica de objetos
- **Tags**: Identificação rápida
- **Physics**: Matriz de colisão otimizada

## 🚀 Otimizações Implementadas

### Performance
- **Object Pooling**: Reduz garbage collection
- **Event System**: Evita polling constante
- **Layer Masks**: Otimiza detecção de colisão
- **Coroutines**: Para operações assíncronas

### Memória
- **Singleton Pattern**: Evita duplicação de managers
- **ScriptableObjects**: Compartilhamento de dados
- **Pooling**: Reutilização de objetos

### Rendering
- **Sprite Atlas**: Reduz draw calls (recomendado)
- **Culling**: Objetos fora da tela
- **LOD**: Para objetos distantes (futuro)

## 🧪 Testabilidade

### Separação de Responsabilidades
- Cada classe tem responsabilidade única
- Fácil criação de testes unitários
- Mocking de dependências via interfaces

### Debug e Logging
- Sistema de logs estruturado
- Gizmos para visualização
- Estatísticas em tempo real

### Configuração Flexível
- ScriptableObjects para fácil modificação
- Parâmetros expostos no Inspector
- Sistema de debug toggles

## 📝 Convenções de Código

### Nomenclatura
- **Classes**: PascalCase (ex: `GameManager`)
- **Métodos**: PascalCase (ex: `IniciarJogo()`)
- **Variáveis**: camelCase (ex: `vidasIniciais`)
- **Constantes**: UPPER_CASE (ex: `MAX_ENEMIES`)

### Organização
- **Namespaces**: Por funcionalidade (`TowerDefense.Core`)
- **Regiões**: Para organizar código longo
- **Comentários**: XML documentation para métodos públicos

### Padrões
- **Eventos**: Prefixo `On` (ex: `OnGameOver`)
- **Booleans**: Prefixo `Is`, `Has`, `Can` (ex: `IsAlive`)
- **Métodos Privados**: Sem prefixo especial

---

**Esta arquitetura foi projetada para ser escalável, manutenível e performática, seguindo as melhores práticas de desenvolvimento em Unity.**

