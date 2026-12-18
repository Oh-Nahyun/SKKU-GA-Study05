using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버의 업그레이드 스펙표 JSON을 DTO로 받아 Console에 찍어 보는 테스트
public class UpgradeSpecTableTest : MonoBehaviour
{
    private const string UpgradeSpecPath = "/tables/upgrade_spec";

    private void Start()
    {
        // 스펙표를 받아 찍는다
        LoadAndLog().Forget();
    }

    private async UniTaskVoid LoadAndLog()
    {
        // 1. 서버에 스펙표를 요청하고 응답을 기다린다
        ServerResponse response = await ServerApi.GetAsync(UpgradeSpecPath);

        // 2. 요청이 실패하면 이유를 남기고 멈춘다
        if (!response.IsSuccess)
        {
            Debug.LogError($"업그레이드 스펙표를 받지 못했습니다 : {response.StatusCode}, {response.Body}");
            return;
        }

        // 3. 받은 JSON 원문을 찍는다
        Debug.Log(response.Body);

        // 4. JSON을 DTO로 바꾸고, 스펙 목록이 없으면 멈춘다
        UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);
        if (table == null || table.specs == null)
        {
            Debug.LogWarning("업그레이드 스펙표 응답에 specs가 없습니다.");
            return;
        }

        // 5. 줄마다 종류, 이름, 비용, 효과, 최대 레벨을 찍는다
        foreach (UpgradeSpecDTO spec in table.specs)
        {
            Debug.Log($"{spec.UpgradeType} {spec.name} : {spec.CostCurrencyType} {spec.base_cost} (x{spec.cost_growth_rate}), " +
                      $"효과 {spec.effect_per_level}/레벨, 최대 {spec.max_level}레벨");
        }
    }
}
