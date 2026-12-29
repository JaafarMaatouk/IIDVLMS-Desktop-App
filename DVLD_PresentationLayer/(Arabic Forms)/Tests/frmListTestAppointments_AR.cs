using DVLD_BussnessLayer;
using DVLD_PresentationLayer.Applications.Local_Driving_License;
using DVLD_PresentationLayer.Properties;
using DVLD_PresentationLayer.Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer._Arabic_Forms_.Tests
{
    public partial class frmListTestAppointments_AR : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;

        private clsOnlineExamResult _pendingOnlineExam = null;
        private bool _isOnlineExamBusy = false;

        public frmListTestAppointments_AR(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {

                case clsTestType.enTestType.VisionTest:
                    {
                        lblTitle.Text = "مواعيد اختبار الرؤية والسلامة البدنية";
                        pbTestTypeImage.Image = Resources.Vision_512;
                        break;
                    }

                case clsTestType.enTestType.WrittenTest:
                    {
                        lblTitle.Text = "مواعيد اختبار الكتابة";
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        lblTitle.Text = "مواعيد اختبار القيادة";
                        pbTestTypeImage.Image = Resources.driving_test_512;
                        break;
                    }
            }
        }

        private void _RefreshAppointmentsGrid()
        {
            ctrlDrivingLicenseApplicationInfo_AR1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _TestType);

            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecordsCount.Text = dgvLicenseTestAppointments.Rows.Count.ToString();

            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {
                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 150;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 200;

                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 150;

                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 100;
            }
        }

        private void _SetOnlineExamLabel(string text, Color color)
        {
            if (this.IsDisposed || lblOnlineExamResult.IsDisposed)
                return;

            lblOnlineExamResult.ForeColor = color;
            lblOnlineExamResult.Text = text;
        }

        private bool _IsOnlineExamVisible()
        {
            return (_TestType == clsTestType.enTestType.WrittenTest);
        }

        private async Task _LoadOnlineExamResultAsync()
        {
            if (!_IsOnlineExamVisible() || _isOnlineExamBusy)
                return;

            _isOnlineExamBusy = true;
            _pendingOnlineExam = null;
            btnRefreshOnlineExam.Enabled = false;
            _SetOnlineExamLabel("نتيجة الاختبار النظري الإلكتروني: جاري التحقق من Supabase...", Color.DimGray);

            try
            {
                clsLocalDrivingLicenseApplication localApp =
                    clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);

                if (localApp == null)
                {
                    _SetOnlineExamLabel("الاختبار الإلكتروني: تعذّر العثور على طلب الرخصة المحلي.", Color.Firebrick);
                    return;
                }

                clsPerson person = clsPerson.Find(localApp.ApplicantPersonID);
                if (person == null || string.IsNullOrWhiteSpace(person.NationalNo))
                {
                    _SetOnlineExamLabel("الاختبار الإلكتروني: الرقم الوطني لمقدّم الطلب غير متوفر.", Color.Firebrick);
                    return;
                }

                clsOnlineExamFetchResponse response =
                    await clsOnlineExamResult.GetLatestPendingByNationalNoAsync(person.NationalNo);

                if (this.IsDisposed || !this.IsHandleCreated)
                    return;

                if (!response.IsSuccess)
                {
                    _SetOnlineExamLabel($"خطأ في جلب النتيجة الإلكترونية: {response.ErrorMessage}", Color.DarkOrange);
                    return;
                }

                if (response.Result == null)
                {
                    _SetOnlineExamLabel(
                        $"الاختبار الإلكتروني ({person.NationalNo}): لا توجد نتيجة معلّقة (غير مستهلكة).",
                        Color.DimGray);
                    return;
                }

                _pendingOnlineExam = response.Result;

                string statusText = _pendingOnlineExam.Passed ? "ناجح" : "راسب";
                string dateText = _pendingOnlineExam.SubmittedAt.HasValue
                    ? _pendingOnlineExam.SubmittedAt.Value.ToString("yyyy-MM-dd HH:mm")
                    : "-";

                string summary =
                    $"النتيجة الإلكترونية [{statusText}] — المجموع: {_pendingOnlineExam.TotalScore}/100  " +
                    $"(الإشارات: {_pendingOnlineExam.SignsScore}/50، الميكانيك: {_pendingOnlineExam.MechanicsScore}/50)\r\n" +
                    $"الرقم الوطني: {_pendingOnlineExam.NationalNo}  |  تاريخ التقديم: {dateText}  |  الحالة: بانتظار الاعتماد";

                _SetOnlineExamLabel(summary, _pendingOnlineExam.Passed ? Color.DarkGreen : Color.Firebrick);
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed && this.IsHandleCreated)
                    _SetOnlineExamLabel($"خطأ في جلب النتيجة الإلكترونية: {ex.Message}", Color.Firebrick);
            }
            finally
            {
                _isOnlineExamBusy = false;
                if (!this.IsDisposed && !btnRefreshOnlineExam.IsDisposed)
                    btnRefreshOnlineExam.Enabled = true;
            }
        }
        private async void frmListTestAppointments_AR_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            _RefreshAppointmentsGrid();

            bool showOnlineExam = _IsOnlineExamVisible();
            lblOnlineExamResult.Visible = showOnlineExam;
            btnRefreshOnlineExam.Visible = showOnlineExam;

            if (showOnlineExam)
            {
                await _LoadOnlineExamResultAsync();
            }
            else
            {
                _pendingOnlineExam = null;
            }
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(_LocalDrivingLicenseApplicationID);


            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestType))
            {
                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            //---
            clsTest LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(_TestType);

            if (LastTest == null)
            {
                frmScheduleTest_AR frm1 = new frmScheduleTest_AR(_LocalDrivingLicenseApplicationID, _TestType);
                frm1.ShowDialog();
                _RefreshAppointmentsGrid();
                return;
            }

            //if person already passed the test s/he cannot retak it.
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest_AR frm2 = new frmScheduleTest_AR
                (LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestType);
            frm2.ShowDialog();
            _RefreshAppointmentsGrid();
            //---

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLicenseTestAppointments.CurrentRow == null)
                return;
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;


            frmScheduleTest_AR frm = new frmScheduleTest_AR(_LocalDrivingLicenseApplicationID, _TestType, TestAppointmentID);
            frm.ShowDialog();
            _RefreshAppointmentsGrid();

        }

        private async void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (dgvLicenseTestAppointments.CurrentRow == null)
                return;

            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;

            clsTestAppointment appointmentBefore = clsTestAppointment.Find(TestAppointmentID);
            bool wasLocked = (appointmentBefore != null && appointmentBefore.IsLocked);
            clsOnlineExamResult resultToConsume = _pendingOnlineExam;

            frmTakeTest_AR frm = new frmTakeTest_AR(TestAppointmentID, _TestType);
            frm.ShowDialog();

            _RefreshAppointmentsGrid();

            if (!_IsOnlineExamVisible() || wasLocked || resultToConsume == null || resultToConsume.IsConsumed)
                return;

            clsTestAppointment appointmentAfter = clsTestAppointment.Find(TestAppointmentID);
            if (appointmentAfter == null || !appointmentAfter.IsLocked)
                return;

            _isOnlineExamBusy = true;
            btnRefreshOnlineExam.Enabled = false;
            _SetOnlineExamLabel("جاري ربط النتيجة الإلكترونية بالموعد في Supabase...", Color.DimGray);

            try
            {
                clsOnlineExamActionResult updateResult =
                    await resultToConsume.MarkAsConsumedAsync(TestAppointmentID);

                if (this.IsDisposed || !this.IsHandleCreated)
                    return;

                if (updateResult.IsSuccess)
                {
                    _pendingOnlineExam = null;
                    _SetOnlineExamLabel(
                        $"تم ربط النتيجة الإلكترونية بالموعد رقم #{TestAppointmentID} واعتمادها كمستهلكة.",
                        Color.DarkGreen);
                }
                else
                {
                    _SetOnlineExamLabel(
                        $"تم الحفظ محلياً، لكن تعذّر التحديث في Supabase: {updateResult.ErrorMessage}",
                        Color.DarkOrange);

                    MessageBox.Show(
                        $"تم حفظ نتيجة الاختبار في SQL Server بنجاح، لكن تعذّر وسم النتيجة الإلكترونية كمستهلكة في Supabase:\n{updateResult.ErrorMessage}",
                        "تحذير مزامنة Supabase",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    _SetOnlineExamLabel($"تم الحفظ محلياً، خطأ Supabase: {ex.Message}", Color.Firebrick);
                }
            }
            finally
            {
                _isOnlineExamBusy = false;
                if (!this.IsDisposed && !btnRefreshOnlineExam.IsDisposed)
                    btnRefreshOnlineExam.Enabled = true;
            }
        }
        private async void btnRefreshOnlineExam_Click(object sender, EventArgs e)
        {
            await _LoadOnlineExamResultAsync();

        }
    }
}
