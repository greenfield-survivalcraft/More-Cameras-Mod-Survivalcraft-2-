using Engine;

namespace Game {
    public class ExtremeCloseUpCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;
        private float m_ecuDistance = 1.2f;
        private float m_ecuHeight = 0.2f;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public ExtremeCloseUpCamera(GameWidget gameWidget) : base(gameWidget) { }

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
            Vector3 cameraPosition = targetPoint + new Vector3(0f, m_ecuHeight, m_ecuDistance);
            Vector3 direction = targetPoint - cameraPosition;
            
            SetupPerspectiveCamera(cameraPosition, direction, Vector3.UnitY);
        }
    }
}