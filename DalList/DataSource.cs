using DalFacade.DO;
using DO;

namespace Dal;

internal static class DataSource
{

    //אחסון הנתונים
    internal static List<Test?> Tests { get; set; } = [];

    internal static List<Question?> Questions { get; set; } = [];

    internal static List<Answer?> Answers { get; set; } = [];

    internal static List<Student?> Students { get; set; } = [];

    internal static List<StudentQuestion?> StudentQuestions { get; set; } = [];

    //מחלקה סטטית לניהול מזהים אוטומטיים
    internal static class Config
    {

        internal const int s_startTestId = 1000;
        private static int s_nextTestId = s_startTestId;
        internal static int NextTestId { get => s_nextTestId++; }


        internal const int s_startQuestionId = 1;
        private static int s_nextQuestionId = s_startQuestionId;
        internal static int NextQuestionId { get => s_nextQuestionId++; }


        internal const int s_startStudentQuestionId = 1;
        private static int s_nextStudentQuestionId = s_startStudentQuestionId;
        internal static int NextStudentQuestionId { get => s_nextStudentQuestionId++; }
    }
}
