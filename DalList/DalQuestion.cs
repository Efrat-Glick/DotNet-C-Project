using DalFacade.DalApi;
using DalFacade.DO;
using System.Reflection;
using Tools;

namespace Dal;
//  מימוש ממשק IQuestion עבור ניהול אובייקטי Question
internal class DalQuestion : IQuestion
{
    //  יצירת אובייקט Question חדש
    public int Create(Question item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting Create Question");

        if (DataSource.Questions.Any(q => q.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"Question with ID {item.Id} already exists");

        DataSource.Questions.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Create Question with ID: {item.Id}");
        return item.Id;
    }
    //  קריאה של אובייקט Question לפי תנאי מסנן
    public Question? Read(Func<Question, bool> filter)
    {
        return DataSource.Questions.FirstOrDefault(filter);
    }
    //  קריאה של כל האובייקטים מסוג Question, עם אפשרות לסנן
    public Question? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read Question for ID: {id}");

        Question? question = DataSource.Questions.FirstOrDefault(q => q.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read Question for ID: {id}");
        return question;
    }
    //  קריאה של כל האובייקטים מסוג Question, עם אפשרות לסנן
    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll Questions");

        List<Question?> questions = filter == null
                ? DataSource.Questions.Select(item => item).ToList()
                : DataSource.Questions.Where(filter).ToList();

        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll Questions");
        return questions;
    }
    //  עדכון אובייקט Question קיים
    public void Update(Question item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update Question with ID: {item.Id}");

        var existing = Read(item.Id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Question with ID {item.Id} does not exist");
        DataSource.Questions.Remove(existing);
        DataSource.Questions.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update Question with ID: {item.Id}");
    }
    //  מחיקה של אובייקט Question לפי מזהה
    public void Delete(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Delete Question with ID: {id}");

        var existing = Read(id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Question with ID {id} does not exist");
        DataSource.Questions.Remove(existing);

        LogManager.WriteToLog(projectName, funcName, $"Finished Delete Question with ID: {id}");
    }
}