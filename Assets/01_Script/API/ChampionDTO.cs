using System;
using System.Collections.Generic;

[Serializable]
public class ChampionDTO
{
    public string id;
    public string key;
    public string name;
    public string title;
    public string blurb;
    public string lore;
    public List<string> tags;
    public ChampionImageDTO image;

    // 아래는 상세 JSON(champion/{Id}.json)에만 들어 있다
    public string partype;
    public ChampionInfoDTO info;
    public ChampionStatsDTO stats;
    public ChampionPassiveDTO passive;
    public List<ChampionSpellDTO> spells;
    public List<ChampionSkinDTO> skins;
}

[Serializable]
public class ChampionImageDTO
{
    public string full;
}

[Serializable]
public class ChampionListDTO
{
    public string version;
    public Dictionary<string, ChampionDTO> data;
}

// 공격·방어·마법·난이도 점수 (0~10)
[Serializable]
public class ChampionInfoDTO
{
    public int attack;
    public int defense;
    public int magic;
    public int difficulty;
}

// 1레벨 기본 능력치와 레벨당 증가량
[Serializable]
public class ChampionStatsDTO
{
    public float hp;
    public float hpperlevel;
    public float mp;
    public float mpperlevel;
    public float movespeed;
    public float armor;
    public float armorperlevel;
    public float spellblock;
    public float spellblockperlevel;
    public float attackrange;
    public float attackdamage;
    public float attackdamageperlevel;
    public float attackspeed;
    public float attackspeedperlevel;
}

// 패시브 스킬 (재사용 대기시간과 비용이 없다)
[Serializable]
public class ChampionPassiveDTO
{
    public string name;
    public string description;
    public ChampionImageDTO image;
}

// Q·W·E·R 스킬 (cooldownBurn, costBurn은 레벨별 값을 "/"로 이은 글자다)
[Serializable]
public class ChampionSpellDTO
{
    public string id;
    public string name;
    public string description;
    public string cooldownBurn;
    public string costBurn;
    public ChampionImageDTO image;
}

// 스킨 한 벌 (num으로 스플래시 주소 {Id}_{num}.jpg를 만든다)
[Serializable]
public class ChampionSkinDTO
{
    public int num;
    public string name;

    // 다른 스킨의 색 변형이면 그 스킨 번호가 들어 있다 (변형은 스플래시가 따로 없다)
    public int? parentSkin;
}
