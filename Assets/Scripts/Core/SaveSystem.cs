using UnityEngine;
using System.IO;
using System;

namespace TowerDefense.Core
{
    /// <summary>
    /// Sistema de salvamento e carregamento de dados
    /// </summary>
    public static class SaveSystem
    {
        private static readonly string SAVE_FOLDER = Application.persistentDataPath + "/saves/";
        private static readonly string SAVE_EXTENSION = ".json";

        /// <summary>
        /// Dados do jogo que podem ser salvos
        /// </summary>
        [System.Serializable]
        public class GameSaveData
        {
            public int bestScore;
            public int totalEnemiesKilled;
            public int totalTowersPlaced;
            public float totalPlayTime;
            public int gamesPlayed;
            public int gamesWon;
            public string lastPlayDate;
            public GameSettings settings;
        }

        /// <summary>
        /// Configurações do jogo
        /// </summary>
        [System.Serializable]
        public class GameSettings
        {
            public float masterVolume = 1f;
            public float musicVolume = 1f;
            public float sfxVolume = 1f;
            public bool fullscreen = true;
            public int qualityLevel = 2;
            public string language = "pt-BR";
        }

        /// <summary>
        /// Dados de progresso do jogador
        /// </summary>
        [System.Serializable]
        public class PlayerProgress
        {
            public int currentLevel;
            public int unlockedLevels;
            public bool[] achievementsUnlocked;
            public int totalCoinsEarned;
            public int totalCoinsSpent;
        }

        static SaveSystem()
        {
            // Cria pasta de saves se não existir
            if (!Directory.Exists(SAVE_FOLDER))
            {
                Directory.CreateDirectory(SAVE_FOLDER);
            }
        }

        /// <summary>
        /// Salva dados do jogo
        /// </summary>
        public static bool SaveGameData(GameSaveData data, string fileName = "gamedata")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                string jsonData = JsonUtility.ToJson(data, true);
                File.WriteAllText(filePath, jsonData);
                
                Debug.Log($"Dados salvos em: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao salvar dados: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Carrega dados do jogo
        /// </summary>
        public static GameSaveData LoadGameData(string fileName = "gamedata")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    string jsonData = File.ReadAllText(filePath);
                    GameSaveData data = JsonUtility.FromJson<GameSaveData>(jsonData);
                    
                    Debug.Log($"Dados carregados de: {filePath}");
                    return data;
                }
                else
                {
                    Debug.Log("Arquivo de save não encontrado, criando dados padrão");
                    return CreateDefaultGameData();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao carregar dados: {e.Message}");
                return CreateDefaultGameData();
            }
        }

        /// <summary>
        /// Salva progresso do jogador
        /// </summary>
        public static bool SavePlayerProgress(PlayerProgress progress, string fileName = "progress")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                string jsonData = JsonUtility.ToJson(progress, true);
                File.WriteAllText(filePath, jsonData);
                
