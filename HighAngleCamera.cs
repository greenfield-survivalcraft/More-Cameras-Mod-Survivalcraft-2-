using Engine;

namespace Game {
    public class HighAngleCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_highAngleHeight = 12f;
        private float m_highAngleDistance = 8f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public HighAngleCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector3 targetPoint = player.ComponentBody.Position;
            Vector3 cameraPosition = targetPoint + new Vector3(0f, m_highAngleHeight, -m_highAngleDistance);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}