namespace HiddenIsland.Core.Objets;

public class ObjetPermanent : Objet
{
    public int BonusAttaque { get; }
    public int BonusDefense { get; }

    public ObjetPermanent(string nom, string description, int bonusAttaque = 0, int bonusDefense = 0)
        : base(nom, description)
    {
        BonusAttaque = bonusAttaque;
        BonusDefense = bonusDefense;
    }
}