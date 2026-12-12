namespace HiddenIsland.Core.Objets;

public class ObjetConsommable : Objet, IUtilisable
{
    public string Effet { get; set; }

    public ObjetConsommable(string nom, string description, string effet)
        : base(nom, description, true)
    {
        Effet = effet;
    }

    public void Utiliser()
    {
        Console.WriteLine($"{Nom} a été utilisé : {Effet}");
    }
}