namespace DalFacade.DalApi;
//  ממשק גנרי שמגדיר פעולות CRUD עבור אובייקטים מסוג T
public interface ICrud<T>
{

    //  יצירת אובייקט חדש
    int Create(T item);
    //  קריאה של אובייקט לפי מזהה
    T? Read(int id);
    //  קריאה של אובייקט לפי תנאי מסנן
    T? Read(Func<T, bool> filter);
    //  קריאה של כל האובייקטים, עם אפשרות לסנן
    List<T?> ReadAll(Func<T, bool>? filter = null);
    //  עדכון אובייקט קיים
    void Update(T item);
    //  מחיקה של אובייקט לפי מזהה
    void Delete(int id);
}