using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 입력칸의 두 수를 버튼(+, -, *, /)으로 서버의 사칙연산 API에 보내고, 결과를 텍스트로 보여 주는 GUI 계산기
public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    // 서버 경로는 /add, /sub, /mul, /div이므로 뒤에 /calculate를 붙이지 않는다
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        BindButtons();
    }

    private void BindButtons()
    {
        // 버튼마다 자기 연산으로 계산을 부르게 연결한다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        // 두 칸이 모두 정수일 때만 서버에 보낸다. 빈 칸이나 글자는 int.Parse처럼 예외를 내지 않고 안내만 한다
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "숫자 두 개를 입력하세요.";
            return;
        }

        // 응답을 기다리는 동안 버튼을 막아, 여러 번 눌러 응답 순서가 뒤섞이지 않게 한다
        SetButtonsInteractable(false);
        _resultText.text = "계산 중...";

        // 결과를 네트워크로 받아온다
        string result = await GetCalculate(number1, number2, type);

        // 기다리는 동안 오브젝트가 사라졌으면 UI를 건드리지 않는다
        if (this == null)
        {
            return;
        }

        // 받은 결과를 UI에 적용하고 버튼을 다시 연다
        _resultText.text = result;
        SetButtonsInteractable(true);
    }

    private async Awaitable<string> GetCalculate(int number1, int number2, OperationType type)
    {
        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string finalUrl = $"{_baseUrl}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 끝나면 using으로 네이티브 메모리를 돌려준다
        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 요청을 보내고 응답을 비동기로 기다린다
        await request.SendWebRequest();

        // 실패했으면 서버가 보낸 이유(0으로 나누기 등)를 화면과 Console에 남긴다
        if (request.result != UnityWebRequest.Result.Success)
        {
            string reason = ReadErrorReason(request);
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {reason}");
            return $"실패: {reason}";
        }

        // 받은 JSON {"result": 값}에서 값만 꺼낸다
        CalcResponse response = JsonUtility.FromJson<CalcResponse>(request.downloadHandler.text);
        return $"결과: {response.result}";
    }

    private string ReadErrorReason(UnityWebRequest request)
    {
        // 서버에 닿지 못했으면 본문이 없으므로 Unity가 준 오류를 쓴다
        string body = request.downloadHandler?.text;
        if (string.IsNullOrEmpty(body))
        {
            return request.error;
        }

        // 서버가 {"detail": "이유"}로 보냈으면 이유만 꺼내고, 모양이 다르면 본문을 그대로 쓴다
        try
        {
            ErrorResponse error = JsonUtility.FromJson<ErrorResponse>(body);
            return string.IsNullOrEmpty(error.detail) ? body : error.detail;
        }
        catch (System.ArgumentException)
        {
            return body;
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        // 연산 버튼 4개를 한꺼번에 켜고 끈다
        _addButton.interactable = interactable;
        _subButton.interactable = interactable;
        _mulButton.interactable = interactable;
        _divButton.interactable = interactable;
    }

    // 서버가 돌려주는 {"result": 값} 모양을 담는 틀. 나누기는 소수가 오므로 double로 받는다
    [System.Serializable]
    private class CalcResponse
    {
        public double result;
    }

    // 서버가 실패 때 돌려주는 {"detail": "이유"} 모양을 담는 틀
    [System.Serializable]
    private class ErrorResponse
    {
        public string detail;
    }
}
