using DentaLuxApp.Helpers;
using DentaLuxApp.Services;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;
using System.Windows;

namespace DentaLuxApp.Views
{
    public partial class MedicalCardWindow : Window
    {
        private readonly DentalDbService _db;
        private readonly AuditService _audit;
        private readonly CryptoHelper _crypto;
        private int _currentUserId;
        private int _cardId;

        public class DiagnosisViewModel
        {
            public string ToothNumber { get; set; } = "";
            public string DiagnosisText { get; set; } = "";
            public DateTime DiagnosedAt { get; set; }
        }

        public class PlanItemViewModel
        {
            public string ServiceName { get; set; } = "";
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal => Quantity * UnitPrice;
        }

        public ObservableCollection<DiagnosisViewModel> Diagnoses { get; set; } = new();
        public ObservableCollection<PlanItemViewModel> PlanItems { get; set; } = new();

        public MedicalCardWindow(DentalDbService db, AuditService audit, CryptoHelper crypto,
                                 int userId, int cardId)
        {
            InitializeComponent();
            _db = db; _audit = audit; _crypto = crypto;
            _currentUserId = userId; _cardId = cardId;
            DataContext = this;
            LoadData();
        }

        private void LoadData()
        {
            // Запись в журнал аудита
            _audit.LogView(_currentUserId, _cardId);

            using var conn = _db.CreateConnection();
            conn.Open();

            // Загрузка данных пациента
            using var cmdPat = new SqliteCommand(
                "SELECT fio FROM Patient WHERE patient_id IN (SELECT patient_id FROM MedicalCard WHERE card_id = @id)",
                (SqliteConnection)conn); // Исправлено приведение типа
            cmdPat.Parameters.AddWithValue("@id", _cardId);

            TxtPatientFio.Text = cmdPat.ExecuteScalar()?.ToString() ?? "Не найден";

            // Загрузка диагнозов с расшифровкой
            Diagnoses.Clear();
            using var cmdDiag = new SqliteCommand(
                "SELECT encrypted_diagnosis, diagnosis_key, tooth_number, diagnosed_at FROM Diagnosis WHERE card_id = @id",
                (SqliteConnection)conn); // Исправлено приведение типа
            cmdDiag.Parameters.AddWithValue("@id", _cardId);
            using var reader = cmdDiag.ExecuteReader();
            while (reader.Read())
            {
                byte[] enc = (byte[])reader["encrypted_diagnosis"];
                byte[] key = (byte[])reader["diagnosis_key"];
                string text = _crypto.Decrypt(enc);
                Diagnoses.Add(new DiagnosisViewModel
                {
                    ToothNumber = reader.GetString(2),
                    DiagnosisText = text,
                    DiagnosedAt = reader.GetDateTime(3)
                });
            }
            DgDiagnoses.ItemsSource = Diagnoses;

            // Загрузка плана лечения
            PlanItems.Clear();
            using var cmdPlan = new SqliteCommand(
                @"SELECT s.name, pi.quantity, pi.unit_price 
                  FROM PlanItem pi JOIN Service s ON pi.service_id = s.service_id 
                  WHERE pi.plan_id IN (SELECT plan_id FROM TreatmentPlan WHERE card_id = @id)",
                (SqliteConnection)conn); // Исправлено приведение типа
            cmdPlan.Parameters.AddWithValue("@id", _cardId);
            using var readerP = cmdPlan.ExecuteReader();
            while (readerP.Read())
            {
                PlanItems.Add(new PlanItemViewModel
                {
                    ServiceName = readerP.GetString(0),
                    Quantity = readerP.GetInt32(1),
                    UnitPrice = readerP.GetDecimal(2)
                });
            }
            DgPlanItems.ItemsSource = PlanItems;
        }
    }
}