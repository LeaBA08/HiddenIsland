namespace HiddenIsland.Core.Personnages;

public class Fee : Heros
{
    public Fee(string nom) : base(nom, 100, 20, 10)
    {
    }

    public override void Soigner(int points)
    {  
        if (points <= 0)
        {
            return;  // Si le nombre de points à soigner est négatif ou nul, on ne fait rien.
        }

        base.Soigner(points + 10);  // La fée soigne 10 points de vie supplémentaires par rapport à la valeur de base.
    }
}