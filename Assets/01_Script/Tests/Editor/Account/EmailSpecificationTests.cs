using NUnit.Framework;

// 이메일 명세가 규칙대로 답하는지 확인하는 테스트.
public class EmailSpecificationTests
{
    [Test]
    public void 이름_골뱅이_도메인_점_끝_꼴이면_통과한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 「이름@도메인.끝」 꼴의 이메일을 묻는다.
        bool result = spec.IsSatisfiedBy("capy@game.com");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 앞뒤_공백과_대문자가_섞여도_꼴이_맞으면_통과한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 앞뒤에 공백이 있고 대문자가 섞인 이메일을 묻는다.
        bool result = spec.IsSatisfiedBy("  Capy@Game.COM  ");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 골뱅이가_없으면_실패한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: @가 없는 이메일을 묻는다.
        bool result = spec.IsSatisfiedBy("capygame.com");

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 도메인에_점이_없으면_실패한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: @ 뒤 도메인에 점이 없는 이메일을 묻는다.
        bool result = spec.IsSatisfiedBy("capy@gamecom");

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 가운데에_공백이_있으면_실패한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 이름 가운데에 공백이 든 이메일을 묻는다.
        bool result = spec.IsSatisfiedBy("ca py@game.com");

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void null이면_실패한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: null을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 예외 없이 실패해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자면_실패한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy(string.Empty);

        // 확인: 실패해야 한다.
        Assert.That(result, Is.False);
    }
}
