namespace DragonVu.Enums
{
    [Flags]
    public enum QuizType
    {
        Quick = 1,   // كويز سريع
        Exam = 2 ,   // محاكاة امتحان
        both = Quick | Exam 
    }

}
