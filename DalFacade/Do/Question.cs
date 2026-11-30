using Do;

namespace DalFacade.DO;

public record Question(
    int Id,
    Subject Subject,
    string Content,
    int CorrectAnswerId
)
{
    public Question() : this(0, default, string.Empty, 0) { }
}