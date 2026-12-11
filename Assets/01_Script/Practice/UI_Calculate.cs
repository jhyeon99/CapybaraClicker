using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

// 입력칸의 두 수를 버튼(+, -, *, /)으로 서버의 사칙연산 API에 보내고, 결과를 텍스트로 보여 주는 GUI 계산기
public class UI_Calculate : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private TextMeshProUGUI _resultText;

    // 버튼의 On Click()에서 연산 이름(add, sub, mul, div)을 넘겨 부른다
    public void Calculate(string operation)
    {
        // 두 칸이 모두 정수일 때만 서버에 보낸다
        if (!int.TryParse(_number1Input.text, out int number1) || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "숫자 두 개를 입력하세요.";
            return;
        }

        // 서버에 계산을 요청한다
        StartCoroutine(GetResult(operation, number1, number2));
    }

    private IEnumerator GetResult(string operation, int number1, int number2)
    {
        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/{operation}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 화면과 Console에 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            _resultText.text = $"실패: {request.responseCode}, {request.downloadHandler.text}";
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON에서 결과 값을 꺼내 화면에 보여 준다
        CalcResponse response = JsonUtility.FromJson<CalcResponse>(request.downloadHandler.text);
        _resultText.text = $"결과: {response.result}";
        Debug.Log($"{url} → {request.downloadHandler.text}");
    }

    // 서버가 돌려주는 {"result": 값} 모양을 담는 틀. 나누기는 소수가 오므로 double로 받는다
    [System.Serializable]
    private class CalcResponse
    {
        public double result;
    }
}
