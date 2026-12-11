using System;

// 출석 칸 하나의 보상 기획 값. 서버 테이블에서 읽어 만들고 코드에서는 읽기만 한다.
public class AttendanceReward
{
    public CurrencyType CurrencyType { get; }
    public double Amount { get; }

    public AttendanceReward(CurrencyType currencyType, double amount)
    {
        // 재화 종류와 금액을 보관한다. 검증은 재화로 바꿀 때 한다
        CurrencyType = currencyType;
        Amount = amount;
    }

    public Currency ToCurrency()
    {
        // 보상 금액은 0보다 커야 한다
        if (!(Amount > 0))
        {
            throw new ArgumentOutOfRangeException("amount", Amount, "출석 보상 금액은 0보다 커야 합니다.");
        }

        // 기획 값의 종류와 금액으로 재화를 만든다
        return new Currency(CurrencyType, Amount);
    }
}
