// 퀘스트 목표의 종류. 무엇을 세어 진행도를 올릴지 정한다.
public enum QuestGoalType
{
    // 플레이어가 카피바라를 직접 누른 횟수
    CapybaraTap,

    // 카피바라를 때려서 번 골드(직접 누르기와 오리 자동 공격)
    GoldEarned,

    // 어느 업그레이드든 레벨이 오른 횟수
    UpgradeLevelUp
}
