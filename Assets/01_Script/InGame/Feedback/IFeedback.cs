// 맞았을 때 재생하는 연출의 약속. 클릭 정보를 받아 연출에 쓴다.
public interface IFeedback
{
    void Play(ClickInfo clickInfo);
}
