using System;

// 공지 한 건(번호, 종류, 제목, 내용)을 들고 있는 엔티티. 번호로 같음을 따진다.
public class Notice : IEquatable<Notice>
{
    public long Id { get; }
    public NoticeType Type { get; }
    public string Title { get; }
    public string Description { get; }

    public Notice(long id, NoticeType type, string title, string description)
    {
        // 정의되지 않은 종류는 태그를 그릴 수 없으므로 막는다
        if (!Enum.IsDefined(typeof(NoticeType), type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "알 수 없는 공지 종류입니다.");
        }

        // 제목이 없는 공지는 목록에 보일 것이 없으므로 막는다
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("공지 제목이 비어 있습니다.", nameof(title));
        }

        // 내용은 비어 있어도 되지만 null은 막는다
        if (description == null)
        {
            throw new ArgumentNullException(nameof(description), "공지 내용이 null입니다.");
        }

        // 검증한 값을 들고 있는다
        Id = id;
        Type = type;
        Title = title;
        Description = description;
    }

    public bool Equals(Notice other)
    {
        // 번호가 같으면 같은 공지다
        return other != null && Id == other.Id;
    }

    public override bool Equals(object obj)
    {
        // 공지끼리만 번호로 비교한다
        return Equals(obj as Notice);
    }

    public override int GetHashCode()
    {
        // 같음을 따지는 번호로 해시를 만든다
        return Id.GetHashCode();
    }
}
