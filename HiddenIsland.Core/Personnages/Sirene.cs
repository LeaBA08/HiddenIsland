namespace HiddenIsland.Core.Personnages;

public class Sirene : Heros
{
    public Sirene(string nom) : base(nom, 100, 22, 10)
    {
        ChanceEsquiver = 25;  // La sirène a une chance d'esquiver les attaques de 25%.
    }
}