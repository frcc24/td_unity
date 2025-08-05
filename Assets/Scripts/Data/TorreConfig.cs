using UnityEngine;
using TowerDefense.Core;

namespace TowerDefense.Data
{
    /// <summary>
    /// ScriptableObject que armazena as configurações de uma torre
    /// </summary>
    [CreateAssetMenu(fileName = "Nova Torre Config", menuName = "Tower Defense/Torre Config")]
    public class TorreConfig : ScriptableObject
    {
        [Header("Informações Básicas")]
        public string nomeTorre;
        public TipoTorre tipoTorre;
        public Sprite icone;
        public GameObject prefabTorre;
        public GameObject prefabProjetil;

        [Header("Estatísticas de Combate")]
        [Tooltip("Dano causado por disparo")]
        public float dano = 10f;
        
        [Tooltip("Alcance de detecção de inimigos")]
        public float alcance = 3f;
        
        [Tooltip("Taxa de disparo (disparos por segundo)")]
        public float taxaDisparo = 1f;
        
        [Tooltip("Velocidade do projétil")]
        public float velocidadeProjetil = 5f;

        [Header("Economia")]
        [Tooltip("Custo para construir a torre")]
        public int custo = 50;
        
        [Tooltip("Valor de venda da torre")]
        public int valorVenda = 25;

        [Header("Visual")]
        [Tooltip("Cor do círculo de alcance")]
        public Color corAlcance = Color.white;
        
        [Tooltip("Material do projétil")]
        public Material materialProjetil;

        [Header("Audio")]
        public AudioClip somDisparo;
        public AudioClip somConstrucao;

        /// <summary>
        /// Calcula o intervalo entre disparos baseado na taxa de disparo
        /// </summary>
        public float IntervaloDisparo => 1f / taxaDisparo;

        /// <summary>
        /// Valida se a configuração está correta
        /// </summary>
        public bool ConfiguracaoValida()
        {
            if (string.IsNullOrEmpty(nomeTorre))
            {
                Debug.LogError($"Nome da torre não pode estar vazio em {name}");
                return false;
            }

            if (prefabTorre == null)
            {
                Debug.LogError($"Prefab da torre não pode estar nulo em {name}");
                return false;
            }

            if (prefabProjetil == null)
            {
                Debug.LogError($"Prefab do projétil não pode estar nulo em {name}");
                return false;
            }

            if (dano <= 0)
            {
                Debug.LogError($"Dano deve ser maior que zero em {name}");
                return false;
            }

            if (alcance <= 0)
            {
                Debug.LogError($"Alcance deve ser maior que zero em {name}");
                return false;
            }

            if (taxaDisparo <= 0)
            {
                Debug.LogError($"Taxa de disparo deve ser maior que zero em {name}");
                return false;
            }

            return true;
        }
    }
}

