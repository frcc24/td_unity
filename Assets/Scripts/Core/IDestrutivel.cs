using UnityEngine;

namespace TowerDefense.Core
{
    /// <summary>
    /// Interface para objetos que podem receber dano e ser destruídos
    /// </summary>
    public interface IDestrutivel
    {
        float VidaAtual { get; }
        float VidaMaxima { get; }
        bool EstaVivo { get; }
        
        void ReceberDano(float dano);
        void Morrer();
    }
}

