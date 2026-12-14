using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class DataDragonApi
{
    private const string BaseUrl = "https://ddragon.leagueoflegends.com";
    private const string Language = "ko_KR";

    public async Task<string> LoadLatestVersionAsync()
    {
        string json = await GetTextAsync($"{BaseUrl}/api/versions.json");
        string[] versions = JsonConvert.DeserializeObject<string[]>(json);

        if (versions == null || versions.Length == 0)
        {
            throw new FormatException("버전 목록이 비어 있습니다.");
        }

        return versions[0];
    }

    public async Task<Dictionary<string, ChampionDTO>> LoadChampionListAsync(string version)
    {
        string json = await GetTextAsync($"{BaseUrl}/cdn/{version}/data/{Language}/champion.json");

        return ParseChampionData(json);
    }

    public async Task<ChampionDTO> LoadChampionAsync(string version, string championId)
    {
        string json = await GetTextAsync($"{BaseUrl}/cdn/{version}/data/{Language}/champion/{championId}.json");
        Dictionary<string, ChampionDTO> data = ParseChampionData(json);

        if (!data.TryGetValue(championId, out ChampionDTO champion))
        {
            throw new FormatException($"{championId} 상세 JSON에 챔피언이 없습니다.");
        }

        return champion;
    }

    public Task<Texture2D> LoadSplashAsync(string championId, int skinNum = 0)
    {
        // 스킨 번호(0은 기본 스킨)에 맞는 스플래시 아트를 받는다
        return GetTextureAsync($"{BaseUrl}/cdn/img/champion/splash/{championId}_{skinNum}.jpg");
    }

    public Task<Texture2D> LoadLoadingArtAsync(string championId)
    {
        // 로딩 화면용 세로 그림(308×560)을 받는다
        return GetTextureAsync($"{BaseUrl}/cdn/img/champion/loading/{championId}_0.jpg");
    }

    public Task<Texture2D> LoadSpellIconAsync(string version, string fileName)
    {
        // Q·W·E·R 스킬 아이콘을 받는다
        return GetTextureAsync($"{BaseUrl}/cdn/{version}/img/spell/{fileName}");
    }

    public Task<Texture2D> LoadPassiveIconAsync(string version, string fileName)
    {
        // 패시브 아이콘을 받는다 (스킬과 폴더가 다르다)
        return GetTextureAsync($"{BaseUrl}/cdn/{version}/img/passive/{fileName}");
    }

    private static Dictionary<string, ChampionDTO> ParseChampionData(string json)
    {
        ChampionListDTO list;
        try
        {
            list = JsonConvert.DeserializeObject<ChampionListDTO>(json);
        }
        catch (JsonException exception)
        {
            throw new FormatException($"챔피언 JSON을 읽지 못했습니다: {exception.Message}", exception);
        }

        if (list == null || list.data == null)
        {
            throw new FormatException("챔피언 JSON에 data가 없습니다.");
        }

        return list.data;
    }

    private static async Task<string> GetTextAsync(string url)
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);

        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"데이터를 받지 못했습니다: {request.responseCode}, {request.error} ({url})");
        }

        return request.downloadHandler.text;
    }

    private static async Task<Texture2D> GetTextureAsync(string url)
    {
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);

        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"그림을 받지 못했습니다: {request.responseCode}, {request.error} ({url})");
        }

        return DownloadHandlerTexture.GetContent(request);
    }
}
