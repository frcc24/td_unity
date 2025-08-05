namespace TowerDefense.Core
{
    /// <summary>
    /// Tipos de torres disponíveis no jogo
    /// </summary>
    public enum TipoTorre
    {
        Canhao,
        Flecha
    }

    /// <summary>
    /// Tipos de inimigos no jogo
    /// </summary>
    public enum TipoInimigo
    {
        Lento,
        Rapido
    }

    /// <summary>
    /// Estados do jogo
    /// </summary>
    public enum EstadoJogo
    {
        Menu,
        Jogando,
        Pausado,
        GameOver,
        Vitoria
    }

    /// <summary>
    /// Tipos de projéteis
    /// </summary>
    public enum TipoProjetil
    {
        Canhao,
        Flecha
    }
}

