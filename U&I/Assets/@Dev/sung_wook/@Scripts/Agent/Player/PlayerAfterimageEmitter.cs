using UnityEngine;

namespace sung_wook
{
    public class PlayerAfterimageEmitter : MonoBehaviour
    {
        [SerializeField] private Sprite[] afterimageSprites = new Sprite[7];
        [SerializeField] private Transform sourceTransform;
        [SerializeField] private AbstractAgentDash dashAgent;
        [SerializeField] private float interval = 0.03f;
        [SerializeField] private float lifeTime = 0.25f;
        [SerializeField] private bool restartColorOnDash = true;
        [SerializeField] private string afterimageSortingLayer = "Afterimage";
        [SerializeField] private int afterimageSortingOrder;

        [SerializeField] private Color[] afterimageColors =
        {
            new Color(0.2f, 0.85f, 1f, 0.65f),
            new Color(0.05f, 0.55f, 1f, 0.55f),
            new Color(0.1f, 0.25f, 1f, 0.45f)
        };

        private float timer;
        private int colorIndex;
        private int spriteIndex;
        private bool wasDashing;

        private void Awake()
        {
            if (sourceTransform == null) sourceTransform = transform;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            bool isDashing = dashAgent.isDashing;

            if (!isDashing)
            {
                timer = 0f;
                wasDashing = false;
                return;
            }

            if (!wasDashing)
            {
                wasDashing = true;
                timer = 0f;
                spriteIndex = 0;

                if (restartColorOnDash) colorIndex = 0;

                SpawnAfterimage();
                return;
            }

            if (interval <= 0f)
            {
                SpawnAfterimage();
                return;
            }

            timer += Time.deltaTime;

            if (timer < interval) return;

            timer %= interval;
            SpawnAfterimage();
        }

        private void SpawnAfterimage()
        {
            PoolManager pool = PoolManager.Instance;
            colorIndex %= afterimageColors.Length;
            spriteIndex %= afterimageSprites.Length;

            PlayerAfterimage afterimage = (PlayerAfterimage)pool.Pop(PlayerAfterimage.PoolKey);
            afterimage.Show(afterimageSprites[spriteIndex], sourceTransform, afterimageColors[colorIndex], lifeTime, pool, afterimageSortingLayer, afterimageSortingOrder);

            colorIndex = (colorIndex + 1) % afterimageColors.Length;
            spriteIndex = (spriteIndex + 1) % afterimageSprites.Length;
        }

        private void OnDisable()
        {
            timer = 0f;
            wasDashing = false;
        }
    }
}