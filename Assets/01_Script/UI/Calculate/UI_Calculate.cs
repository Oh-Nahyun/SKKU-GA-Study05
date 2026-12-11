using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 두 숫자를 입력받고 연산 버튼을 누르면 서버 계산 결과를 텍스트로 보여 주는 계산기 화면
public class UI_Calculate : MonoBehaviour
{
    [Header("계산 요청")]
    [SerializeField] private CalculateTest _calculator;

    [Header("입력")]
    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;

    [Header("연산 버튼")]
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;

    [Header("결과")]
    [SerializeField] private TMP_Text _resultText;

    private void Start()
    {
        // 버튼마다 서버의 연산 이름을 연결한다.
        _addButton.onClick.AddListener(() => OnOperationClicked("add"));
        _subButton.onClick.AddListener(() => OnOperationClicked("sub"));
        _mulButton.onClick.AddListener(() => OnOperationClicked("mul"));
        _divButton.onClick.AddListener(() => OnOperationClicked("div"));
    }

    private void OnDestroy()
    {
        // 연결한 버튼 이벤트를 해제한다.
        _addButton.onClick.RemoveAllListeners();
        _subButton.onClick.RemoveAllListeners();
        _mulButton.onClick.RemoveAllListeners();
        _divButton.onClick.RemoveAllListeners();
    }

    private void OnOperationClicked(string operation)
    {
        // 1. 두 입력값이 정수인지 확인한다. 서버는 정수만 받는다.
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "정수 두 개를 입력하세요";
            return;
        }

        // 2. 계산을 맡기고 결과가 올 때까지 안내 문구를 띄운다.
        _resultText.text = "계산 중...";
        _calculator.Calculate(operation, number1, number2, ShowResult, ShowError);
    }

    private void ShowResult(string value)
    {
        // 받은 결과 값을 보여 준다.
        _resultText.text = $"결과 : {value}";
    }

    private void ShowError(string message)
    {
        // 실패 이유를 보여 준다.
        _resultText.text = message;
    }
}
