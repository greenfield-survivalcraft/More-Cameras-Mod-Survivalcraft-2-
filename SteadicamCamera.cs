using Engine;

namespace Game {
    public class SteadicamCamera : FixedCamera {
        private Vector3 m_currentPosition;
        private Vector3 m_currentDirection;
        private bool m_positionSaved;
        private float m_smoothing = 8f;
        private float m_positionSmoothing = 5f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public SteadicamCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_currentPosition = previousCamera.ViewPosition;
            m_currentDirection = previousCamera.ViewDirection;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_currentPosition, m_currentDirection, Vector3.UnitY);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 idealPosition = targetPoint + new Vector3(0f, 1.5f, 5f);
            Vector3 idealDirection = targetPoint - idealPosition;
            
            float factor = MathUtils.Saturate(m_positionSmoothing * dt);
            m_currentPosition = Vector3.Lerp(m_currentPosition, idealPosition, factor);
            
            float dirFactor = MathUtils.Saturate(m_smoothing * dt);
            m_currentDirection = Vector3.Lerp(m_currentDirection, idealDirection, dirFactor);
            
            SetupPerspectiveCamera(m_currentPosition, m_currentDirection, Vector3.UnitY);
        }
    }
}