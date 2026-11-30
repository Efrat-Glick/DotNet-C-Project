using DalFacade.DalApi;
using DalFacade.DO;
using Do;
using DO;


namespace DalTest;

public static class Initialization
{
    private static IDal? s_dal;
    private static void createStudents()
    {
        // זה מאפשר זיהוי וחיפוש של תלמידים גם דרך הדוא"ל שלהם

        // סטודנט ראשון - ראובן
        Student s1 = new Student(111111111, "Reuven", 5, 6, "reuven@example.com");

        // סטודנט שני - שמעון
        Student s2 = new Student(222222222, "Shimon", 7, 8, "shimon@example.com");

        // הוספת הסטודנטים לבסיס הנתונים
        s_dal!.Student.Create(s1);
        s_dal!.Student.Create(s2);
    }
    private static void createTests()
    {
        Test t1 = new Test(0, Subject.Math, DateTime.Now, 10);
        s_dal!.Test.Create(t1);
    }
    private static void createQuestions()
    {
        Question q1 = new Question(0, Subject.Math, "What is 10 + 10?", 7);
        s_dal!.Question.Create(q1);
    }
    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;
        createStudents();
        createTests();
        createQuestions();
    }
}