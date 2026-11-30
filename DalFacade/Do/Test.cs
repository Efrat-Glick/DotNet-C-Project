using Do;


public record Test(
    int Id,
    Subject Subject,
    DateTime Date,
    //מספר השאלות בבחינה
    int QuestionsCount
)
{
    public Test() : this(0, default, DateTime.Now, 0) { }
}
