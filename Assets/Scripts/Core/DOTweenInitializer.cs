using DG.Tweening;
using UnityEngine;

namespace CardMatch.Core
{
    public class DOTweenInitializer : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            DOTween.Init(
                recycleAllByDefault: true,
                useSafeMode: true,
                logBehaviour: LogBehaviour.ErrorsOnly
            );

            DOTween.defaultAutoPlay = AutoPlay.All;
            DOTween.defaultAutoKill = true; 
            DOTween.defaultRecyclable = true;

        }

    }
}