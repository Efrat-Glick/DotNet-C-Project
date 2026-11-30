using DalFacade.DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;
//מימוש ממשק IAnswer עבור ניהול אובייקטי Answer
internal class DalAnswer : IAnswer
{
    //  יצירת אובייקט Answer חדש
    public int Create(Answer item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting Create Answer");

        if (DataSource.Answers.Any(a => a.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"Answer with ID {item.Id} already exists");

        DataSource.Answers.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Create Answer with ID: {item.Id}");
        return item.Id;
    }

    //  קריאה של אובייקט Answer לפי מזהה
    public Answer? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read Answer for ID: {id}");

        Answer? answer = DataSource.Answers.FirstOrDefault(a => a.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read Answer for ID: {id}");
        return answer;
    }
    //  קריאה של אובייקט Answer לפי תנאי מסנן
    public Answer? Read(Func<Answer, bool> filter)
    {
        return DataSource.Answers.FirstOrDefault(filter);
    }
    //  קריאה של כל האובייקטים מסוג Answer, עם אפשרות לסנן
    public List<Answer?> ReadAll(Func<Answer, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll Answers");

        List<Answer?> answers = filter == null
              ? DataSource.Answers.Select(item => item).ToList()
        : DataSource.Answers.Where(filter).ToList();
        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll Answers");
        return answers;
    }
    //  עדכון אובייקט Answer קיים
    public void Update(Answer item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update Answer with ID: {item.Id}");

        var existing = Read(item.Id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Answer with ID {item.Id} does not exist"); DataSource.Answers.Remove(existing);
        DataSource.Answers.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update Answer with ID: {item.Id}");
    }
    //  מחיקה של אובייקט Answer לפי מזהה
    public void Delete(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Delete Answer with ID: {id}");

        var existing = Read(id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Answer with ID {id} does not exist");
        DataSource.Answers.Remove(existing);

        LogManager.WriteToLog(projectName, funcName, $"Finished Delete Answer with ID: {id}");
    }
}