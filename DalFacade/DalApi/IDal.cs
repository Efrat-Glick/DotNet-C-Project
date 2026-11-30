namespace DalFacade.DalApi;


public interface IDal
{

    //  יצירת מופע לאובייקטים השונים 

    //  כל מופע מחזיר את הממשק המתאים לאובייקט

    IStudent Student { get; }
    ITest Test { get; }
    IQuestion Question { get; }
    IAnswer Answer { get; }
    IStudentQuestion StudentQuestion { get; }
}