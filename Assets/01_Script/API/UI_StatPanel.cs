using TMPro;
using UnityEngine;

// 능력치 탭: 공격·방어·마법·난이도 막대와 1레벨 기본 능력치를 보여 준다
public class UI_StatPanel : MonoBehaviour
{
    [Header("점수 막대")]
    [SerializeField] private UI_StatBar _attackBar;
    [SerializeField] private UI_StatBar _defenseBar;
    [SerializeField] private UI_StatBar _magicBar;
    [SerializeField] private UI_StatBar _difficultyBar;

    [Header("기본 능력치")]
    [SerializeField] private TMP_Text _statsText;

    [Header("막대가 차례로 차오르는 간격(초)")]
    [SerializeField] private float _barStagger = 0.08f;

    // 지금 보여 주는 챔피언의 점수 (탭을 다시 열 때 막대를 다시 채우는 데 쓴다)
    private ChampionInfoDTO _info;

    private void OnEnable()
    {
        // 능력치 탭을 열 때마다 막대가 다시 차오르게 한다
        if (_info != null)
        {
            PlayBars();
        }
    }

    public void Show(ChampionDTO champion)
    {
        // 1. 점수를 기억하고 막대 네 개를 차례로 채운다
        _info = champion.info;
        PlayBars();

        // 2. 자원이 없는 챔피언(가렌 등)은 자원 칸을 '없음'으로 쓴다
        ChampionStatsDTO s = champion.stats;
        string resource = s.mp > 0f ? Stat(champion.partype, s.mp, s.mpperlevel) : "자원  없음";

        // 3. 기본 능력치를 두 칸씩 나눠 쓴다 (괄호는 레벨당 증가량)
        _statsText.text =
            $"{Stat("체력", s.hp, s.hpperlevel)}<pos=50%>{Stat("공격력", s.attackdamage, s.attackdamageperlevel)}\n" +
            $"{resource}<pos=50%>공격 속도  {s.attackspeed:0.###}{Growth(s.attackspeedperlevel, "%")}\n" +
            $"{Stat("방어력", s.armor, s.armorperlevel)}<pos=50%>{Stat("마법 저항력", s.spellblock, s.spellblockperlevel)}\n" +
            $"이동 속도  {s.movespeed:0}<pos=50%>사거리  {s.attackrange:0}";
    }

    public void Clear()
    {
        // 막대와 능력치 글자를 비운다
        _info = null;
        _attackBar.Clear();
        _defenseBar.Clear();
        _magicBar.Clear();
        _difficultyBar.Clear();
        _statsText.text = string.Empty;
    }

    private void PlayBars()
    {
        // 위에서부터 조금씩 늦게 차오르게 한다
        _attackBar.Show(_info.attack, 0f);
        _defenseBar.Show(_info.defense, _barStagger);
        _magicBar.Show(_info.magic, _barStagger * 2f);
        _difficultyBar.Show(_info.difficulty, _barStagger * 3f);
    }

    private static string Stat(string label, float value, float perLevel)
    {
        // "체력  590 (+96)"처럼 이름, 값, 레벨당 증가량을 이어 쓴다
        return $"{label}  {value:0.##}{Growth(perLevel, string.Empty)}";
    }

    private static string Growth(float perLevel, string unit)
    {
        // 레벨당 증가량이 있으면 흐린 색 괄호로 붙인다
        return perLevel > 0f ? $" <color=#8C96AA>(+{perLevel:0.##}{unit})</color>" : string.Empty;
    }
}
