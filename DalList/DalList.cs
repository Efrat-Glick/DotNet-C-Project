using DalFacade.DalApi;

namespace Dal;

//נקודת כניסה ל DAL
internal sealed class DalList : IDal
{

    //בנאי פרטי כדי למנוע יצירת מופעים נוספים
    private DalList() { }
    //מופע יחיד של DalList
    private static readonly DalList instance = new DalList();
    //קבלת מופע DalList יחיד
    public static DalList Instance { get { return instance; } }
    //מימוש הממשק IDal
    public IStudent Student => new DalStudent();
    public ITest Test => new DalTest();
    public IQuestion Question => new DalQuestion();
    public IAnswer Answer => new DalAnswer();
    public IStudentQuestion StudentQuestion => new DalStudentQuestion();
}