using Engine;

namespace Game {
    public class ActionCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_shakeIntensity = 0f;
        private float m_shakeDuration = 0f;
        private Random m_random = new Random();

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public ActionCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 direction = targetPoint - m_fixedPosition;
            
            Vector3 shakeOffset = Vector3.Zero;
            if (m_shakeDuration > 0f) {
                m_shakeDuration -= dt;
                float intensity = m_shakeIntensity * (m_shakeDuration + 0.5f);
                shakeOffset = new Vector3(
                    (m_random.Float(-1f, 1f) * intensity) * dt * 10f,
                    (m_random.Float(-1f, 1f) * intensity * 0.5f) * dt * 10f,
                    0f
                );
            } else {
                m_shakeIntensity = 0f;
            }
            
            SetupPerspectiveCamera(m_fixedPosition + shakeOffset, direction, Vector3.UnitY);
        }
        
        public void Shake(float intensity, float duration) {
            m_shakeIntensity = System.Math.Max(m_shakeIntensity, intensity);
            m_shakeDuration = System.Math.Max(m_shakeDuration, duration);
        }
    }
}