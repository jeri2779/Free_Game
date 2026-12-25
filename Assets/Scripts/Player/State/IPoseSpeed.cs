namespace Player
{
    // 지금 자세에서 낼 수 있는 속도입니다.
    public interface IPoseSpeed
    {
        float WalkSpeed { get; }

        // 대시할 수 있으면 1, 없으면 0입니다.
        float SprintRate { get; }
    }
}
