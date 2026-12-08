using System;
using NUnit.Framework;
using UnityEngine;

// 출석 저장소가 계정별 PlayerPrefs 키로 출석을 저장하고, 없거나 깨진 값은 기본 출석으로 불러오는지 확인하는 테스트.
public class AttendancePlayerPrefsRepositoryTests
{
    private const string EmailA = "attendance-test-a@example.com";
    private const string EmailB = "attendance-test-b@example.com";
    private const string ClaimedCountKeyA = EmailA + "_Attendance_ClaimedCount";
    private const string LastClaimDateKeyA = EmailA + "_Attendance_LastClaimDate";
    private const string Dec8Text = "2026-12-08";

    private static readonly DateTime Dec8 = new DateTime(2026, 12, 8);
    private static readonly DateTime Dec9 = new DateTime(2026, 12, 9);
    private static readonly DateTime Dec10 = new DateTime(2026, 12, 10);

    [SetUp]
    public void SetUp()
    {
        // 두 테스트 이메일의 출석 키 4개를 지워 깨끗하게 시작한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [TearDown]
    public void TearDown()
    {
        // 두 테스트 이메일의 출석 키 4개를 지워 테스트가 쓴 PlayerPrefs 키를 정리한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [Test]
    public void 이메일_A로_받은_칸_수_3_마지막으로_받은_날_2026_12_08인_출석을_저장한_뒤_이메일_A로_새로_만든_저장소에서_불러오면_ClaimedCount_3_LastClaimDate_2026_12_08이다()
    {
        // 준비: 이메일 A로 (3칸, 2026-12-08) 출석을 저장한다.
        new AttendancePlayerPrefsRepository(EmailA).Save(new Attendance(3, Dec8));

        // 실행: 이메일 A로 새로 만든 저장소에서 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 받은 칸 수 3, 마지막으로 받은 날 2026-12-08이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Dec8));
    }

    [Test]
    public void 이메일_A로_받은_칸_수_3_마지막으로_받은_날_2026_12_08인_출석을_저장하면_PlayerPrefs의_A_Attendance_ClaimedCount가_3_A_Attendance_LastClaimDate가_2026_12_08이다()
    {
        // 준비: 이메일 A의 저장소를 만든다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);

        // 실행: (3칸, 2026-12-08) 출석을 저장한다.
        repository.Save(new Attendance(3, Dec8));

        // 확인: 두 키에 3과 "2026-12-08"이 있어야 한다.
        Assert.That(PlayerPrefs.GetInt(ClaimedCountKeyA, -1), Is.EqualTo(3));
        Assert.That(PlayerPrefs.GetString(LastClaimDateKeyA, null), Is.EqualTo(Dec8Text));
    }

    [Test]
    public void 이메일_A로_1칸_2026_12_09을_저장한_뒤_2칸_2026_12_10을_저장하고_불러오면_ClaimedCount_2_LastClaimDate_2026_12_10이다()
    {
        // 준비: 이메일 A로 (1칸, 2026-12-09)을 저장한 뒤 (2칸, 2026-12-10)을 저장한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(1, Dec9));
        repository.Save(new Attendance(2, Dec10));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수 2, 마지막으로 받은 날 2026-12-10이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(2));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void 이메일_A로_3칸_2026_12_08_이메일_B로_1칸_2026_12_10을_저장하면_이메일_A로_불러올_때_ClaimedCount_3_LastClaimDate_2026_12_08이다()
    {
        // 준비: 이메일 A로 (3칸, 2026-12-08), 이메일 B로 (1칸, 2026-12-10)을 저장한다.
        var repositoryA = new AttendancePlayerPrefsRepository(EmailA);
        repositoryA.Save(new Attendance(3, Dec8));
        new AttendancePlayerPrefsRepository(EmailB).Save(new Attendance(1, Dec10));

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = repositoryA.Load();

        // 확인: 받은 칸 수 3, 마지막으로 받은 날 2026-12-08이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Dec8));
    }

    [Test]
    public void 저장한_적_없는_이메일_A로_불러오면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 저장한 적 없는 이메일 A의 저장소를 만든다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수 0, 마지막으로 받은 날 없음이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 이메일_A로_3칸_2026_12_08을_저장한_뒤_이메일_B로_불러오면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A로 (3칸, 2026-12-08)을 저장한다.
        new AttendancePlayerPrefsRepository(EmailA).Save(new Attendance(3, Dec8));

        // 실행: 이메일 B로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailB).Load();

        // 확인: 받은 칸 수 0, 마지막으로 받은 날 없음이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 기본_출석_0칸_날짜_없음을_저장하고_불러오면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A로 기본 출석(0칸, 날짜 없음)을 저장한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(0, null));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수 0, 마지막으로 받은 날 없음이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 받은_칸_수_7_마지막으로_받은_날_2026_12_10인_출석을_저장하고_불러오면_ClaimedCount_7_LastClaimDate_2026_12_10이다()
    {
        // 준비: 이메일 A로 (7칸, 2026-12-10) 출석을 저장한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(7, Dec10));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수 7, 마지막으로 받은 날 2026-12-10이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(Dec10));
    }

    [Test]
    public void 마지막으로_받은_날이_2026_12_08_15_30인_출석을_저장하고_불러오면_LastClaimDate가_2026_12_08_00_00이다()
    {
        // 준비: 이메일 A로 마지막으로 받은 날이 2026-12-08 15:30인 출석을 저장한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(1, new DateTime(2026, 12, 8, 15, 30, 0)));

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 마지막으로 받은 날이 2026-12-08 00:00이어야 한다.
        Assert.That(loaded.LastClaimDate, Is.EqualTo(new DateTime(2026, 12, 8, 0, 0, 0)));
    }

    [Test]
    public void 이메일_A로_3칸_2026_12_08을_저장한_뒤_기본_출석_0칸_날짜_없음을_저장하면_A_Attendance_LastClaimDate_키가_없다()
    {
        // 준비: 이메일 A로 (3칸, 2026-12-08)을 저장한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(3, Dec8));

        // 실행: 기본 출석(0칸, 날짜 없음)을 저장한다.
        repository.Save(new Attendance(0, null));

        // 확인: 날짜 키가 없어야 한다.
        Assert.That(PlayerPrefs.HasKey(LastClaimDateKeyA), Is.EqualTo(false));
    }

    [Test]
    public void 이메일_A로_3칸_2026_12_08을_저장한_뒤_A_Attendance_ClaimedCount와_A_Attendance_LastClaimDate_두_키를_지우고_불러오면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A로 (3칸, 2026-12-08)을 저장한 뒤 두 키를 지운다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        repository.Save(new Attendance(3, Dec8));
        PlayerPrefs.DeleteKey(ClaimedCountKeyA);
        PlayerPrefs.DeleteKey(LastClaimDateKeyA);

        // 실행: 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 받은 칸 수 0, 마지막으로 받은 날 없음이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void A_Attendance_ClaimedCount가_8_A_Attendance_LastClaimDate가_2026_12_08이면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A의 키에 받은 칸 수 8과 날짜 "2026-12-08"을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKeyA, 8);
        PlayerPrefs.SetString(LastClaimDateKeyA, Dec8Text);

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 기본 출석(0칸, 날짜 없음)이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void A_Attendance_ClaimedCount가_마이너스_1_A_Attendance_LastClaimDate가_2026_12_08이면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A의 키에 받은 칸 수 -1과 날짜 "2026-12-08"을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKeyA, -1);
        PlayerPrefs.SetString(LastClaimDateKeyA, Dec8Text);

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 기본 출석(0칸, 날짜 없음)이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void A_Attendance_ClaimedCount가_3_A_Attendance_LastClaimDate가_not_a_date이면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A의 키에 받은 칸 수 3과 날짜 "not-a-date"를 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKeyA, 3);
        PlayerPrefs.SetString(LastClaimDateKeyA, "not-a-date");

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 기본 출석(0칸, 날짜 없음)이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void A_Attendance_ClaimedCount가_3이고_A_Attendance_LastClaimDate_키가_없으면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A의 받은 칸 수 키에만 3을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKeyA, 3);

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 기본 출석(0칸, 날짜 없음)이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void A_Attendance_ClaimedCount가_0이고_A_Attendance_LastClaimDate가_2026_12_08이면_ClaimedCount_0_LastClaimDate_null이다()
    {
        // 준비: 이메일 A의 키에 받은 칸 수 0과 날짜 "2026-12-08"을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKeyA, 0);
        PlayerPrefs.SetString(LastClaimDateKeyA, Dec8Text);

        // 실행: 이메일 A로 불러온다.
        Attendance loaded = new AttendancePlayerPrefsRepository(EmailA).Load();

        // 확인: 기본 출석(0칸, 날짜 없음)이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    [Test]
    public void 이메일이_null이면_ArgumentException을_던진다()
    {
        // 준비: 이메일이 null인 저장소를 만드는 일을 정한다.
        TestDelegate create = () => new AttendancePlayerPrefsRepository(null);

        // 실행과 확인: 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 이메일이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 준비: 이메일이 빈 문자열인 저장소를 만드는 일을 정한다.
        TestDelegate create = () => new AttendancePlayerPrefsRepository("");

        // 실행과 확인: 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 출석이_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 이메일 A의 저장소로 null 출석을 저장하는 일을 정한다.
        var repository = new AttendancePlayerPrefsRepository(EmailA);
        TestDelegate save = () => repository.Save(null);

        // 실행과 확인: null 인자 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(save);
    }

    private static void DeleteKeys(string email)
    {
        // 이메일의 받은 칸 수 키와 마지막으로 받은 날 키를 지운다.
        PlayerPrefs.DeleteKey(email + "_Attendance_ClaimedCount");
        PlayerPrefs.DeleteKey(email + "_Attendance_LastClaimDate");
    }
}
