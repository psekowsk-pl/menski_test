using FlaxEngine;

namespace Game;

public class QuestionData
{
    public required int Id { get; set; }
    public required string Question { get; set; }
    public required QuestionType QuestionType { get; set; }
    public Answers[] Answers { get; set; }
    public int[] CorrectAnswerId { get; set; }
    public Actor[] CorrectObject { get; set; }
    public bool DisableVideo { get; set; }
}

public class Answers
{
    public required int Id { set; get; }
    public required string Answer { get; set; }
}