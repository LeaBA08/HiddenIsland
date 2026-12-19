using HiddenIsland.Core.Personnages;

namespace HiddenIsland.Core.Objets;

public interface IUtilisable
{
    string Utiliser(Personnage cible);
}