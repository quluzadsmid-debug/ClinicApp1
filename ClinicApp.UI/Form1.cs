using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repo = new DoctorRepository();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            cmbSpecialty.DataSource = null;
            cmbSpecialty.DisplayMember = "Name";
            cmbSpecialty.ValueMember = "SpecialtyId";
            cmbSpecialty.DataSource = _repo.GetSpecialties();
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = _repo.GetAll();

            if (dgvDoctors.Columns["SpecialtyId"] != null)
                dgvDoctors.Columns["SpecialtyId"].Visible = false;
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtFee.Clear();
            txtExperience.Clear();
            txtFullName.Focus();
        }

        private bool ValidateInputs(out decimal fee, out int experience)
        {
            fee = 0;
            experience = 0;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtFee.Text) ||
                string.IsNullOrWhiteSpace(txtExperience.Text))
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtFee.Text, out fee))
            {
                MessageBox.Show("Qonorar düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtExperience.Text, out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə 0 və ya müsbət tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbSpecialty.SelectedValue == null)
            {
                MessageBox.Show("Zəhmət olmasa ixtisas seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int experience))
                return;

            try
            {
                var doctor = new Doctor
                {
                    FullName = txtFullName.Text.Trim(),
                    Fee = fee,
                    Experience = experience,
                    SpecialtyId = (int)cmbSpecialty.SelectedValue
                };

                _repo.Add(doctor);
                MessageBox.Show("Həkim uğurla əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int experience))
                return;

            try
            {
                int selectedId = Convert.ToInt32(dgvDoctors.CurrentRow.Cells["DoctorId"].Value);
                var doctor = new Doctor
                {
                    DoctorId = selectedId,
                    FullName = txtFullName.Text.Trim(),
                    Fee = fee,
                    Experience = experience
                };

                _repo.Update(doctor);
                MessageBox.Show("Həkim məlumatları uğurla yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null)
            {
                MessageBox.Show("Silmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(dgvDoctors.CurrentRow.Cells["DoctorId"].Value);
            string doctorName = dgvDoctors.CurrentRow.Cells["FullName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"'{doctorName}' adlı həkimi silmək istədiyinizə əminsiniz?",
                "Silmə təsdiqi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(selectedId);
                    MessageBox.Show("Həkim uğurla silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadDoctors();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDoctors.CurrentRow == null) return;

            txtFullName.Text = dgvDoctors.CurrentRow.Cells["FullName"].Value?.ToString();
            txtFee.Text = dgvDoctors.CurrentRow.Cells["Fee"].Value?.ToString();
            txtExperience.Text = dgvDoctors.CurrentRow.Cells["Experience"].Value?.ToString();

            if (dgvDoctors.CurrentRow.Cells["SpecialtyId"].Value != null)
                cmbSpecialty.SelectedValue = Convert.ToInt32(dgvDoctors.CurrentRow.Cells["SpecialtyId"].Value);
        }
    }
}