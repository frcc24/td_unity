using UnityEngine;

namespace TowerDefense.Core
{
    /// <summary>
    /// Interface para objetos que podem causar dano
    /// </summary>
    public interface IDano
    {
        float Dano { get; }
        void AplicarDano(IDestrutivel alvo);
    }
}

