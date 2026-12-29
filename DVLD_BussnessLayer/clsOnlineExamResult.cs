using DVLD_DataAccessLayer;
using System;
using System.Threading.Tasks;

namespace DVLD_BussnessLayer
{
    public class clsOnlineExamFetchResponse
    {
        public bool IsSuccess { get; set; }
        public clsOnlineExamResult Result { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class clsOnlineExamActionResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class clsOnlineExamResult
    {
        public long ResultID { get; private set; }
        public string NationalNo { get; private set; }
        public int SignsScore { get; private set; }
        public int MechanicsScore { get; private set; }
        public int CorrectCount { get; private set; }
        public int TotalScore { get; private set; }
        public bool Passed { get; private set; }
        public DateTime? SubmittedAt { get; private set; }
        public bool IsConsumed { get; private set; }
        public int? LinkedAppointmentID { get; private set; }
        public DateTime? ConsumedAt { get; private set; }

        private clsOnlineExamResult(clsOnlineExamRecord record)
        {
            ResultID = record.ResultID;
            NationalNo = record.NationalNo;
            SignsScore = record.SignsScore;
            MechanicsScore = record.MechanicsScore;
            CorrectCount = record.CorrectCount;
            TotalScore = record.TotalScore;
            Passed = record.Passed;
            SubmittedAt = record.SubmittedAt;
            IsConsumed = record.IsConsumed;
            LinkedAppointmentID = record.LinkedAppointmentID;
            ConsumedAt = record.ConsumedAt;
        }

        public static async Task<clsOnlineExamFetchResponse> GetLatestPendingByNationalNoAsync(string nationalNo)
        {
            clsOnlineExamFetchResult fetch =
                await clsOnlineExamData.GetLatestPendingResultAsync(nationalNo).ConfigureAwait(false);

            if (!fetch.IsSuccess)
            {
                return new clsOnlineExamFetchResponse
                {
                    IsSuccess = false,
                    Result = null,
                    ErrorMessage = fetch.ErrorMessage
                };
            }

            return new clsOnlineExamFetchResponse
            {
                IsSuccess = true,
                Result = fetch.Record == null ? null : new clsOnlineExamResult(fetch.Record),
                ErrorMessage = ""
            };
        }

        public async Task<clsOnlineExamActionResult> MarkAsConsumedAsync(int testAppointmentId)
        {
            if (IsConsumed)
            {
                return new clsOnlineExamActionResult
                {
                    IsSuccess = false,
                    ErrorMessage = "النتيجة مستهلكة مسبقاً."
                };
            }

            clsOnlineExamUpdateResult update =
                await clsOnlineExamData.MarkResultAsConsumedAsync(ResultID, testAppointmentId).ConfigureAwait(false);

            if (update.IsSuccess)
            {
                IsConsumed = true;
                LinkedAppointmentID = testAppointmentId;
                ConsumedAt = update.ConsumedAt;
            }

            return new clsOnlineExamActionResult
            {
                IsSuccess = update.IsSuccess,
                ErrorMessage = update.ErrorMessage
            };
        }
    }
}