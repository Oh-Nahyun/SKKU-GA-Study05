using System;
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
        // 버튼마다 연산 종류를 연결한다.
        _addButton.onClick.AddListener(() => OnOperationClicked(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationClicked(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationClicked(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationClicked(OperationType.Div));
    }

    private void OnDestroy()
    {
        // 연결한 버튼 이벤트를 해제한다.
        _addButton.onClick.RemoveAllListeners();
        _subButton.onClick.RemoveAllListeners();
        _mulButton.onClick.RemoveAllListeners();
        _divButton.onClick.RemoveAllListeners();
    }

    private async void OnOperationClicked(OperationType operation)
    {
        // 1. 두 입력값이 정수인지 확인한다. 서버는 정수만 받는다.
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "정수 두 개를 입력하세요";
            return;
        }

        // 2. 결과가 올 때까지 안내 문구를 띄운다.
        _resultText.text = "계산 중...";

        // 3. 서버에서 결과를 받아 온다. 실패하면 이유를 보여 준다.
        string message;
        try
        {
            string value = await _calculator.CalculateAsync(operation, number1, number2);
            message = $"결과 : {value}";
        }
        catch (Exception exception)
        {
            message = exception.Message;
        }

        // 4. 기다리는 동안 화면이 사라졌으면 그리지 않는다.
        if (this == null)
        {
            return;
        }

        // 5. 받은 결과나 실패 이유를 보여 준다.
        _resultText.text = message;
    }
}
