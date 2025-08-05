using UnityEngine;
using System.Collections.Generic;
using TowerDefense.Core;

namespace TowerDefense.Data
{
    /// <summary>
    /// Estrutura que define um inimigo em uma onda
    /// </summary>
    [System.Serializable]
    public struct InimigoWave
    {
        [Tooltip("Configuração do inimigo")]
        public InimigoConfig inimigoConfig;
        
        [Tooltip("Quantidade de inimigos deste tipo")]
        public int quantidade;
        
        [Tooltip("Tempo de delay antes de spawnar este grupo (em segundos)")]
        public float delaySpawn;
        
        [Tooltip("Intervalo entre spawns individuais deste tipo (em segundos)")]
        public float intervaloSpawn;
        
        [Tooltip("Multiplicador de vida para esta onda")]
        [Range(0.1f, 5f)]
        public float multiplicadorVida;
        
        [Tooltip("Multiplicador de velocidade para esta onda")]
        [Range(0.1f, 3f)]
        public float multiplicadorVelocidade;
        
        [Tooltip("Multiplicador de recompensa para esta onda")]
        [Range(0.1f, 3f)]
        public float multiplicadorRecompensa;

        /// <summary>
        /// Construtor padrão para InimigoWave
        /// </summary>
        public InimigoWave(InimigoConfig config, int qtd, float delay = 0f, float intervalo = 1f)
        {
            inimigoConfig = config;
            quantidade = qtd;
            delaySpawn = delay;
            intervaloSpawn = intervalo;
            multiplicadorVida = 1f;
            multiplicadorVelocidade = 1f;
            multiplicadorRecompensa = 1f;
        }
    }

