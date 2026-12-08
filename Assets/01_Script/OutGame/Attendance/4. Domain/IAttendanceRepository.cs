// 출석 상태를 저장하고 불러오는 저장소의 약속.
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
