namespace Player
{
    // 충돌체를 바꾸기 전에 읽은 접지 여부와 시선을 한 번의 이동 동안 유지합니다.
    public readonly struct MoveStep
    {
        public double CurrentTime { get; }
        public float DeltaTime { get; }
        public bool WasGrounded { get; }
        public float LookYaw { get; }
        public bool IsFirstView { get; }

        public MoveStep(double currentTime, float deltaTime, bool wasGrounded, float lookYaw, bool isFirstView)
        {
            CurrentTime = currentTime;
            DeltaTime = deltaTime;
            WasGrounded = wasGrounded;
            LookYaw = lookYaw;
            IsFirstView = isFirstView;
        }
    }
}
