namespace Dave.Cards;

// 2-cost, both parties get 2 Underdrive, exhaust
// A: both get 3
// B: you only get 1
[CardMeta(rarity = Rarity.uncommon, upgradesTo = new[] { Upgrade.A, Upgrade.B })]
public class LowballCard : Card
{
    public override List<CardAction> GetActions(State s, Combat c)
    {
        var outgoing = upgrade switch
        {
            Upgrade.A => 3,
            _ => 2
        };

        var incoming = upgrade switch
        {
            Upgrade.A => 3,
            Upgrade.B => 1,
            _ => 2
        };

        return new List<CardAction>
        {
            new AStatus { status = ModEntry.Instance.KokoroApi.V2.DriveStatus.Underdrive, statusAmount = outgoing, targetPlayer = false },
            new AStatus { status = ModEntry.Instance.KokoroApi.V2.DriveStatus.Underdrive, statusAmount = incoming, targetPlayer = true }
        };
    }

    public override CardData GetData(State state) => new()
    {
        cost = 2,
        exhaust = true
    };
}