using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 한 칸에 일차·금액·아이콘·상태 표시를 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _readyBg;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _sparkle;

    public void Render(int day, Currency reward, Sprite coinSprite, bool isDone, bool isReady)
    {
        // 재화 종류의 이름과 금액으로 글자를 채운다.
        string typeName = reward.Type == CurrencyType.Gold ? "골드" : "젬";
        _dayText.text = $"{day}일차\n+{reward.ToFormattedString()} {typeName}";
        _amountText.text = reward.ToFormattedString();
        _coinImage.sprite = coinSprite;

        // 상태에 맞는 자식만 켠다.
        _doneCover.SetActive(isDone);
        _check.SetActive(isDone);
        _readyBg.SetActive(isReady);
        _highlight.SetActive(isReady);
        _sparkle.SetActive(isReady);
    }
}
