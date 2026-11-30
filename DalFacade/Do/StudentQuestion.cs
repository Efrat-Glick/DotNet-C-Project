namespace DO;


public record StudentQuestion(
    int Id,
    int StudentId,
    int TestId,
    int QuestionId,
    int SelectedAnswerId //מזהה התשובה שנבחר ע"י התלמיד
)
{
    public StudentQuestion() : this(0, 0, 0, 0, 0) { }
}