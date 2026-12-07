using EWC.CustomWeapon.Enums;
using EWC.CustomWeapon.Properties.Effects.TriggerModifier;

namespace EWC.CustomWeapon.Properties.Effects
{
    public class ChargeSpeedMod :
        TriggerModTimed
    {
        protected override OwnerType RequiredOwnerType => OwnerType.Local;

        protected override void OnUpdate(float mod) => CWC.ChargeSpeedController!.SetMod(this, mod);
        protected override void OnDisable() => CWC.ChargeSpeedController!.ClearMod(this);
    }
}
