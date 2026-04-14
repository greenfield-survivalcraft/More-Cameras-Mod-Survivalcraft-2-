using Engine;

namespace Game {
    public class FollowCamera : FixedCamera {
        private Vector3 m_fixedPosition;
        private bool m_positionSaved;

        public override bool UsesMovementControls => false;
        public override bool IsEntityControlEnabled => true;

        public FollowCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera) {
            m_fixedPosition = previousCamera.ViewPosition;
            m_positionSaved = true;
            SetupPerspectiveCamera(m_fixedPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt) {
            if (!m_positionSaved) return;
            
            ComponentPlayer player = GameWidget.PlayerData?.ComponentPlayer;
            if (player == null) return;
            
            // CORREGIDO: Usar ComponentCreatureModel (heredado de ComponentCreature)
            Vector3 targetPoint = player.ComponentCreatureModel.EyePosition;
            Vector3 direction = targetPoint - m_fixedPosition;
            
            if (direction.LengthSquared() < 0.01f) {
                direction = Vector3.UnitZ;
            }
            
            SetupPerspectiveCamera(m_fixedPosition, direction, Vector3.UnitY);
        }
    }
}