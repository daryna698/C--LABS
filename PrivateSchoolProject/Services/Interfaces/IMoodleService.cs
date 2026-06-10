using System.Collections.Generic;
using PrivateSchoolProject.Models;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IMoodleService
    {
        // Змінили void на string
        string ExportGradesToMoodle(IEnumerable<Grade> grades);
    }
}