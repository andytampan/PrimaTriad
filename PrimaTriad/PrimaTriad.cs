using Quintessential;

namespace PrimaTriad;

internal class PrimaTriad : QuintessentialMod, IDataMod {
    public static PrimaTriad Instance { get; }
    public override string ModId => "primatriad";

    public override void Load() { }

    public override void LoadContent() {

        Glyph.AddGlyph();
        
    }
    public override void LoadCompatContent() { }
    public override void FinaliseContent() { }

    public override void PostLoad() { }
	public override void Unload() { }
}
