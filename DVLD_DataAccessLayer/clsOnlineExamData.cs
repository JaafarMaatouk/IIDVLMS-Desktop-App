using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace DVLD_DataAccessLayer
{
    public class clsOnlineExamRecord
    {
        public long ResultID { get; set; }
        public string NationalNo { get; set; }
        public int SignsScore { get; set; }
        public int MechanicsScore { get; set; }
        public int CorrectCount { get; set; }
        public int TotalScore { get; set; }
        public bool Passed { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public bool IsConsumed { get; set; }
        public int? LinkedAppointmentID { get; set; }
        public DateTime? ConsumedAt { get; set; }
    }

    public class clsOnlineExamFetchResult
    {
        public bool IsSuccess { get; set; }
        public clsOnlineExamRecord Record { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class clsOnlineExamUpdateResult
    {
        public bool IsSuccess { get; set; }
        public DateTime? ConsumedAt { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class clsOnlineExamData
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        static clsOnlineExamData()
        {
            // ضمان دعم TLS 1.2 على .NET Framework 4.7.2 للاتصال بـ Supabase
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        private static bool _TryReadConfig(out string url, out string key, out string table, out string error)
        {
            url = (ConfigurationManager.AppSettings["SupabaseUrl"] ?? "").Trim().TrimEnd('/');
            key = (ConfigurationManager.AppSettings["SupabaseKey"] ?? "").Trim();
            table = (ConfigurationManager.AppSettings["SupabaseTable"] ?? "online_exam_results").Trim();

            if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(key))
            {
                error = "إعدادات Supabase غير مكتملة داخل ملف App.config.";
                return false;
            }

            error = "";
            return true;
        }

        private static void _ApplyAuthHeaders(HttpRequestMessage request, string key)
        {
            request.Headers.TryAddWithoutValidation("apikey", key);

            // يدعم مفتاح anon القديم (JWT يبدأ بـ eyJ) ومفتاح Publishable الجديد (sb_publishable_)
            if (key.StartsWith("eyJ", StringComparison.Ordinal))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
            }
        }

        public static async Task<clsOnlineExamFetchResult> GetLatestPendingResultAsync(string nationalNo)
        {
            string trimmedNationalNo = (nationalNo ?? "").Trim();
            if (string.IsNullOrWhiteSpace(trimmedNationalNo))
            {
                return new clsOnlineExamFetchResult
                {
                    IsSuccess = false,
                    ErrorMessage = "الرقم الوطني فارغ."
                };
            }

            if (!_TryReadConfig(out string url, out string key, out string table, out string configError))
            {
                return new clsOnlineExamFetchResult
                {
                    IsSuccess = false,
                    ErrorMessage = configError
                };
            }

            string encodedNationalNo = Uri.EscapeDataString(trimmedNationalNo);
            string endpoint =
                $"{url}/rest/v1/{table}" +
                "?select=id,national_no,signs_score,mechanics_score,correct_count,total_score,passed,submitted_at,is_consumed,linked_appointment_id,consumed_at" +
                $"&national_no=eq.{encodedNationalNo}&is_consumed=eq.false&order=submitted_at.desc,id.desc&limit=1";

            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, endpoint))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    _ApplyAuthHeaders(request, key);

                    using (HttpResponseMessage response = await _httpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                        if (!response.IsSuccessStatusCode)
                        {
                            string snippet = body.Length > 120 ? body.Substring(0, 120) : body;
                            return new clsOnlineExamFetchResult
                            {
                                IsSuccess = false,
                                ErrorMessage = $"HTTP {(int)response.StatusCode}: {snippet}"
                            };
                        }

                        JavaScriptSerializer serializer = new JavaScriptSerializer();
                        List<Dictionary<string, object>> rows =
                            serializer.Deserialize<List<Dictionary<string, object>>>(body);

                        if (rows == null || rows.Count == 0)
                        {
                            return new clsOnlineExamFetchResult
                            {
                                IsSuccess = true,
                                Record = null,
                                ErrorMessage = ""
                            };
                        }

                        return new clsOnlineExamFetchResult
                        {
                            IsSuccess = true,
                            Record = _MapRow(rows[0]),
                            ErrorMessage = ""
                        };
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return new clsOnlineExamFetchResult
                {
                    IsSuccess = false,
                    ErrorMessage = "انتهت مهلة الاتصال بـ Supabase. تحقّق من الإنترنت أو أطفئ الـ VPN."
                };
            }
            catch (HttpRequestException ex)
            {
                return new clsOnlineExamFetchResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"تعذّر الاتصال بـ Supabase ({ex.Message}). تحقّق من الإنترنت أو أطفئ الـ VPN."
                };
            }
            catch (Exception ex)
            {
                return new clsOnlineExamFetchResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        public static async Task<clsOnlineExamUpdateResult> MarkResultAsConsumedAsync(long resultId, int appointmentId)
        {
            if (resultId <= 0 || appointmentId <= 0)
            {
                return new clsOnlineExamUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = "معرّف النتيجة أو رقم الموعد غير صالح."
                };
            }

            if (!_TryReadConfig(out string url, out string key, out string table, out string configError))
            {
                return new clsOnlineExamUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = configError
                };
            }

            DateTimeOffset nowUtc = DateTimeOffset.UtcNow;
            string endpoint = $"{url}/rest/v1/{table}?id=eq.{resultId}&is_consumed=eq.false";

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "is_consumed", true },
                { "linked_appointment_id", appointmentId },
                { "consumed_at", nowUtc.ToString("o", CultureInfo.InvariantCulture) }
            };
            string jsonBody = serializer.Serialize(payload);

            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint))
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    request.Headers.TryAddWithoutValidation("Prefer", "return=representation");
                    _ApplyAuthHeaders(request, key);
                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    using (HttpResponseMessage response = await _httpClient.SendAsync(request).ConfigureAwait(false))
                    {
                        string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                        if (!response.IsSuccessStatusCode)
                        {
                            string snippet = body.Length > 120 ? body.Substring(0, 120) : body;
                            return new clsOnlineExamUpdateResult
                            {
                                IsSuccess = false,
                                ErrorMessage = $"HTTP {(int)response.StatusCode}: {snippet}"
                            };
                        }

                        List<Dictionary<string, object>> updatedRows =
                            serializer.Deserialize<List<Dictionary<string, object>>>(body);

                        if (updatedRows == null || updatedRows.Count == 0)
                        {
                            return new clsOnlineExamUpdateResult
                            {
                                IsSuccess = false,
                                ErrorMessage = "لم يتم تحديث النتيجة (قد تكون استُهلكت مسبقاً)."
                            };
                        }

                        return new clsOnlineExamUpdateResult
                        {
                            IsSuccess = true,
                            ConsumedAt = nowUtc.LocalDateTime,
                            ErrorMessage = ""
                        };
                    }
                }
            }
            catch (TaskCanceledException)
            {
                return new clsOnlineExamUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = "انتهت مهلة تحديث النتيجة في Supabase. تحقّق من الإنترنت أو أطفئ الـ VPN."
                };
            }
            catch (HttpRequestException ex)
            {
                return new clsOnlineExamUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"تعذّر تحديث النتيجة في Supabase ({ex.Message})."
                };
            }
            catch (Exception ex)
            {
                return new clsOnlineExamUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        private static clsOnlineExamRecord _MapRow(Dictionary<string, object> row)
        {
            return new clsOnlineExamRecord
            {
                ResultID = _GetLong(row, "id"),
                NationalNo = _GetString(row, "national_no"),
                SignsScore = _GetInt(row, "signs_score"),
                MechanicsScore = _GetInt(row, "mechanics_score"),
                CorrectCount = _GetInt(row, "correct_count"),
                TotalScore = _GetInt(row, "total_score"),
                Passed = _GetBool(row, "passed"),
                SubmittedAt = _GetDateTime(row, "submitted_at"),
                IsConsumed = _GetBool(row, "is_consumed"),
                LinkedAppointmentID = _GetNullableInt(row, "linked_appointment_id"),
                ConsumedAt = _GetDateTime(row, "consumed_at")
            };
        }

        private static string _GetString(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
                return val.ToString();
            return "";
        }

        private static int _GetInt(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
                return Convert.ToInt32(val, CultureInfo.InvariantCulture);
            return 0;
        }

        private static int? _GetNullableInt(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
                return Convert.ToInt32(val, CultureInfo.InvariantCulture);
            return null;
        }

        private static long _GetLong(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
                return Convert.ToInt64(val, CultureInfo.InvariantCulture);
            return 0;
        }

        private static bool _GetBool(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
                return Convert.ToBoolean(val, CultureInfo.InvariantCulture);
            return false;
        }

        private static DateTime? _GetDateTime(Dictionary<string, object> row, string key)
        {
            object val;
            if (row.TryGetValue(key, out val) && val != null)
            {
                DateTimeOffset dto;
                if (DateTimeOffset.TryParse(
                    val.ToString(),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out dto))
                {
                    return dto.LocalDateTime;
                }
            }
            return null;
        }
    }
}