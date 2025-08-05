using UnityEngine;
using System;
using System.Collections.Generic;

namespace TowerDefense.Core
{
    /// <summary>
    /// Sistema centralizado de eventos para comunicação entre componentes
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        // Singleton
        public static EventManager Instance { get; private set; }

        // Dicionário de eventos
        private Dictionary<string, Action> eventDictionary;
        private Dictionary<string, Action<object>> eventDictionaryWithData;

        private void Awake()
        {
            // Implementa Singleton
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InicializarEventManager();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Inicializa o sistema de eventos
        /// </summary>
        private void InicializarEventManager()
        {
            eventDictionary = new Dictionary<string, Action>();
            eventDictionaryWithData = new Dictionary<string, Action<object>>();
        }

        /// <summary>
        /// Inscreve um listener para um evento
        /// </summary>
        public void StartListening(string eventName, Action listener)
        {
            if (eventDictionary.TryGetValue(eventName, out Action thisEvent))
            {
                thisEvent += listener;
                eventDictionary[eventName] = thisEvent;
            }
            else
            {
                thisEvent += listener;
                eventDictionary.Add(eventName, thisEvent);
            }
        }

        /// <summary>
        /// Inscreve um listener para um evento com dados
        /// </summary>
        public void StartListening(string eventName, Action<object> listener)
        {
            if (eventDictionaryWithData.TryGetValue(eventName, out Action<object> thisEvent))
            {
                thisEvent += listener;
                eventDictionaryWithData[eventName] = thisEvent;
            }
            else
            {
                thisEvent += listener;
                eventDictionaryWithData.Add(eventName, thisEvent);
            }
        }

        /// <summary>
        /// Remove um listener de um evento
        /// </summary>
        public void StopListening(string eventName, Action listener)
        {
            if (eventDictionary.TryGetValue(eventName, out Action thisEvent))
            {
                thisEvent -= listener;
                eventDictionary[eventName] = thisEvent;
            }
        }

        /// <summary>
        /// Remove um listener de um evento com dados
        /// </summary>
        public void StopListening(string eventName, Action<object> listener)
        {
            if (eventDictionaryWithData.TryGetValue(eventName, out Action<object> thisEvent))
            {
                thisEvent -= listener;
                eventDictionaryWithData[eventName] = thisEvent;
            }
        }

        /// <summary>
        /// Dispara um evento
        /// </summary>
        public void TriggerEvent(string eventName)
        {
            if (eventDictionary.TryGetValue(eventName, out Action thisEvent))
            {
                thisEvent?.Invoke();
            }
        }

        /// <summary>
        /// Dispara um evento com dados
        /// </summary>
        public void TriggerEvent(string eventName, object data)
        {
            if (eventDictionaryWithData.TryGetValue(eventName, out Action<object> thisEvent))
            {
                thisEvent?.Invoke(data);
            }
        }

        /// <summary>
        /// Remove todos os listeners de um evento
        /// </summary>
        public void RemoveAllListeners(string eventName)
        {
            if (eventDictionary.ContainsKey(eventName))
            {
                eventDictionary[eventName] = null;
            }

            if (eventDictionaryWithData.ContainsKey(eventName))
            {
                eventDictionaryWithData[eventName] = null;
            }
        }

        /// <summary>
        /// Limpa todos os eventos
        /// </summary>
        public void ClearAllEvents()
        {
            eventDictionary.Clear();
            eventDictionaryWithData.Clear();
        }

        /// <summary>
        /// Verifica se um evento existe
        /// </summary>
        public bool EventExists(string eventName)
        {
            return eventDictionary.ContainsKey(eventName) || eventDictionaryWithData.ContainsKey(eventName);
        }

        /// <summary>
        /// Obtém quantidade de listeners para um evento
        /// </summary>
        public int GetListenerCount(string eventName)
        {
            int count = 0;

            if (eventDictionary.TryGetValue(eventName, out Action action))
            {
                count += action?.GetInvocationList().Length ?? 0;
            }

            if (eventDictionaryWithData.TryGetValue(eventName, out Action<object> actionWithData))
            {
                count += actionWithData?.GetInvocationList().Length ?? 0;
            }

            return count;
        }

        /// <summary>
        /// Obtém lista de todos os eventos registrados
        /// </summary>
        public List<string> GetAllEventNames()
        {
            List<string> eventNames = new List<string>();
            eventNames.AddRange(eventDictionary.Keys);
            eventNames.AddRange(eventDictionaryWithData.Keys);
            return eventNames;
        }

        private void OnDestroy()
        {
            ClearAllEvents();
        }
    }

    /// <summary>
    /// Classe estática para facilitar o uso do EventManager
    /// </summary>
    public static class Events
    {
        public static void StartListening(string eventName, Action listener)
        {
            EventManager.Instance?.StartListening(eventName, listener);
        }

        public static void StartListening(string eventName, Action<object> listener)
        {
            EventManager.Instance?.StartListening(eventName, listener);
        }

        public static void StopListening(string eventName, Action listener)
        {
            EventManager.Instance?.StopListening(eventName, listener);
        }

        public static void StopListening(string eventName, Action<object> listener)
        {
            EventManager.Instance?.StopListening(eventName, listener);
        }

        public static void TriggerEvent(string eventName)
        {
            EventManager.Instance?.TriggerEvent(eventName);
        }

        public static void TriggerEvent(string eventName, object data)
        {
            EventManager.Instance?.TriggerEvent(eventName, data);
        }
    }

    /// <summary>
    /// Constantes para nomes de eventos comuns
    /// </summary>
    public static class EventNames
    {
        // Eventos de jogo
        public const string GAME_STARTED = "GameStarted";
        public const string GAME_PAUSED = "GamePaused";
        public const string GAME_RESUMED = "GameResumed";
        public const string GAME_OVER = "GameOver";
        public const string GAME_WON = "GameWon";

        // Eventos de wave
        public const string WAVE_STARTED = "WaveStarted";
        public const string WAVE_COMPLETED = "WaveCompleted";
        public const string ALL_WAVES_COMPLETED = "AllWavesCompleted";

        // Eventos de inimigos
        public const string ENEMY_SPAWNED = "EnemySpawned";
        public const string ENEMY_KILLED = "EnemyKilled";
        public const string ENEMY_REACHED_END = "EnemyReachedEnd";

        // Eventos de torres
        public const string TOWER_PLACED = "TowerPlaced";
        public const string TOWER_SOLD = "TowerSold";
        public const string TOWER_UPGRADED = "TowerUpgraded";
        public const string TOWER_SELECTED = "TowerSelected";

        // Eventos de recursos
        public const string COINS_CHANGED = "CoinsChanged";
        public const string LIVES_CHANGED = "LivesChanged";

        // Eventos de UI
        public const string UI_TOWER_BUTTON_CLICKED = "UITowerButtonClicked";
        public const string UI_SPEED_CHANGED = "UISpeedChanged";
    }
}

