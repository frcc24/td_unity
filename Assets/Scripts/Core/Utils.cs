using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefense.Core
{
    /// <summary>
    /// Classe utilitária com funções genéricas úteis para o jogo
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// Calcula a distância entre dois pontos
        /// </summary>
        public static float CalcularDistancia(Vector3 pontoA, Vector3 pontoB)
        {
            return Vector3.Distance(pontoA, pontoB);
        }

        /// <summary>
        /// Verifica se um ponto está dentro de um raio específico
        /// </summary>
        public static bool EstaDentroDoRaio(Vector3 centro, Vector3 ponto, float raio)
        {
            return CalcularDistancia(centro, ponto) <= raio;
        }

        /// <summary>
        /// Encontra o inimigo mais próximo dentro de um raio
        /// </summary>
        public static GameObject EncontrarInimigoMaisProximo(Vector3 posicao, float raio, LayerMask layerInimigos)
        {
            Collider2D[] inimigosDetectados = Physics2D.OverlapCircleAll(posicao, raio, layerInimigos);
            
            if (inimigosDetectados.Length == 0)
                return null;

            GameObject inimigoMaisProximo = null;
            float menorDistancia = float.MaxValue;

            foreach (Collider2D inimigo in inimigosDetectados)
            {
                float distancia = CalcularDistancia(posicao, inimigo.transform.position);
                if (distancia < menorDistancia)
                {
                    menorDistancia = distancia;
                    inimigoMaisProximo = inimigo.gameObject;
                }
            }

            return inimigoMaisProximo;
        }

        /// <summary>
        /// Encontra todos os inimigos dentro de um raio, ordenados por distância
        /// </summary>
        public static List<GameObject> EncontrarInimigosNoRaio(Vector3 posicao, float raio, LayerMask layerInimigos)
        {
            Collider2D[] inimigosDetectados = Physics2D.OverlapCircleAll(posicao, raio, layerInimigos);
            
            return inimigosDetectados
                .Where(col => col != null)
                .OrderBy(col => CalcularDistancia(posicao, col.transform.position))
                .Select(col => col.gameObject)
                .ToList();
        }

        /// <summary>
        /// Converte um valor de moeda para string formatada
        /// </summary>
        public static string FormatarMoeda(int valor)
        {
            return $"${valor}";
        }

        /// <summary>
        /// Converte tempo em segundos para formato MM:SS
        /// </summary>
        public static string FormatarTempo(float segundos)
        {
            int minutos = Mathf.FloorToInt(segundos / 60);
            int segundosRestantes = Mathf.FloorToInt(segundos % 60);
            return $"{minutos:00}:{segundosRestantes:00}";
        }

        /// <summary>
        /// Converte tempo em segundos para formato HH:MM:SS
        /// </summary>
        public static string FormatarTempoCompleto(float segundos)
        {
            int horas = Mathf.FloorToInt(segundos / 3600);
            int minutos = Mathf.FloorToInt((segundos % 3600) / 60);
            int segundosRestantes = Mathf.FloorToInt(segundos % 60);
            
            if (horas > 0)
                return $"{horas:00}:{minutos:00}:{segundosRestantes:00}";
            else
                return $"{minutos:00}:{segundosRestantes:00}";
        }

        /// <summary>
        /// Gera uma cor aleatória
        /// </summary>
        public static Color GerarCorAleatoria()
        {
            return new Color(Random.value, Random.value, Random.value, 1f);
        }

        /// <summary>
        /// Gera uma cor aleatória com alpha específico
        /// </summary>
        public static Color GerarCorAleatoria(float alpha)
        {
            return new Color(Random.value, Random.value, Random.value, alpha);
        }

        /// <summary>
        /// Verifica se uma posição é válida para colocar uma torre
        /// </summary>
        public static bool PosicaoValidaParaTorre(Vector3 posicao, float raioVerificacao, LayerMask layersObstaculos)
        {
            Collider2D obstaculo = Physics2D.OverlapCircle(posicao, raioVerificacao, layersObstaculos);
            return obstaculo == null;
        }

        /// <summary>
        /// Rotaciona um objeto para olhar para um alvo
        /// </summary>
        public static void RotacionarPara(Transform objeto, Vector3 alvo)
        {
            Vector3 direcao = (alvo - objeto.position).normalized;
            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            objeto.rotation = Quaternion.AngleAxis(angulo, Vector3.forward);
        }

        /// <summary>
        /// Rotaciona um objeto suavemente para olhar para um alvo
        /// </summary>
        public static void RotacionarParaSuave(Transform objeto, Vector3 alvo, float velocidade)
        {
            Vector3 direcao = (alvo - objeto.position).normalized;
            float anguloAlvo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            Quaternion rotacaoAlvo = Quaternion.AngleAxis(anguloAlvo, Vector3.forward);
            objeto.rotation = Quaternion.Slerp(objeto.rotation, rotacaoAlvo, velocidade * Time.deltaTime);
        }

        /// <summary>
        /// Embaralha uma lista usando algoritmo Fisher-Yates
        /// </summary>
        public static void EmbaralharLista<T>(List<T> lista)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                T temp = lista[i];
                int randomIndex = Random.Range(i, lista.Count);
                lista[i] = lista[randomIndex];
                lista[randomIndex] = temp;
            }
        }

        /// <summary>
        /// Interpola suavemente entre dois valores
        /// </summary>
        public static float InterpolacaoSuave(float a, float b, float t)
        {
            t = Mathf.Clamp01(t);
            t = t * t * (3f - 2f * t); // Smoothstep
            return Mathf.Lerp(a, b, t);
        }

        /// <summary>
        /// Calcula a posição de um ponto em uma curva de Bézier quadrática
        /// </summary>
        public static Vector3 BezierQuadratica(Vector3 p0, Vector3 p1, Vector3 p2, float t)
        {
            t = Mathf.Clamp01(t);
            float oneMinusT = 1f - t;
            return oneMinusT * oneMinusT * p0 + 2f * oneMinusT * t * p1 + t * t * p2;
        }

        /// <summary>
        /// Calcula a posição de um ponto em uma curva de Bézier cúbica
        /// </summary>
        public static Vector3 BezierCubica(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            t = Mathf.Clamp01(t);
            float oneMinusT = 1f - t;
            return oneMinusT * oneMinusT * oneMinusT * p0 +
                   3f * oneMinusT * oneMinusT * t * p1 +
                   3f * oneMinusT * t * t * p2 +
                   t * t * t * p3;
        }

        /// <summary>
        /// Converte um número para formato abreviado (1K, 1M, etc.)
        /// </summary>
        public static string FormatarNumeroAbreviado(long numero)
        {
            if (numero >= 1000000000)
                return (numero / 1000000000f).ToString("F1") + "B";
            else if (numero >= 1000000)
                return (numero / 1000000f).ToString("F1") + "M";
            else if (numero >= 1000)
                return (numero / 1000f).ToString("F1") + "K";
            else
                return numero.ToString();
        }

        /// <summary>
        /// Calcula a porcentagem de um valor em relação ao total
        /// </summary>
        public static float CalcularPorcentagem(float valor, float total)
        {
            if (total == 0) return 0;
            return (valor / total) * 100f;
        }

        /// <summary>
        /// Clamp circular - mantém um valor dentro de um range circular
        /// </summary>
        public static float ClampCircular(float valor, float min, float max)
        {
            float range = max - min;
            if (range <= 0) return min;
            
            while (valor < min) valor += range;
            while (valor > max) valor -= range;
            
            return valor;
        }

        /// <summary>
        /// Verifica se um ponto está dentro de um retângulo
        /// </summary>
        public static bool PontoDentroRetangulo(Vector2 ponto, Rect retangulo)
        {
            return retangulo.Contains(ponto);
        }

        /// <summary>
        /// Calcula o centro de massa de uma lista de pontos
        /// </summary>
        public static Vector3 CalcularCentroMassa(List<Vector3> pontos)
        {
            if (pontos.Count == 0) return Vector3.zero;
            
            Vector3 soma = Vector3.zero;
            foreach (Vector3 ponto in pontos)
            {
                soma += ponto;
            }
            
            return soma / pontos.Count;
        }

        /// <summary>
        /// Gera um ponto aleatório dentro de um círculo
        /// </summary>
        public static Vector2 PontoAleatorioCirculo(Vector2 centro, float raio)
        {
            float angulo = Random.Range(0f, 2f * Mathf.PI);
            float distancia = Random.Range(0f, raio);
            
            float x = centro.x + distancia * Mathf.Cos(angulo);
            float y = centro.y + distancia * Mathf.Sin(angulo);
            
            return new Vector2(x, y);
        }

        /// <summary>
        /// Gera um ponto aleatório na borda de um círculo
        /// </summary>
        public static Vector2 PontoAleatorioBordaCirculo(Vector2 centro, float raio)
        {
            float angulo = Random.Range(0f, 2f * Mathf.PI);
            
            float x = centro.x + raio * Mathf.Cos(angulo);
            float y = centro.y + raio * Mathf.Sin(angulo);
            
            return new Vector2(x, y);
        }

        /// <summary>
        /// Converte coordenadas de tela para coordenadas do mundo
        /// </summary>
        public static Vector3 TelaParaMundo(Vector3 posicaoTela, Camera camera = null)
        {
            if (camera == null) camera = Camera.main;
            return camera.ScreenToWorldPoint(posicaoTela);
        }

        /// <summary>
        /// Converte coordenadas do mundo para coordenadas de tela
        /// </summary>
        public static Vector3 MundoParaTela(Vector3 posicaoMundo, Camera camera = null)
        {
            if (camera == null) camera = Camera.main;
            return camera.WorldToScreenPoint(posicaoMundo);
        }

        /// <summary>
        /// Verifica se um objeto está visível na tela
        /// </summary>
        public static bool ObjetoVisivelNaTela(Renderer renderer, Camera camera = null)
        {
            if (camera == null) camera = Camera.main;
            return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(camera), renderer.bounds);
        }

        /// <summary>
        /// Calcula a velocidade necessária para atingir um alvo em movimento
        /// </summary>
        public static Vector3 CalcularVelocidadeIntercept(Vector3 posicaoAtual, Vector3 posicaoAlvo, Vector3 velocidadeAlvo, float velocidadeProjetil)
        {
            Vector3 direcaoAlvo = posicaoAlvo - posicaoAtual;
            float distancia = direcaoAlvo.magnitude;
            
            if (velocidadeProjetil <= 0) return Vector3.zero;
            
            float tempoVoo = distancia / velocidadeProjetil;
            Vector3 posicaoFutura = posicaoAlvo + velocidadeAlvo * tempoVoo;
            
            return (posicaoFutura - posicaoAtual).normalized * velocidadeProjetil;
        }

        /// <summary>
        /// Aplica shake em um transform
        /// </summary>
        public static void AplicarShake(Transform transform, float intensidade, float duracao)
        {
            // Esta função seria usada com uma corrotina
            Vector3 posicaoOriginal = transform.localPosition;
            float tempoDecorrido = 0f;
            
            while (tempoDecorrido < duracao)
            {
                float x = Random.Range(-1f, 1f) * intensidade;
                float y = Random.Range(-1f, 1f) * intensidade;
                
                transform.localPosition = posicaoOriginal + new Vector3(x, y, 0);
                
                tempoDecorrido += Time.deltaTime;
                intensidade = Mathf.Lerp(intensidade, 0f, tempoDecorrido / duracao);
            }
            
            transform.localPosition = posicaoOriginal;
        }

        /// <summary>
        /// Cria um gradiente de cores
        /// </summary>
        public static Color InterpolacaoCor(Color corA, Color corB, float t)
        {
            return Color.Lerp(corA, corB, t);
        }

        /// <summary>
        /// Verifica se duas linhas se intersectam
        /// </summary>
        public static bool LinhasSeIntersectam(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, out Vector2 pontoIntersecao)
        {
            pontoIntersecao = Vector2.zero;
            
            float denom = (p1.x - p2.x) * (p3.y - p4.y) - (p1.y - p2.y) * (p3.x - p4.x);
            if (Mathf.Abs(denom) < 0.0001f) return false; // Linhas paralelas
            
            float t = ((p1.x - p3.x) * (p3.y - p4.y) - (p1.y - p3.y) * (p3.x - p4.x)) / denom;
            float u = -((p1.x - p2.x) * (p1.y - p3.y) - (p1.y - p2.y) * (p1.x - p3.x)) / denom;
            
            if (t >= 0 && t <= 1 && u >= 0 && u <= 1)
            {
                pontoIntersecao = new Vector2(
                    p1.x + t * (p2.x - p1.x),
                    p1.y + t * (p2.y - p1.y)
                );
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// Obtém uma cor baseada em um valor normalizado (0-1) usando um gradiente
        /// </summary>
        public static Color ObterCorGradiente(float valor, Color corMin, Color corMax)
        {
            valor = Mathf.Clamp01(valor);
            return Color.Lerp(corMin, corMax, valor);
        }

        /// <summary>
        /// Converte um ângulo em graus para um vetor de direção
        /// </summary>
        public static Vector2 AnguloParaDirecao(float anguloGraus)
        {
            float anguloRad = anguloGraus * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(anguloRad), Mathf.Sin(anguloRad));
        }

        /// <summary>
        /// Converte um vetor de direção para um ângulo em graus
        /// </summary>
        public static float DirecaoParaAngulo(Vector2 direcao)
        {
            return Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        }
    }
}