                Debug.Log($"Progresso salvo em: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao salvar progresso: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Carrega progresso do jogador
        /// </summary>
        public static PlayerProgress LoadPlayerProgress(string fileName = "progress")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    string jsonData = File.ReadAllText(filePath);
                    PlayerProgress progress = JsonUtility.FromJson<PlayerProgress>(jsonData);
                    
                    Debug.Log($"Progresso carregado de: {filePath}");
                    return progress;
                }
                else
                {
                    Debug.Log("Arquivo de progresso não encontrado, criando progresso padrão");
                    return CreateDefaultPlayerProgress();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao carregar progresso: {e.Message}");
                return CreateDefaultPlayerProgress();
            }
        }

        /// <summary>
        /// Salva configurações do jogo
        /// </summary>
        public static bool SaveSettings(GameSettings settings, string fileName = "settings")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                string jsonData = JsonUtility.ToJson(settings, true);
                File.WriteAllText(filePath, jsonData);
                
                Debug.Log($"Configurações salvas em: {filePath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao salvar configurações: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Carrega configurações do jogo
        /// </summary>
        public static GameSettings LoadSettings(string fileName = "settings")
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    string jsonData = File.ReadAllText(filePath);
                    GameSettings settings = JsonUtility.FromJson<GameSettings>(jsonData);
                    
                    Debug.Log($"Configurações carregadas de: {filePath}");
                    return settings;
                }
                else
                {
                    Debug.Log("Arquivo de configurações não encontrado, criando configurações padrão");
                    return CreateDefaultSettings();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao carregar configurações: {e.Message}");
                return CreateDefaultSettings();
            }
        }

        /// <summary>
        /// Deleta um arquivo de save
        /// </summary>
        public static bool DeleteSaveFile(string fileName)
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Debug.Log($"Arquivo deletado: {filePath}");
                    return true;
                }
                else
                {
                    Debug.LogWarning($"Arquivo não encontrado: {filePath}");
                    return false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao deletar arquivo: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica se um arquivo de save existe
        /// </summary>
        public static bool SaveFileExists(string fileName)
        {
            string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
            return File.Exists(filePath);
        }

        /// <summary>
        /// Obtém lista de todos os arquivos de save
        /// </summary>
        public static string[] GetAllSaveFiles()
        {
            try
            {
                string[] files = Directory.GetFiles(SAVE_FOLDER, "*" + SAVE_EXTENSION);
                
                // Remove caminho e extensão, deixa apenas o nome
                for (int i = 0; i < files.Length; i++)
                {
                    files[i] = Path.GetFileNameWithoutExtension(files[i]);
                }
                
                return files;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao obter arquivos de save: {e.Message}");
                return new string[0];
            }
        }

        /// <summary>
        /// Obtém tamanho de um arquivo de save em bytes
        /// </summary>
        public static long GetSaveFileSize(string fileName)
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    FileInfo fileInfo = new FileInfo(filePath);
                    return fileInfo.Length;
                }
                
                return 0;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao obter tamanho do arquivo: {e.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Obtém data de modificação de um arquivo de save
        /// </summary>
        public static DateTime GetSaveFileDate(string fileName)
        {
            try
            {
                string filePath = SAVE_FOLDER + fileName + SAVE_EXTENSION;
                
                if (File.Exists(filePath))
                {
                    return File.GetLastWriteTime(filePath);
                }
                
                return DateTime.MinValue;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao obter data do arquivo: {e.Message}");
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Cria dados padrão do jogo
        /// </summary>
        private static GameSaveData CreateDefaultGameData()
        {
            return new GameSaveData
            {
                bestScore = 0,
                totalEnemiesKilled = 0,
                totalTowersPlaced = 0,
                totalPlayTime = 0f,
                gamesPlayed = 0,
                gamesWon = 0,
                lastPlayDate = DateTime.Now.ToString(),
                settings = CreateDefaultSettings()
            };
        }

        /// <summary>
        /// Cria progresso padrão do jogador
        /// </summary>
        private static PlayerProgress CreateDefaultPlayerProgress()
        {
            return new PlayerProgress
            {
                currentLevel = 1,
                unlockedLevels = 1,
                achievementsUnlocked = new bool[10], // 10 conquistas por padrão
                totalCoinsEarned = 0,
                totalCoinsSpent = 0
            };
        }

        /// <summary>
        /// Cria configurações padrão
        /// </summary>
        private static GameSettings CreateDefaultSettings()
        {
            return new GameSettings
            {
                masterVolume = 1f,
                musicVolume = 0.7f,
                sfxVolume = 0.8f,
                fullscreen = true,
                qualityLevel = QualitySettings.GetQualityLevel(),
                language = "pt-BR"
            };
        }

        /// <summary>
        /// Backup de todos os saves
        /// </summary>
        public static bool BackupAllSaves(string backupFolderName = null)
        {
            try
            {
                if (string.IsNullOrEmpty(backupFolderName))
                {
                    backupFolderName = "backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                }
                
                string backupPath = SAVE_FOLDER + backupFolderName + "/";
                
                if (!Directory.Exists(backupPath))
                {
                    Directory.CreateDirectory(backupPath);
                }
                
                string[] saveFiles = Directory.GetFiles(SAVE_FOLDER, "*" + SAVE_EXTENSION);
                
                foreach (string file in saveFiles)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = backupPath + fileName;
                    File.Copy(file, destFile, true);
                }
                
                Debug.Log($"Backup criado em: {backupPath}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao criar backup: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Limpa todos os saves
        /// </summary>
        public static bool ClearAllSaves()
        {
            try
            {
                string[] saveFiles = Directory.GetFiles(SAVE_FOLDER, "*" + SAVE_EXTENSION);
                
                foreach (string file in saveFiles)
                {
                    File.Delete(file);
                }
                
                Debug.Log("Todos os saves foram deletados");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Erro ao limpar saves: {e.Message}");
                return false;
            }
        }
    }
}

