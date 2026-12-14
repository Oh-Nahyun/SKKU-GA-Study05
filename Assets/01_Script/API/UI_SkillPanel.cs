using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

// 스킬 탭: 패시브와 Q·W·E·R 다섯 줄을 채운다
public class UI_SkillPanel : MonoBehaviour
{
    private static readonly string[] KeyLabels = { "P", "Q", "W", "E", "R" };
    private static readonly Regex TagPattern = new Regex("<[^>]+>");

    [Tooltip("패시브, Q, W, E, R 순서")]
    [SerializeField] private UI_SkillRow[] _rows;
    [SerializeField] private ScrollRect _scroll;

    [Header("줄이 차례로 나타나는 간격(초)")]
    [SerializeField] private float _rowStagger = 0.07f;

    // 보여 줄 스킬이 채워져 있는지 (탭을 다시 열 때 연출을 다시 하는 데 쓴다)
    private bool _hasContent;

    private void OnEnable()
    {
        // 스킬 탭을 열 때마다 줄이 차례로 나타나게 한다
        if (_hasContent)
        {
            PlayReveal();
        }
    }

    public void Show(ChampionDTO champion, Texture2D[] icons)
    {
        // 1. 첫 줄은 패시브다. 재사용 대기시간과 비용이 없다
        _rows[0].Show(KeyLabels[0], champion.passive.name, string.Empty, CleanDescription(champion.passive.description), icons[0]);

        // 2. 나머지 줄은 Q·W·E·R 스킬이다
        for (int i = 1; i < _rows.Length; i++)
        {
            ChampionSpellDTO spell = champion.spells[i - 1];
            _rows[i].Show(KeyLabels[i], spell.name, MakeDetail(spell, champion.partype), CleanDescription(spell.description), icons[i]);
        }

        // 3. 앞 챔피언에서 내려 둔 스크롤을 맨 위로 되돌린다
        _scroll.StopMovement();
        _scroll.content.anchoredPosition = Vector2.zero;

        // 4. 줄을 위에서부터 차례로 나타나게 한다
        _hasContent = true;
        PlayReveal();
    }

    public void Clear()
    {
        // 모든 줄을 비운다
        _hasContent = false;
        foreach (UI_SkillRow row in _rows)
        {
            row.Clear();
        }
    }

    private void PlayReveal()
    {
        // 줄마다 조금씩 늦게 나타나게 한다
        for (int i = 0; i < _rows.Length; i++)
        {
            _rows[i].PlayReveal(i * _rowStagger);
        }
    }

    private static string MakeDetail(ChampionSpellDTO spell, string resourceName)
    {
        // 1. 재사용 대기시간을 쓴다 ("7/6/5" → 레벨별 값)
        string detail = $"재사용 대기시간 {spell.cooldownBurn}초";

        // 2. 비용이 있으면 자원 이름(마나, 기력 등)과 함께 덧붙인다
        if (!string.IsNullOrEmpty(spell.costBurn) && spell.costBurn != "0")
        {
            detail += $"  ·  {resourceName} {spell.costBurn}";
        }

        return detail;
    }

    private static string CleanDescription(string description)
    {
        // 1. 설명 속 <br>은 줄바꿈으로 바꾼다
        string text = description.Replace("<br>", "\n");

        // 2. <magicDamage> 같은 Riot 전용 태그는 TMP가 그대로 찍으므로 지운다
        text = TagPattern.Replace(text, string.Empty);

        // 3. 빈 줄이 여러 번 이어지면 하나로 줄인다
        return Regex.Replace(text, "\n{3,}", "\n\n").Trim();
    }
}
