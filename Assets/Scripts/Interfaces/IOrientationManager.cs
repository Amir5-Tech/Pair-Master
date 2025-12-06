using System;
using UnityEngine;

namespace Interfaces
{
    public interface IOrientationManager
    {
        event Action<ScreenOrientation> OnOrientationChanged;
        event Action<bool> OnPortraitModeChanged;

        bool IsPortrait { get; }
        bool IsLandscape { get; }
        ScreenOrientation CurrentOrientation { get; }

        void LockOrientation(ScreenOrientation orientation);
        void UnlockOrientation();
    }
}