using Engine;

namespace Game {
    public class TrackingCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private Vector3 m_currentPosition;
        private float m_trackingSpeed = 2f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public TrackingCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            m_currentPosition = m_fixedPosition;
            SetupPerspectiveCamera(m_currentPosition, previousCamera.ViewDirection, Vector3.UnitY);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 desiredPosition = targetPoint + new Vector3(0f, 1f, 5f);
            
            float factor = MathUtils.Saturate(m_trackingSpeed * dt);
            m_currentPosition = Vector3.Lerp(m_currentPosition, desiredPosition, factor);
            
            Vector3 direction = targetPoint - m_currentPosition;
            
            if (direction.LengthSquared() < 0.01f) {
                direction = Vector3.UnitZ;
            }
            
            SetupPerspectiveCamera(m_currentPosition, direction, Vector3.UnitY);
        }
    }
}