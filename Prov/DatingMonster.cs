public abstract class DatingMonster
{
    private int _rizzNeeded; //Rizz needed to fall in love <3
    private int _rizzGotten;

    protected string About;
    protected string Name;
    protected int RizzAmount;
    protected virtual void Rizz(DatingMonster monster, int amount) //Gives a monster the opretinity to rizz
    {
        monster.AddRizz(amount);
    }
    protected void ChangeAbout(string toValue)
    {
        About = toValue; 
    }
    protected void ChangeRizzNeeded(int toValue)
    {
        _rizzNeeded = toValue;
    }

    public static List<DatingMonster> Chicks = new List<DatingMonster>(); //All monsters
    public virtual string DisplayDatingProfile()
    {
        return null;
    }
    public void AddRizz(int value)
    {
        _rizzGotten += value;
    }

    
}