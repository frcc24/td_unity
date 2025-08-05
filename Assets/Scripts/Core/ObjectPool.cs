using UnityEngine;
using System.Collections.Generic;

namespace TowerDefense.Core
{
    /// <summary>
    /// Sistema de Object Pool para otimização de performance
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [System.Serializable]
        public class PoolItem
        {
            public string tag;
            public GameObject prefab;
            public int size;
            public bool expandable;
        }

        [Header("Configuração do Pool")]
        [SerializeField] private List<PoolItem> itemsToPool = new List<PoolItem>();
        [SerializeField] private bool dontDestroyOnLoad = true;

        // Singleton
        public static ObjectPool Instance { get; private set; }

        // Dicionários para gerenciar pools
        private Dictionary<string, Queue<GameObject>> poolDictionary;
        private Dictionary<string, PoolItem> poolConfigs;

        private void Awake()
        {
            // Implementa Singleton
            if (Instance == null)
            {
                Instance = this;
                if (dontDestroyOnLoad)
                {
                    DontDestroyOnLoad(gameObject);
                }
                InicializarPools();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Inicializa todos os pools
        /// </summary>
        private void InicializarPools()
        {
            poolDictionary = new Dictionary<string, Queue<GameObject>>();
            poolConfigs = new Dictionary<string, PoolItem>();

            foreach (PoolItem item in itemsToPool)
            {
                if (item.prefab == null)
                {
                    Debug.LogWarning($"Prefab nulo para pool tag: {item.tag}");
                    continue;
                }

                Queue<GameObject> objectPool = new Queue<GameObject>();
                poolConfigs[item.tag] = item;

                // Cria objetos iniciais
                for (int i = 0; i < item.size; i++)
                {
                    GameObject obj = Instantiate(item.prefab, transform);
                    obj.SetActive(false);
                    objectPool.Enqueue(obj);
                }

                poolDictionary[item.tag] = objectPool;
            }
        }

        /// <summary>
        /// Obtém um objeto do pool
        /// </summary>
        public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
        {
            if (!poolDictionary.ContainsKey(tag))
            {
                Debug.LogWarning($"Pool com tag {tag} não existe");
                return null;
            }

            GameObject objectToSpawn = null;

            // Tenta obter objeto do pool
            if (poolDictionary[tag].Count > 0)
            {
                objectToSpawn = poolDictionary[tag].Dequeue();
            }
            else if (poolConfigs[tag].expandable)
            {
                // Cria novo objeto se pool é expansível
                objectToSpawn = Instantiate(poolConfigs[tag].prefab, transform);
            }
            else
            {
                Debug.LogWarning($"Pool {tag} está vazio e não é expansível");
                return null;
            }

            // Configura objeto
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
            objectToSpawn.SetActive(true);

            // Notifica componente IPoolable se existir
            IPoolable poolable = objectToSpawn.GetComponent<IPoolable>();
            poolable?.OnObjectSpawn();

            return objectToSpawn;
        }

        /// <summary>
        /// Retorna um objeto para o pool
        /// </summary>
        public void ReturnToPool(string tag, GameObject objectToReturn)
        {
            if (!poolDictionary.ContainsKey(tag))
            {
                Debug.LogWarning($"Pool com tag {tag} não existe");
                Destroy(objectToReturn);
                return;
            }

            // Notifica componente IPoolable se existir
            IPoolable poolable = objectToReturn.GetComponent<IPoolable>();
            poolable?.OnObjectReturn();

            // Retorna ao pool
            objectToReturn.SetActive(false);
            objectToReturn.transform.SetParent(transform);
            poolDictionary[tag].Enqueue(objectToReturn);
        }

        /// <summary>
        /// Adiciona um novo pool em runtime
        /// </summary>
        public void AdicionarPool(string tag, GameObject prefab, int size, bool expandable = true)
        {
            if (poolDictionary.ContainsKey(tag))
            {
                Debug.LogWarning($"Pool com tag {tag} já existe");
                return;
            }

            PoolItem newItem = new PoolItem
            {
                tag = tag,
                prefab = prefab,
                size = size,
                expandable = expandable
            };

            Queue<GameObject> objectPool = new Queue<GameObject>();
            poolConfigs[tag] = newItem;

            // Cria objetos iniciais
            for (int i = 0; i < size; i++)
            {
                GameObject obj = Instantiate(prefab, transform);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary[tag] = objectPool;
        }

        /// <summary>
        /// Remove um pool
        /// </summary>
        public void RemoverPool(string tag)
        {
            if (!poolDictionary.ContainsKey(tag)) return;

            // Destrói todos os objetos do pool
            while (poolDictionary[tag].Count > 0)
            {
                GameObject obj = poolDictionary[tag].Dequeue();
                if (obj != null)
                {
                    Destroy(obj);
                }
            }

            poolDictionary.Remove(tag);
            poolConfigs.Remove(tag);
        }

        /// <summary>
        /// Limpa todos os pools
        /// </summary>
        public void LimparTodosPools()
        {
            foreach (var pool in poolDictionary.Values)
            {
                while (pool.Count > 0)
                {
                    GameObject obj = pool.Dequeue();
                    if (obj != null)
                    {
                        Destroy(obj);
                    }
                }
            }

            poolDictionary.Clear();
            poolConfigs.Clear();
        }

        /// <summary>
        /// Obtém estatísticas do pool
        /// </summary>
        public string ObterEstatisticas()
        {
            string stats = "Object Pool Statistics:\n";
            
            foreach (var kvp in poolDictionary)
            {
                string tag = kvp.Key;
                int available = kvp.Value.Count;
                int total = poolConfigs[tag].size;
                int active = total - available;
                
                stats += $"{tag}: {active}/{total} ativo(s), {available} disponível(is)\n";
            }
            
            return stats;
        }

        /// <summary>
        /// Verifica se um pool existe
        /// </summary>
        public bool PoolExiste(string tag)
        {
            return poolDictionary.ContainsKey(tag);
        }

        /// <summary>
        /// Obtém quantidade disponível no pool
        /// </summary>
        public int ObterQuantidadeDisponivel(string tag)
        {
            if (!poolDictionary.ContainsKey(tag)) return 0;
            return poolDictionary[tag].Count;
        }
    }

    /// <summary>
    /// Interface para objetos que podem ser pooled
    /// </summary>
    public interface IPoolable
    {
        void OnObjectSpawn();
        void OnObjectReturn();
    }
}

