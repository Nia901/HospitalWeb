using Data_Hospital.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Manager.Core.Interfaces
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllDoctorsAsync(string? search=null,string?specialty=null,string? sortOrder=null);
        Task<Doctor?> GetDoctorDetailsAsync(int id);
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task AddDoctorAsync(Doctor doctor);
        Task UpdateDoctorAsync(Doctor doctor);
        Task DeleteDoctorAsync(int id);

        Task<Doctor?> GetDoctorByUserIdAsync(Guid userId);
    }
}
