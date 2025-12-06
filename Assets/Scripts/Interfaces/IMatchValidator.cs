using System;
using Cysharp.Threading.Tasks;

namespace CardMatch.Interfaces
{
    public interface IMatchValidator
    {
        event Action<bool> OnMatchValidated;

        UniTask<bool> ProcessCardSelection(ICardController card);
    }
}