using UnityEngine;
using System.Collections;

namespace TowerDefense.Torres
{
    /// <summary>
    /// Componente para adicionar efeito de tremor na câmera
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private Vector3 posicaoOriginal;
        private bool tremendo = false;

        private void Start()
        {
            posicaoOriginal = transform.localPosition;
        }

        /// <summary>
        /// Inicia o efeito de tremor na câmera
        /// </summary>
        /// <param name="duracao">Duração do tremor em segundos</param>
        /// <param name="intensidade">Intensidade do tremor</param>
        public void Shake(float duracao, float intensidade)
        {
            if (!tremendo)
            {
                StartCoroutine(TremorCoroutine(duracao, intensidade));
            }
        }

        private IEnumerator TremorCoroutine(float duracao, float intensidade)
        {
            tremendo = true;
            float tempoDecorrido = 0f;

            while (tempoDecorrido < duracao)
            {
                float x = Random.Range(-1f, 1f) * intensidade;
                float y = Random.Range(-1f, 1f) * intensidade;

                transform.localPosition = posicaoOriginal + new Vector3(x, y, 0);

                tempoDecorrido += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = posicaoOriginal;
            tremendo = false;
        }
    }
}

