using DalFacade.DalApi;
using Tools;

namespace Dal;

internal sealed class DalList : IDal
{
    private DalList() { }
    private static readonly DalList instance = new DalList();
    public static DalList Instance { get { return instance; } }
    public IStudent Student => new DalStudent();
    public IQuestion Question => new DalQuestion();
    public ITest Test => new DalTest();
    public IAnswer Answer => new DalAnswer();
    public IStudentQuestion StudentQuestion => new DalStudentQuestion();
}