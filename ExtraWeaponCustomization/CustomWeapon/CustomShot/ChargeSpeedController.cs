using EWC.CustomWeapon.Properties.Effects;
using EWC.CustomWeapon.Structs;
using System;
using System.Collections.Generic;

namespace EWC.CustomWeapon.CustomShot
{
    public sealed class ChargeSpeedController
    {
        private Dictionary<ChargeSpeedMod, float>? _mods;
        private Dictionary<ChargeSpeedMod, float> Mods => _mods ??= new (3);

        public float Value => _stackMod.Value;
        private bool _active = false;
        public bool Active
        {
            get => _active;
            set
            {
                if (_active == value) return;

                _active = value;
                Update();
            }
        }
        public void SetActive(bool value) => Active = value;

        private bool _isDirty;
        private float _lastValue;
        private readonly StackMod _stackMod;
        private readonly Action<float, float> _onUpdate;

        public ChargeSpeedController(Action<float, float> onUpdate)
        {
            _stackMod = new(1f, 0.0001f);
            _mods = null;
            _onUpdate = onUpdate;
            _isDirty = false;
            _lastValue = 1f;
        }

        public void Reset()
        {
            _stackMod.Reset(1f, 0f);
            _mods = null;
            _lastValue = 1f;
            _isDirty = false;
        }

        public void ClearMod(ChargeSpeedMod chargeSpeedMod)
        {
            if (!Mods.Remove(chargeSpeedMod)) return;

            _isDirty = true;
            Update();
        }

        public void SetMod(ChargeSpeedMod chargeSpeedMod, float newMod)
        {
            if (Mods.TryGetValue(chargeSpeedMod, out float oldMod) && oldMod == newMod) return;

            Mods[chargeSpeedMod] = newMod;
            _isDirty = true;
            Update();
        }

        private void Update()
        {
            if (Active && _isDirty)
            {
                _stackMod.Reset(1f, 0f);
                foreach (var (chargeSpeedMod, mod) in Mods)
                    _stackMod.AddMod(mod, chargeSpeedMod.StackLayer);
                _isDirty = false;

                if (_lastValue == Value) return;

                _onUpdate(Value, _lastValue);
                _lastValue = Value;
            }
        }
    }
}
