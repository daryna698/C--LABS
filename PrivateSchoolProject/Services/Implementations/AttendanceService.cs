using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public AttendanceService(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public IEnumerable<Attendance> GetAllRecords()
        {
            return _attendanceRepository.GetAll();
        }

        public void MarkAttendance(Attendance attendance)
        {
            _attendanceRepository.Add(attendance);
        }

        public void UpdateAttendance(Attendance attendance)
        {
            _attendanceRepository.Update(attendance);
        }

        public void RemoveAttendance(int id)
        {
            _attendanceRepository.Delete(id);
        }
    }
}