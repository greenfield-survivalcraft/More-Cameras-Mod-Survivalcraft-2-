using Engine;

namespace Game {
    public class CinematicCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private Vector3 m_currentDirection;
        private float m_smoothSpeed = 3f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public CinematicCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            m_currentDirection = previousCamera.ViewDirection;
            SetupPerspectiveCamera(m_fixedPosition, m_currentDirection, Vector3.UnitY);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 desiredDirection = targetPoint - m_fixedPosition;
            
            if (desiredDirection.LengthSquared() < 0.01f) {
                desiredDirection = Vector3.UnitZ;
            }
            
            float factor = MathUtils.Saturate(m_smoothSpeed * dt);
            m_currentDirection = Vector3.Lerp(m_currentDirection, desiredDirection, factor);
            SetupPerspectiveCamera(m_fixedPosition, m_currentDirection, Vector3.UnitY);
        }
    }
}