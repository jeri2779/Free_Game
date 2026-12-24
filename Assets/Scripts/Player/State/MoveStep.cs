namespace Player
{
    // 충돌체를 바꾸기 전에 읽은 접지 여부를 한 번의 이동 동안 유지합니다.
    public readonly struct MoveStep
    {
        public double CurrentTime { get; }
        public float DeltaTime { get; }
        public bool WasGrounded { get; }

        public MoveStep(double currentTime, float deltaTime, bool wasGrounded)
        {
            CurrentTime = currentTime;
            DeltaTime = deltaTime;
            WasGrounded = wasGrounded;
        }
    }
}
