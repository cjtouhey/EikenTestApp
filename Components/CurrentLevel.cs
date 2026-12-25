
public class CurrentLevel
{
    public int CurrentStudyType {get; set;}
    public int CurrentLevelIndex { get; set; }

    public void Reset()
    {
        CurrentLevelIndex = 0; // 0 Eiken 5 - 7 Eiken 1st 
        CurrentStudyType = 0; // 0 Eiken,  1 Vocab,  2 Grammar 
    }
}