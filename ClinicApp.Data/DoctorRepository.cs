using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connStr = @"Server=.\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;";

        public List<Doctor> GetAll()
        {
            var list = new List<Doctor>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name AS SpecialtyName
                               FROM Doctors d
                               INNER JOIN Specialties s ON d.SpecialtyId = s.SpecialtyId
                               ORDER BY d.DoctorId";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Doctor
                            {
                                DoctorId = Convert.ToInt32(r["DoctorId"]),
                                FullName = r["FullName"].ToString(),
                                Fee = Convert.ToDecimal(r["Fee"]),
                                Experience = Convert.ToInt32(r["Experience"]),
                                SpecialtyId = Convert.ToInt32(r["SpecialtyId"]),
                                SpecialtyName = r["SpecialtyName"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Add(Doctor p)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = @"INSERT INTO Doctors (FullName, Fee, Experience, SpecialtyId)
                               VALUES (@fullName, @fee, @experience, @specialtyId)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@fullName", p.FullName);
                    cmd.Parameters.AddWithValue("@fee", p.Fee);
                    cmd.Parameters.AddWithValue("@experience", p.Experience);
                    cmd.Parameters.AddWithValue("@specialtyId", p.SpecialtyId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Doctor p)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = @"UPDATE Doctors
                               SET FullName = @fullName, Fee = @fee, Experience = @experience
                               WHERE DoctorId = @doctorId";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorId", p.DoctorId);
                    cmd.Parameters.AddWithValue("@fullName", p.FullName);
                    cmd.Parameters.AddWithValue("@fee", p.Fee);
                    cmd.Parameters.AddWithValue("@experience", p.Experience);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = "DELETE FROM Doctors WHERE DoctorId = @doctorId";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorId", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Specialty> GetSpecialties()
        {
            var list = new List<Specialty>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                string sql = "SELECT SpecialtyId, Name FROM Specialties ORDER BY Name";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Specialty
                            {
                                SpecialtyId = Convert.ToInt32(r["SpecialtyId"]),
                                Name = r["Name"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}