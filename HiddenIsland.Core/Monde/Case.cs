//"public" class est important pour que la classe soit visible dans .Web aussi
using HiddenIsland.Core.Personnages;
using HiddenIsland.Core.Objets;

namespace HiddenIsland.Core.Monde;
public class Case {
    
    public TypeCase Terrain {get; private set;}

    public Monstre? Monstre {get; private set;}

    public bool ContientMonstre => Monstre != null;

    public Objet? Objet { get; private set; }

    public bool ContientObjet => Objet != null;
    public Case(TypeCase terrain)
    {
        Terrain = terrain;
    }

    public bool EstFranchissable()
    {
        return Terrain == TypeCase.Herbe;
    }

    public void MettreUnMonstre(Monstre monstre)
    {
        Monstre = monstre;
    }

    public void EnleverMonstre()
    {
        Monstre = null;
    }
    public void MettreUnObjet(Objet objet)
    {
    Objet = objet;
    }

    public void EnleverObjet()
    {
        Objet = null;
    }
}