using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IAttendanceService
    {
        IEnumerable<Attendance> GetAllRecords();
        void MarkAttendance(Attendance attendance);
        void UpdateAttendance(Attendance attendance);
        void RemoveAttendance(int id);
    }
}