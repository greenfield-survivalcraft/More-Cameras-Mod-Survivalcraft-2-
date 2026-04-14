using Engine;

namespace Game {
    public class ZoomCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_zoomLevel = 1f;
        private float m_baseDistance = 8f;
        private float m_zoomSpeed = 2f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public ZoomCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            Vector2 walkOrder = player.ComponentLocomotion.WalkOrder;
            float speed = walkOrder.Length();
            float targetZoom = 1f + MathUtils.Saturate(speed / 5f) * 2f;
            m_zoomLevel = MathUtils.Lerp(m_zoomLevel, targetZoom, m_zoomSpeed * dt);
            
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            float currentDistance = m_baseDistance / m_zoomLevel;
            Vector3 cameraPosition = targetPoint + new Vector3(0f, 1f, currentDistance);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}