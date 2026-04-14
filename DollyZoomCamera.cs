using Engine;

namespace Game {
    public class DollyZoomCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_dollyTime = 0f;
        private float m_dollyDuration = 5f;
        private float m_startDistance = 12f;
        private float m_endDistance = 3f;
        private bool m_playing = true;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public DollyZoomCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            m_playing = true;
            m_dollyTime = 0f;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            if (m_playing) {
                m_dollyTime += dt;
                if (m_dollyTime >= m_dollyDuration) {
                    m_playing = false;
                }
            }
            
            float t = MathUtils.Saturate(m_dollyTime / m_dollyDuration);
            float distance = MathUtils.Lerp(m_startDistance, m_endDistance, t);
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 cameraPosition = targetPoint + new Vector3(0f, 1.5f, distance);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}