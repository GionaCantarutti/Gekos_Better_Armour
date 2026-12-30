using Comfort.Common;
using EFT;
using System;
using UnityEngine;

namespace GekosBetterArmour.Debugging
{
    class DebugTools : MonoBehaviour
    {
        public DebugTools(IntPtr pointer) : base(pointer) { }

        private void Update()
        {
            HideoutGame hideout = Singleton<AbstractGame>.Instantiated ? Singleton<AbstractGame>.Instance.TryCast<HideoutGame>() : null;
            if (hideout == null || hideout.Status != GameStatus.Started || hideout.PlayerOwner == null) return;

            WeaponsEverywhere.Update(hideout.PlayerOwner);
            TestDummy.Update(hideout, this);
        }

        private void OnGUI() => HitDisplay.Draw();
    }
}
