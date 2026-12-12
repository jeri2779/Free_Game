using UnityEngine;

namespace Player
{
    [System.Serializable]
    public sealed class MotionSettings
    {
        [SerializeField] private GroundSettings groundSettings;
        [SerializeField] private AirSettings airSettings;
        [SerializeField] private JumpSettings jumpSettings;
        [SerializeField] private GravitySettings gravitySettings;
        [SerializeField] private SprintSettings sprintSettings;
        [SerializeField] private CrouchSettings crouchSettings;
        [SerializeField] private TurnSettings turnSettings;

        public GroundSettings GroundSettings => groundSettings;
        public AirSettings AirSettings => airSettings;
        public JumpSettings JumpSettings => jumpSettings;
        public GravitySettings GravitySettings => gravitySettings;
        public SprintSettings SprintSettings => sprintSettings;
        public CrouchSettings CrouchSettings => crouchSettings;
        public TurnSettings TurnSettings => turnSettings;
    }
}
