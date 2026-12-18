using UnityEngine;

namespace SliceALot.ClayTransition
{
    /// <summary>
    /// Показывает переход между клиентами. Фигуры подменяются рывками, сыр падает плавно.
    /// Без Play переход можно листать ползунком «Время».
    /// </summary>
    [ExecuteAlways]
    public sealed class ClayFilmPlayer : MonoBehaviour
    {
        static readonly int Boil = Shader.PropertyToID("_Boil");

        [SerializeField] ClayFilm film;
        [SerializeField] MeshFilter figures;
        [SerializeField] Transform cheese;

        [Header("Просмотр")]
        [Tooltip("Секунды от начала перехода"), SerializeField, Range(0f, 4.5f)] float time;
        [SerializeField, Range(0.1f, 2f)] float speed = 1f;
        [Tooltip("Пауза перед повтором, секунд"), SerializeField] float pauseBeforeRepeat = 1f;

        [Header("Сыр")]
        [SerializeField] float cheeseDropTime = 3.4f;
        [SerializeField] float cheeseFallDuration = 0.27f;
        [SerializeField] float cheeseDropHeight = 3.9f;
        [SerializeField] float cheeseRestHeight = 1.85f;

        [Header("Живая поверхность")]
        [Tooltip("Через сколько кадров чуть меняются отпечатки"), SerializeField] int framesPerBoil = 3;

        MaterialPropertyBlock _block;
        MeshRenderer _renderer;
        float _pause;

        void OnEnable()
        {
            if (Application.isPlaying) time = 0f;
            Show();
        }

        void OnValidate() => Show();

        void Update()
        {
            if (Application.isPlaying && film != null) Advance();
            Show();
        }

        void Advance()
        {
            if (time < film.Duration)
            {
                time = Mathf.Min(time + Time.deltaTime * speed, film.Duration);
                _pause = pauseBeforeRepeat;
                return;
            }
            _pause -= Time.deltaTime;
            if (_pause <= 0f) time = 0f;
        }

        void Show()
        {
            if (film == null || figures == null || film.frames == null || film.frames.Length == 0) return;

            int frame = Mathf.Clamp(Mathf.FloorToInt(time * film.framesPerSecond + 0.001f), 0, film.frames.Length - 1);
            if (figures.sharedMesh != film.frames[frame]) figures.sharedMesh = film.frames[frame];

            if (_renderer == null) _renderer = figures.GetComponent<MeshRenderer>();
            _block ??= new MaterialPropertyBlock();
            _block.SetFloat(Boil, frame / Mathf.Max(1, framesPerBoil) % 3 - 1);
            _renderer.SetPropertyBlock(_block);

            if (cheese != null) DropCheese();
        }

        void DropCheese()
        {
            float fallen = Mathf.Clamp01((time - cheeseDropTime) / cheeseFallDuration);
            float landed = Mathf.Max(0f, time - cheeseDropTime - cheeseFallDuration);
            float bounce = 0.22f * Mathf.Exp(-5f * landed) * Mathf.Abs(Mathf.Sin(landed * 11f));
            Vector3 position = cheese.localPosition;
            position.y = cheeseRestHeight + cheeseDropHeight * (1f - fallen * fallen) + bounce;
            cheese.localPosition = position;
            cheese.localRotation = Quaternion.Euler(0f, -25f * Mathf.Exp(-3f * Mathf.Max(0f, time - cheeseDropTime)), 0f);
        }
    }
}
