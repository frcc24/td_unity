using UnityEngine;
using TowerDefense.Core;

namespace TowerDefense.Data
{
    /// <summary>
    /// ScriptableObject que armazena as configurações de um inimigo
    /// </summary>
    [CreateAssetMenu(fileName = "Novo Inimigo Config", menuName = "Tower Defense/Inimigo Config")]
    public class InimigoConfig : ScriptableObject
    {
        [Header("Informações Básicas")]
        public string nomeInimigo;
        public TipoInimigo tipoInimigo;
        public Sprite sprite;
        public GameObject prefabInimigo;

        [Header("Estatísticas de Combate")]
        [Tooltip("Vida máxima do inimigo")]
        public float vidaMaxima = 100f;
        
        [Tooltip("Velocidade de movimento")]
        public float velocidade = 2f;
        
        [Tooltip("Resistência a dano (0 = sem resistência, 0.5 = 50% de resistência)")]
        [Range(0f, 0.9f)]
        public float resistencia = 0f;

        [Header("Economia")]
        [Tooltip("Moedas ganhas ao eliminar este inimigo")]
        public int recompensa = 10;
        
        [Tooltip("Dano causado ao jogador se chegar ao fim")]
        public int danoAoJogador = 1;

        [Header("Visual")]
        [Tooltip("Cor da barra de vida")]
        public Color corBarraVida = Color.red;
        
        [Tooltip("Escala do inimigo")]
        public float escala = 1f;
        
        [Tooltip("Material do inimigo")]
        public Material material;

        [Header("Comportamento")]
        [Tooltip("Pode voar sobre obstáculos")]
        public bool podeVoar = false;
        
        [Tooltip("Velocidade de rotação")]
        public float velocidadeRotacao = 180f;
        
        [Tooltip("Distância mínima para próximo waypoint")]
        public float distanciaWaypoint = 0.1f;

        [Header("Efeitos")]
        [Tooltip("Efeito de partículas ao morrer")]
        public GameObject efeitoMorte;
        
        [Tooltip("Efeito de partículas ao receber dano")]
        public GameObject efeitoDano;

        [Header("Audio")]
        public AudioClip somMorte;
        public AudioClip somDano;
        public AudioClip somMovimento;

        /// <summary>
        /// Calcula o dano real após aplicar resistência
        /// </summary>
        public float CalcularDanoReal(float danoRecebido)
        {
            return danoRecebido * (1f - resistencia);
        }

        /// <summary>
        /// Calcula o tempo para percorrer uma distância
        /// </summary>
        public float CalcularTempo(float distancia)
        {
            return velocidade > 0 ? distancia / velocidade : float.MaxValue;
        }

        /// <summary>
        /// Valida se a configuração está correta
        /// </summary>
        public bool ConfiguracaoValida()
        {
            if (string.IsNullOrEmpty(nomeInimigo))
            {
                Debug.LogError($"Nome do inimigo não pode estar vazio em {name}");
                return false;
            }

            if (prefabInimigo == null)
            {
                Debug.LogError($"Prefab do inimigo não pode estar nulo em {name}");
                return false;
            }

            if (vidaMaxima <= 0)
            {
                Debug.LogError($"Vida máxima deve ser maior que zero em {name}");
                return false;
            }

            if (velocidade <= 0)
            {
                Debug.LogError($"Velocidade deve ser maior que zero em {name}");
                return false;
            }

            if (recompensa < 0)
            {
                Debug.LogError($"Recompensa não pode ser negativa em {name}");
                return false;
            }

            if (danoAoJogador < 0)
            {
                Debug.LogError($"Dano ao jogador não pode ser negativo em {name}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Retorna uma descrição do inimigo
        /// </summary>
        public string ObterDescricao()
        {
            return $"{nomeInimigo}\n" +
                   $"Vida: {vidaMaxima}\n" +
                   $"Velocidade: {velocidade}\n" +
                   $"Resistência: {resistencia * 100:F0}%\n" +
                   $"Recompensa: ${recompensa}\n" +
                   $"Dano: {danoAoJogador}";
        }
    }
}

