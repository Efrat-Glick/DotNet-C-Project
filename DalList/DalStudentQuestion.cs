using DalFacade.DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;
//מימוש ממשק IStudentQuestion עבור ניהול אובייקטי StudentQuestion
internal class DalStudentQuestion : IStudentQuestion
{
    //  יצירת אובייקט StudentQuestion חדש
    public int Create(StudentQuestion item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting Create StudentQuestion");

        if (DataSource.StudentQuestions.Any(sq => sq.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"StudentQuestion with ID {item.Id} already exists");

        DataSource.StudentQuestions.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Create StudentQuestion with ID: {item.Id}");
        return item.Id;
    }
    //  קריאה של אובייקט StudentQuestion לפי מזהה
    public StudentQuestion? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read StudentQuestion for ID: {id}");

        StudentQuestion? studentQuestion = DataSource.StudentQuestions.FirstOrDefault(sq => sq.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read StudentQuestion for ID: {id}");
        return studentQuestion;
    }
    //  קריאה של אובייקט StudentQuestion לפי תנאי מסנן
    public StudentQuestion? Read(Func<StudentQuestion, bool> filter)
    {
        return DataSource.StudentQuestions.FirstOrDefault(filter);
    }
    //  קריאה של כל האובייקטים מסוג StudentQuestion, עם אפשרות לסנן
    public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll StudentQuestions");

        List<StudentQuestion?> studentQuestions = filter == null
                ? DataSource.StudentQuestions.Select(item => item).ToList()
                : DataSource.StudentQuestions.Where(filter).ToList();

        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll StudentQuestions");
        return studentQuestions;
    }
    //  עדכון אובייקט StudentQuestion קיים
    public void Update(StudentQuestion item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update StudentQuestion with ID: {item.Id}");

        var existing = Read(item.Id);
        if (existing == null) throw new DO.DalDoesNotExistException($"StudentQuestion with ID {item.Id} does not exist");
        DataSource.StudentQuestions.Remove(existing);
        DataSource.StudentQuestions.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update StudentQuestion with ID: {item.Id}");
    }
    //  מחיקה של אובייקט StudentQuestion לפי מזהה
    public void Delete(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Delete StudentQuestion with ID: {id}");

        var existing = Read(id);
        if (existing == null) throw new DO.DalDoesNotExistException($"StudentQuestion with ID {id} does not exist");
        DataSource.StudentQuestions.Remove(existing);

        LogManager.WriteToLog(projectName, funcName, $"Finished Delete StudentQuestion with ID: {id}");
    }
}