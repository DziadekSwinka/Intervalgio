namespace Intervalingo;

public class IntervalAnswer
{
    public string Name;
    public int Semitones;
    public int Level;

    public IntervalAnswer(string name, int semitones, int level)
    {
        Name = name;
        Semitones = semitones;
        Level = level;
    }

    public static List<IntervalAnswer> GetAllIntervals()
    {
        return new List<IntervalAnswer>()
        {
            new IntervalAnswer("Pryma czysta", 0, 1),
            new IntervalAnswer("Sekunda mala", 1, 2),
            new IntervalAnswer("Sekunda wielka", 2, 2),
            new IntervalAnswer("Tercja mala", 3, 1),
            new IntervalAnswer("Tercja wielka", 4, 1),
            new IntervalAnswer("Kwarta czysta", 5, 3),
            new IntervalAnswer("Tryton", 6, 5),
            new IntervalAnswer("Kwinta czysta", 7, 2),
            new IntervalAnswer("Seksta mala", 8, 3),
            new IntervalAnswer("Seksta wielka", 9, 3),
            new IntervalAnswer("Septyma mala", 10, 4),
            new IntervalAnswer("Septyma wielka", 11, 4),
            new IntervalAnswer("Oktawa", 12, 1)
        };
    }
}
