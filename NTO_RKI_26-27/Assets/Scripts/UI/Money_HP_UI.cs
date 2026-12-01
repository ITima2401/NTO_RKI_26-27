using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Money_HP_UI : MonoBehaviour
{
    public TMP_Text HP_text;
    public TMP_Text Money_text;
    public Image HP_bar;
    private void OnEnable()
    {
        var bus = GameBootstrap.Instance?.Bus;
        if (bus == null) { Debug.LogError("GameBootstrap = null"); return; }

        bus.Subscribe<HPChangedEvent>(ChangeHP);
        bus.Subscribe<MoneyChangedEvent>(ChengeMoney);

    }
    private void OnDisable()
    {

        var bus = GameBootstrap.Instance?.Bus;
        if (bus == null) return;
        bus.Unsubscribe<HPChangedEvent>(ChangeHP);
        bus.Unsubscribe<MoneyChangedEvent>(ChengeMoney);

    }
    private void ChangeHP(HPChangedEvent hp)
    {
        HP_bar.fillAmount = hp.HP/(float)hp.MaxHP;
        HP_text.text = $"{hp.HP}/{hp.MaxHP}";
    }
    private void ChengeMoney(MoneyChangedEvent money)
    {
        Money_text.text = money.Money.ToString();
    }
}
