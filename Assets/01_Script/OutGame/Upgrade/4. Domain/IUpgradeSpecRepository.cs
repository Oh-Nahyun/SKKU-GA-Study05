using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 업그레이드 기획 값(UpgradeSpec) 목록을 어딘가에서 불러오는 저장소 약속. 불러오기에 실패하면 예외를 던진다.
public interface IUpgradeSpecRepository
{
    UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync();
}
