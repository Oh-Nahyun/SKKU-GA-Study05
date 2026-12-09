using System.Collections.Generic;
using UnityEngine;

// 일일 퀘스트 목록의 기획 값을 담는 테이블 에셋. 줄 순서가 화면의 기본 순서다.
[CreateAssetMenu(fileName = "QuestSpecTable", menuName = "Data/Quest Spec Table")]
public class QuestSpecTableSO : ScriptableObject
{
    [SerializeField] private List<QuestSpec> _specs = new List<QuestSpec>();

    public IReadOnlyList<QuestSpec> Specs => _specs;
}
