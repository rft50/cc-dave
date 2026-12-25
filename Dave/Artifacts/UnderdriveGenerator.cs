namespace Dave.Artifacts;

// Underdrive Generator: +1 Energy, every other turn, gain 1 underdrive

[ArtifactMeta(pools = new[] { ArtifactPool.Boss }, unremovable = true)]
public class UnderdriveGenerator : Artifact
{
    public int count;
    
    public override void OnReceiveArtifact(State state) => ++state.ship.baseEnergy;

    public override void OnRemoveArtifact(State state) => --state.ship.baseEnergy;

    public override int? GetDisplayNumber(State s) => count;

    public override List<Tooltip> GetExtraTooltips() =>
        StatusMeta.GetTooltips(ModEntry.Instance.KokoroApi.V2.DriveStatus.Underdrive, 1);

    public override void OnTurnStart(State state, Combat combat)
    {
        count++;
        if (count < 2)
            return;
        count -= 2;
        
        combat.QueueImmediate(new AStatus
        {
            status = ModEntry.Instance.KokoroApi.V2.DriveStatus.Underdrive,
            statusAmount = 1,
            targetPlayer = true
        });
    }
}