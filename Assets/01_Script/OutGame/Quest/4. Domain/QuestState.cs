// 퀘스트 하나의 상태. 진행 중 → 받기 가능 → 완료 순으로 바뀐다.
public enum QuestState
{
    // 목표를 아직 채우지 못했다
    InProgress,

    // 목표를 채웠고 보상을 받을 수 있다
    Claimable,

    // 보상을 받았다
    Completed
}