    /// <summary>
    /// ScriptableObject que define uma onda de inimigos
    /// </summary>
    [CreateAssetMenu(fileName = "Nova Wave Config", menuName = "Tower Defense/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        [Header("Informações da Onda")]
        [Tooltip("Nome da onda")]
        public string nomeWave;
        
        [Tooltip("Número da onda")]
        public int numeroWave = 1;
        
        [Tooltip("Descrição da onda")]
        [TextArea(2, 4)]
        public string descricao;

        [Header("Configurações de Spawn")]
        [Tooltip("Lista de inimigos nesta onda")]
        public List<InimigoWave> inimigos = new List<InimigoWave>();
        
        [Tooltip("Tempo de preparação antes da onda começar (em segundos)")]
        public float tempoPreparacao = 5f;
        
        [Tooltip("Tempo entre ondas (em segundos)")]
        public float intervaloEntreOndas = 10f;

        [Header("Recompensas")]
        [Tooltip("Moedas bonus por completar a onda")]
        public int bonusCompletarWave = 50;
        
        [Tooltip("Moedas bonus por não perder vida na onda")]
        public int bonusSemPerderVida = 100;

        [Header("Dificuldade")]
        [Tooltip("Multiplicador geral de dificuldade")]
        [Range(0.5f, 3f)]
        public float multiplicadorDificuldade = 1f;
        
        [Tooltip("Esta é uma onda boss")]
        public bool ondaBoss = false;
        
        [Tooltip("Configuração do boss (se aplicável)")]
        public InimigoConfig bossConfig;

        [Header("Efeitos Especiais")]
        [Tooltip("Cor de fundo durante a onda")]
        public Color corFundoWave = Color.white;
        
        [Tooltip("Música da onda")]
        public AudioClip musicaWave;
        
        [Tooltip("Som de início da onda")]
        public AudioClip somInicioWave;

        /// <summary>
        /// Calcula o número total de inimigos na onda
        /// </summary>
        public int TotalInimigos
        {
            get
            {
                int total = 0;
                foreach (var inimigo in inimigos)
                {
                    total += inimigo.quantidade;
                }
                return total;
            }
        }

        /// <summary>
        /// Calcula a duração estimada da onda
        /// </summary>
        public float DuracaoEstimada
        {
            get
            {
                float duracaoMaxima = 0f;
                
                foreach (var inimigo in inimigos)
                {
                    float duracaoGrupo = inimigo.delaySpawn + (inimigo.quantidade - 1) * inimigo.intervaloSpawn;
                    duracaoMaxima = Mathf.Max(duracaoMaxima, duracaoGrupo);
                }
                
                return tempoPreparacao + duracaoMaxima;
            }
        }

        /// <summary>
        /// Calcula a recompensa total estimada da onda
        /// </summary>
        public int RecompensaEstimada
        {
            get
            {
                int recompensaTotal = bonusCompletarWave;
                
                foreach (var inimigo in inimigos)
                {
                    if (inimigo.inimigoConfig != null)
                    {
                        int recompensaInimigo = Mathf.RoundToInt(
                            inimigo.inimigoConfig.recompensa * 
                            inimigo.multiplicadorRecompensa * 
                            multiplicadorDificuldade
                        );
                        recompensaTotal += recompensaInimigo * inimigo.quantidade;
                    }
                }
                
                return recompensaTotal;
            }
        }

        /// <summary>
        /// Valida se a configuração da onda está correta
        /// </summary>
        public bool ConfiguracaoValida()
        {
            if (string.IsNullOrEmpty(nomeWave))
            {
                Debug.LogError($"Nome da onda não pode estar vazio em {name}");
                return false;
            }

            if (numeroWave <= 0)
            {
                Debug.LogError($"Número da onda deve ser maior que zero em {name}");
                return false;
            }

            if (inimigos == null || inimigos.Count == 0)
            {
                Debug.LogError($"Lista de inimigos não pode estar vazia em {name}");
                return false;
            }

            foreach (var inimigo in inimigos)
            {
                if (inimigo.inimigoConfig == null)
                {
                    Debug.LogError($"Configuração de inimigo não pode estar nula em {name}");
                    return false;
                }

                if (inimigo.quantidade <= 0)
                {
                    Debug.LogError($"Quantidade de inimigos deve ser maior que zero em {name}");
                    return false;
                }

                if (inimigo.intervaloSpawn < 0)
                {
                    Debug.LogError($"Intervalo de spawn não pode ser negativo em {name}");
                    return false;
                }
            }

            if (ondaBoss && bossConfig == null)
            {
                Debug.LogError($"Onda boss deve ter configuração de boss em {name}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Cria uma cópia da onda com multiplicadores aplicados
        /// </summary>
        public WaveConfig CriarCopiaComMultiplicadores(float multVida, float multVelocidade, float multRecompensa)
        {
            WaveConfig copia = Instantiate(this);
            
            for (int i = 0; i < copia.inimigos.Count; i++)
            {
                InimigoWave inimigo = copia.inimigos[i];
                inimigo.multiplicadorVida *= multVida;
                inimigo.multiplicadorVelocidade *= multVelocidade;
                inimigo.multiplicadorRecompensa *= multRecompensa;
                copia.inimigos[i] = inimigo;
            }
            
            return copia;
        }

        /// <summary>
        /// Adiciona um inimigo à onda
        /// </summary>
        public void AdicionarInimigo(InimigoConfig config, int quantidade, float delay = 0f, float intervalo = 1f)
        {
            if (config == null) return;
            
            InimigoWave novoInimigo = new InimigoWave(config, quantidade, delay, intervalo);
            inimigos.Add(novoInimigo);
        }

        /// <summary>
        /// Remove um inimigo da onda
        /// </summary>
        public bool RemoverInimigo(int indice)
        {
            if (indice >= 0 && indice < inimigos.Count)
            {
                inimigos.RemoveAt(indice);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Limpa todos os inimigos da onda
        /// </summary>
        public void LimparInimigos()
        {
            inimigos.Clear();
        }

        /// <summary>
        /// Obtém informações detalhadas da onda
        /// </summary>
        public string ObterInformacoes()
        {
            string info = $"Onda {numeroWave}: {nomeWave}\n";
            info += $"Total de Inimigos: {TotalInimigos}\n";
            info += $"Duração Estimada: {DuracaoEstimada:F1}s\n";
            info += $"Recompensa Estimada: ${RecompensaEstimada}\n";
            info += $"Dificuldade: {multiplicadorDificuldade:F1}x\n";
            
            if (ondaBoss)
            {
                info += "ONDA BOSS\n";
            }
            
            info += "\nInimigos:\n";
            foreach (var inimigo in inimigos)
            {
                if (inimigo.inimigoConfig != null)
                {
                    info += $"- {inimigo.quantidade}x {inimigo.inimigoConfig.nomeInimigo}\n";
                }
            }
            
            return info;
        }

        /// <summary>
        /// Cria uma onda de exemplo para testes
        /// </summary>
        public static WaveConfig CriarWaveExemplo(int numero)
        {
            WaveConfig wave = CreateInstance<WaveConfig>();
            wave.nomeWave = $"Onda {numero}";
            wave.numeroWave = numero;
            wave.descricao = $"Onda de exemplo número {numero}";
            wave.tempoPreparacao = 3f;
            wave.intervaloEntreOndas = 5f;
            wave.bonusCompletarWave = 25 * numero;
            wave.bonusSemPerderVida = 50 * numero;
            wave.multiplicadorDificuldade = 1f + (numero - 1) * 0.1f;
            
            return wave;
        }
    }
}

