public class AuraFarmerMonster : DatingMonster
{
    public AuraFarmerMonster()
    {
        Chicks.Add(this);
        Name = "Aura Farmer Monster";
        RizzAmount = 67;
    }

    public void AuraFarm(DatingMonster monster) //Signatur move
    {
        Console.WriteLine($"'It's called aura, bruh' - {Name}");
        Rizz(monster, RizzAmount * 67);
    }

    public override string DisplayDatingProfile()
    {
        string isThereAAbout = About;
        if(isThereAAbout == null) isThereAAbout = "No player note";
        return $"He is THE aura farmer. He uses aura to presuade you ;)\nName: {Name}\nRizz amount: {RizzAmount}\nHIDDEN ABILITY: Aura Farm\nPlayer Note: {isThereAAbout}";
    }
}