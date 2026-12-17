using NUnit.Framework;

// 재화 종류마다 하드 커런시인지 정한 규칙을 확인하는 테스트.
public class CurrencyTypeExtensionsTests
{
    [Test]
    public void 골드는_하드_커런시가_아니다()
    {
        // 실행과 확인: 골드는 false여야 한다.
        Assert.That(CurrencyType.Gold.IsHardCurrency(), Is.False);
    }

    [Test]
    public void 젬은_하드_커런시다()
    {
        // 실행과 확인: 젬은 true여야 한다.
        Assert.That(CurrencyType.Gem.IsHardCurrency(), Is.True);
    }

    [Test]
    public void 루비는_하드_커런시다()
    {
        // 실행과 확인: 루비는 true여야 한다.
        Assert.That(CurrencyType.Ruby.IsHardCurrency(), Is.True);
    }
}
