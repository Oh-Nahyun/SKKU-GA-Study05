using System;
using NUnit.Framework;

// 공지 엔티티가 잘못된 값을 생성자에서 막고 번호로 같음을 따지는지, DTO가 종류 이름을 읽는지 확인하는 테스트.
public class NoticeTests
{
    [Test]
    public void 번호_1_이벤트_제목_내용으로_만들면_그_값을_그대로_들고_있다()
    {
        // 준비와 실행: 번호 1, 이벤트, 제목, 내용으로 공지를 만든다.
        Notice notice = new Notice(1, NoticeType.Event, "제목", "내용");

        // 확인: 넣은 값을 그대로 들고 있어야 한다.
        Assert.That((notice.Id, notice.Type, notice.Title, notice.Description), Is.EqualTo((1L, NoticeType.Event, "제목", "내용")));
    }

    [Test]
    public void 내용이_빈_문자열이어도_만들_수_있다()
    {
        // 준비와 실행: 내용이 빈 문자열인 공지를 만든다.
        Notice notice = new Notice(1, NoticeType.Notice, "제목", "");

        // 확인: 내용이 빈 문자열이어야 한다.
        Assert.That(notice.Description, Is.Empty);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void 제목이_비어_있으면_ArgumentException을_던진다(string title)
    {
        // 실행과 확인: 제목이 비어 있으면 만들 수 없어야 한다.
        Assert.Throws<ArgumentException>(() => new Notice(1, NoticeType.Notice, title, "내용"));
    }

    [Test]
    public void 내용이_null이면_ArgumentNullException을_던진다()
    {
        // 실행과 확인: 내용이 null이면 만들 수 없어야 한다.
        Assert.Throws<ArgumentNullException>(() => new Notice(1, NoticeType.Notice, "제목", null));
    }

    [Test]
    public void 정의되지_않은_종류면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: 정의되지 않은 종류로는 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Notice(1, (NoticeType)99, "제목", "내용"));
    }

    [Test]
    public void 번호가_같으면_제목이_달라도_같은_공지다()
    {
        // 준비: 번호는 같고 제목이 다른 공지 둘을 만든다.
        Notice first = new Notice(1, NoticeType.Notice, "제목 A", "내용");
        Notice second = new Notice(1, NoticeType.Update, "제목 B", "내용");

        // 확인: 같은 공지여야 한다.
        Assert.That(first, Is.EqualTo(second));
    }

    [TestCase("Notice", NoticeType.Notice)]
    [TestCase("Event", NoticeType.Event)]
    [TestCase("Update", NoticeType.Update)]
    public void DTO의_종류_이름이_Notice_Event_Update면_그_종류로_읽는다(string type, NoticeType expected)
    {
        // 준비: 종류 이름을 넣은 DTO를 만든다.
        NoticeDTO dto = new NoticeDTO { Type = type };

        // 확인: 그 종류로 읽어야 한다.
        Assert.That(dto.NoticeType, Is.EqualTo(expected));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("공지")]
    [TestCase("notice")]
    [TestCase("1")]
    public void DTO의_종류_이름이_정의되지_않았으면_null로_읽는다(string type)
    {
        // 준비: 알 수 없는 종류 이름을 넣은 DTO를 만든다.
        NoticeDTO dto = new NoticeDTO { Type = type };

        // 확인: null로 읽어야 한다.
        Assert.That(dto.NoticeType, Is.Null);
    }
}
