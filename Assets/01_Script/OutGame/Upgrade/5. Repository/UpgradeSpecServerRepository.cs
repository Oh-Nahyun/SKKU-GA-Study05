using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버에서 업그레이드 스펙 JSON을 DTO로 받아 UpgradeSpec 목록으로 바꾸는 저장소.
public class UpgradeSpecServerRepository : IUpgradeSpecRepository
{
    private const string UpgradeSpecPath = "/tables/upgrade_spec";

    public async UniTask<IReadOnlyList<UpgradeSpec>> LoadAsync()
    {
        // 1. 서버에 스펙표를 요청하고 응답을 기다린다
        ServerResponse response = await ServerApi.GetAsync(UpgradeSpecPath);

        // 2. 요청이 실패하면 응답 코드와 내용을 담아 예외를 던진다
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"업그레이드 스펙표를 받지 못했습니다: {response.StatusCode}, {response.Body}");
        }

        // 3. 받은 JSON을 DTO로 바꾸고, 그 DTO를 UpgradeSpec 목록으로 바꾼다
        UpgradeSpecTableDTO table = ParseJson(response.Body);
        return ToSpecs(table);
    }

    private static UpgradeSpecTableDTO ParseJson(string json)
    {
        // 1. 내용이 비어 있으면 읽을 것이 없다
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new FormatException("업그레이드 스펙 JSON이 비어 있습니다.");
        }

        // 2. JSON을 DTO로 바꾼다. 형식이 틀리면 JsonUtility가 ArgumentException을 던진다
        UpgradeSpecTableDTO table;
        try
        {
            table = JsonUtility.FromJson<UpgradeSpecTableDTO>(json);
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"업그레이드 스펙 JSON을 읽지 못했습니다: {exception.Message}", exception);
        }

        // 3. 스펙 목록이 없는 응답은 쓸 수 없다
        if (table == null || table.specs == null)
        {
            throw new FormatException("업그레이드 스펙 JSON에 specs가 없습니다.");
        }

        return table;
    }

    private static List<UpgradeSpec> ToSpecs(UpgradeSpecTableDTO table)
    {
        var specs = new List<UpgradeSpec>();
        foreach (UpgradeSpecDTO dto in table.specs)
        {
            // 1. 빈 줄은 쓸 수 없다
            if (dto == null)
            {
                throw new FormatException("업그레이드 스펙표에 빈 줄이 있습니다.");
            }

            // 2. 종류와 재화 이름이 정의된 값인지 확인한다
            UpgradeType? type = dto.UpgradeType;
            if (type == null)
            {
                throw new FormatException($"알 수 없는 업그레이드 종류입니다: {dto.type}");
            }

            if (dto.CostCurrencyType == CurrencyType.Count)
            {
                throw new FormatException($"[{dto.type}] 알 수 없는 비용 재화입니다: {dto.cost_currency_type}");
            }

            // 3. DTO 값으로 기획 값을 만든다
            specs.Add(new UpgradeSpec(type.Value, dto.name, dto.description_format, dto.CostCurrencyType,
                dto.base_cost, dto.cost_growth_rate, dto.effect_per_level, dto.max_level));
        }

        return specs;
    }
}
