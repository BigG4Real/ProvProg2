public class MartinMonster : DatingMonster
{
    public MartinMonster()
    {
        Chicks.Add(this);
        Name = "Martin";
        RizzAmount = 2;
    }

    public void BlenderSlop(DatingMonster monster) //Signatur move
    {
        Console.WriteLine($"'Hej! Jag heter Martin, jag gillar Blender!' - {Name}");
        Rizz(monster, RizzAmount );
    }

    public override string DisplayDatingProfile()
    {
        string isThereAAbout = About;
        if(isThereAAbout == null) isThereAAbout = "No player note";
        return $"Han heter Martin och gillar Blender\nName: {Name}\nRizz amount: {RizzAmount}\nHIDDEN ABILITY: Blender Slop\nPlayer Note: {isThereAAbout}";
    }
}