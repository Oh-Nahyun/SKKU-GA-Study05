using System.Threading.Tasks;

// 출석 보상 테이블을 어딘가에서 불러오는 저장소 약속. 불러오기에 실패하면 예외를 던진다.
public interface IAttendanceRewardTableRepository
{
    Task<AttendanceRewardTable> LoadAsync();
}
