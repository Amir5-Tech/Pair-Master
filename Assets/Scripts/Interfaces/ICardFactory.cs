using CardMatch.Models;
using UnityEngine;

namespace CardMatch.Interfaces
{
    public interface ICardFactory
    {
        ICardController Create(Card model, Transform parent);
    }
}