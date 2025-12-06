using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARSM.Datacon;
using JARSM.Interface;
using JARSM.Model;

namespace JARSM.Repository
{
    public class RepairRepository : IRepairRepository
    {
        public bool AddRecord(RepairRecord r)
        {
            string query = @"INSERT INTO repair_records 
                (customer_name, vehicle_type, issues, repair_schedule, address, payment_method, total_amount, mechanic)
                VALUES (@name, @vehicle, @issues, @schedule, @address, @payment, @amount, @mechanic)";

            using (var conn = DataCon.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.AddWithValue("@name", r.CustomerName);
                cmd.Parameters.AddWithValue("@vehicle", r.VehicleType);
                cmd.Parameters.AddWithValue("@issues", r.Issues);
                cmd.Parameters.AddWithValue("@schedule", r.RepairSchedule);
                cmd.Parameters.AddWithValue("@address", r.Address);
                cmd.Parameters.AddWithValue("@payment", r.PaymentMethod);
                cmd.Parameters.AddWithValue("@amount", r.TotalAmount);
                cmd.Parameters.AddWithValue("@mechanic", r.Mechanic);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateRecord(RepairRecord r)
        {
            string query = @"UPDATE repair_records SET
                customer_name=@name,
                vehicle_type=@vehicle,
                issues=@issues,
                repair_schedule=@schedule,
                address=@address,
                payment_method=@payment,
                total_amount=@amount,
                mechanic=@mechanic
                WHERE id=@id";

            using (var conn = DataCon.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.AddWithValue("@name", r.CustomerName);
                cmd.Parameters.AddWithValue("@vehicle", r.VehicleType);
                cmd.Parameters.AddWithValue("@issues", r.Issues);
                cmd.Parameters.AddWithValue("@schedule", r.RepairSchedule);
                cmd.Parameters.AddWithValue("@address", r.Address);
                cmd.Parameters.AddWithValue("@payment", r.PaymentMethod);
                cmd.Parameters.AddWithValue("@amount", r.TotalAmount);
                cmd.Parameters.AddWithValue("@mechanic", r.Mechanic);
                cmd.Parameters.AddWithValue("@id", r.Id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteRecord(int id)
        {
            string query = "DELETE FROM repair_records WHERE id=@id";

            using (var conn = DataCon.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<RepairRecord> GetAll()
        {
            var list = new List<RepairRecord>();
            string query = "SELECT * FROM repair_records";

            using (var conn = DataCon.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();

                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        list.Add(Map(rd));
                }
            }

            return list;
        }

        public List<RepairRecord> Search(string keyword)
        {
            var list = new List<RepairRecord>();
            string query = @"SELECT * FROM repair_records 
                             WHERE customer_name LIKE @key
                             OR vehicle_type LIKE @key
                             OR address LIKE @key
                             OR mechanic LIKE @key";

            using (var conn = DataCon.GetConnection())
            using (var cmd = new MySqlCommand(query, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        list.Add(Map(rd));
                }
            }

            return list;
        }

        private RepairRecord Map(MySqlDataReader r)
        {
            return new RepairRecord
            {
                Id = r.GetInt32("id"),
                CustomerName = r.GetString("customer_name"),
                VehicleType = r.GetString("vehicle_type"),
                Issues = r.GetString("issues"),
                RepairSchedule = r.GetDateTime("repair_schedule"),
                Address = r.GetString("address"),
                PaymentMethod = r.GetString("payment_method"),
                TotalAmount = r.GetDecimal("total_amount"),
                Mechanic = r.GetString("mechanic")
            };
        }
    }

}

