// 재화 종류마다 정해진 게임 규칙을 모은 확장 메서드.
public static class CurrencyTypeExtensions
{
    // 유료로 얻는 하드 커런시면 true다. 하드 커런시는 바뀌면 바로 저장한다.
    public static bool IsHardCurrency(this CurrencyType type)
    {
        // 젬과 루비는 하드 커런시, 나머지는 게임에서 버는 소프트 커런시다.
        switch (type)
        {
            case CurrencyType.Gem:
            case CurrencyType.Ruby:
                return true;
            default:
                return false;
        }
    }
}
