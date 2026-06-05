namespace ThemisAppeal.Domain.Enums
{
    public enum UserRole
    {
        Admin = 0,
        Judge = 1,
        Secretary = 2
    }

    public enum CaseStatus
    {
        New,
        Registered, // Додали
        Hearing,    // Додали
        Appeal,     // Додали
        Closed,
        Archived
    }

    public enum CaseType
    {
        Criminal, // Кримінальне
        Civil,    // Цивільне
        Administrative // Адміністративне
    }

    public enum ParticipantRole
    {
        Plaintiff,   // Позивач
        Defendant,   // Відповідач
        Witness,     // Свідок
        Lawyer,      // Адвокат
        Prosecutor   // Прокурор
    }
}