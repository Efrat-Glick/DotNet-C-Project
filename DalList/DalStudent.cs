using DalFacade.DalApi;
using DalFacade.DO;
using DO;
using Tools;
using System.Reflection;

namespace Dal;

internal class DalStudent : IStudent
{
    public int Create(Student item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting Create Student");

        if (DataSource.Students.Any(s => s.Id == item.Id))
            throw new DO.DalAlreadyExistsException($"Student with ID {item.Id} already exists");

        DataSource.Students.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Create Student with ID: {item.Id}");
        return item.Id;
    }

    public Student? Read(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Read Student for ID: {id}");

        Student? student = DataSource.Students.FirstOrDefault(s => s.Id == id);

        LogManager.WriteToLog(projectName, funcName, $"Finished Read Student for ID: {id}");
        return student;
    }
    public Student? Read(Func<Student, bool> filter)
    {
        return DataSource.Students.FirstOrDefault(filter);
    }
    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, "Starting ReadAll Students");

        List<Student?> students = filter == null
                ? DataSource.Students.Select(item => item).ToList()
                : DataSource.Students.Where(filter).ToList();

        LogManager.WriteToLog(projectName, funcName, "Finished ReadAll Students");
        return students;
    }
    public void Update(Student item)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Update Student with ID: {item.Id}");

        var existing = Read(item.Id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Student with ID {item.Id} does not exist");
        DataSource.Students.Remove(existing);
        DataSource.Students.Add(item);

        LogManager.WriteToLog(projectName, funcName, $"Finished Update Student with ID: {item.Id}");
    }
    public void Delete(int id)
    {
        string projectName = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string funcName = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteToLog(projectName, funcName, $"Starting Delete Student with ID: {id}");

        var existing = Read(id);
        if (existing == null) throw new DO.DalDoesNotExistException($"Student with ID {id} does not exist");
        DataSource.Students.Remove(existing);

        LogManager.WriteToLog(projectName, funcName, $"Finished Delete Student with ID: {id}");
    }
}