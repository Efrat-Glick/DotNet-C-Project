namespace DO;

//  יוצרת חריגה כאשר אובייקט לא קיים בבסיס הנתונים
[Serializable]
public class DalDoesNotExistException : Exception
{
    //  יוצרת חריגה כאשר אובייקט כבר קיים בבסיס הנתונים
    public DalDoesNotExistException(string message) : base(message) { }
}


[Serializable]
public class DalAlreadyExistsException : Exception
{
    //  יוצרת חריגה כאשר אובייקט כבר קיים בבסיס הנתונים
    public DalAlreadyExistsException(string message) : base(message) { }
}