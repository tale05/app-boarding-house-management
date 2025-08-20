using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppRoomManagement
{
    public partial class frmCustomerManagement : Form
    {
        private CustomerManagementBLL cmbll;
        private ContextMenuStrip contextMenu;
        private byte[] img1 = null, img2 = null;

        public frmCustomerManagement()
        {
            InitializeComponent();
            cmbll = new CustomerManagementBLL();

            LoadDataGridView();
            LoadProvinces();
        }

        public void LoadDataGridView()
        {
            tblCustomer.DataSource = null;
            List<clsCustomerCustom1> lst = new List<clsCustomerCustom1>();
            lst = cmbll.GetListCustomer();
            tblCustomer.DataSource = lst;

            tblCustomer.Columns["id"].HeaderText = "ID";
            tblCustomer.Columns["fullname"].HeaderText = "Tên khách hàng";
            tblCustomer.Columns["sdt"].HeaderText = "SĐT";
            tblCustomer.Columns["dateofbirth"].HeaderText = "Ngày sinh";
            tblCustomer.Columns["addressfull"].HeaderText = "Địa chỉ";
            tblCustomer.Columns["created"].HeaderText = "Ngày tạo";
            tblCustomer.Columns["updated"].HeaderText = "Ngày đổi";

            tblCustomer.Columns["id"].Width = 80;
            tblCustomer.Columns["sdt"].Width = 120;
            tblCustomer.Columns["created"].Width = 120;
            tblCustomer.Columns["updated"].Width = 120;
            tblCustomer.Columns["dateofbirth"].Width = 100;

            tblCustomer.Columns["firstname"].Visible = false;
            tblCustomer.Columns["lastname"].Visible = false;
            tblCustomer.Columns["identify"].Visible = false;
            tblCustomer.Columns["address"].Visible = false;
            tblCustomer.Columns["ward"].Visible = false;
            tblCustomer.Columns["district"].Visible = false;
            tblCustomer.Columns["city"].Visible = false;
        }

        public void LoadProvinces()
        {
            cboProvinces.Items.Clear();
            List<string> lst = new List<string>();
            lst = cmbll.GetListProvinces();
            cboProvinces.DataSource = lst;
        }

        public void LoadDistricts(string provinces)
        {
            List<string> lst = new List<string>();
            int idProvinces = cmbll.GetIdProvinces(provinces);
            lst = cmbll.GetListDistricts(idProvinces);

            cboDistricts.DataSource = null;
            cboDistricts.Items.Clear();
            cboDistricts.DataSource = lst;
        }

        public void LoadWards(string district)
        {
            List<string> lst = new List<string>();
            int idDistricts = cmbll.GetIdDistrict(district);
            lst = cmbll.GetListWard(idDistricts);

            cboWards.DataSource = null;
            cboWards.Items.Clear();
            cboWards.DataSource = lst;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            frmMain frm = new frmMain();
            frm.Show();
            this.Close();
        }

        private void cboProvinces_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDistricts(cboProvinces.Text.Trim());
        }

        private void cboDistricts_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadWards(cboDistricts.Text.Trim());
        }

        private void tblCustomer_Click(object sender, EventArgs e)
        {
            if (tblCustomer.CurrentRow != null)
            {
                lblId.Text = tblCustomer.CurrentRow.Cells["id"].Value?.ToString().Trim();
                txtFirstName.Text = tblCustomer.CurrentRow.Cells["firstname"].Value?.ToString().Trim();
                txtLastName.Text = tblCustomer.CurrentRow.Cells["lastname"].Value?.ToString().Trim();
                txtIdentify.Text = tblCustomer.CurrentRow.Cells["identify"].Value?.ToString().Trim();
                txtPhone.Text = tblCustomer.CurrentRow.Cells["sdt"].Value?.ToString().Trim();
                dateOfBirth.Text = tblCustomer.CurrentRow.Cells["dateofbirth"].Value?.ToString().Trim();
                txtAddress.Text = tblCustomer.CurrentRow.Cells["address"].Value?.ToString().Trim();

                string city = tblCustomer.CurrentRow.Cells["city"].Value?.ToString().Trim();
                string district = tblCustomer.CurrentRow.Cells["district"].Value?.ToString().Trim();
                string ward = tblCustomer.CurrentRow.Cells["ward"].Value?.ToString().Trim();

                cboProvinces.Text = city;
                LoadDistricts(city);

                cboDistricts.Text = district;
                LoadWards(district);

                cboWards.Text = ward;

                clsImageIdentityCustomer clsImageIdentityCustomer = cmbll.GetImageCustomer(lblId.Text.Trim());

                if (clsImageIdentityCustomer?.img1 != null && clsImageIdentityCustomer.img1.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(clsImageIdentityCustomer.img1))
                    {
                        pic1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pic1.Image = null;
                }

                if (clsImageIdentityCustomer?.img2 != null && clsImageIdentityCustomer.img2.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(clsImageIdentityCustomer.img2))
                    {
                        pic2.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pic2.Image = null;
                }

                img1 = clsImageIdentityCustomer.img1;
                img2 = clsImageIdentityCustomer.img2;
            }
        }

        public void Reset()
        {
            lblId.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtIdentify.Text = string.Empty;
            txtPhone.Text = string.Empty;
            dateOfBirth.Value = DateTime.Now;
            txtAddress.Text = string.Empty;

            cboProvinces.SelectedIndex = 0;
            cboDistricts.DataSource = null;
            cboDistricts.Items.Clear();
            LoadDistricts(cboProvinces.Text);
            cboWards.DataSource = null;
            cboWards.Items.Clear();
            LoadWards(cboDistricts.Text);

            img1 = null;
            img2 = null;

            pic1.Image = null;
            pic2.Image = null;

            LoadDataGridView();
        }

        private void pic1_Click(object sender, EventArgs e)
        {
            if (pic1.Image == null)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pic1.Image = Image.FromFile(openFileDialog.FileName);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pic1.Image.Save(ms, pic1.Image.RawFormat);
                        img1 = ms.ToArray();
                    }
                }
            }
            else
            {
                pic1.Image = null;
                img1 = null;
            }
        }

        private void pic2_Click(object sender, EventArgs e)
        {
            if (pic2.Image == null)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pic2.Image = Image.FromFile(openFileDialog.FileName);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pic2.Image.Save(ms, pic2.Image.RawFormat);
                        img2 = ms.ToArray();
                    }
                }
            }
            else
            {
                pic2.Image = null;
                img2 = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string newIdCustomer = cmbll.CreateNewIdCustomer();
            bool rs = cmbll.InsertCustomer(newIdCustomer, txtFirstName.Text, txtLastName.Text, txtIdentify.Text, txtPhone.Text,
                dateOfBirth.Value, txtAddress.Text, cboWards.Text, cboDistricts.Text, cboProvinces.Text, img1, img2);

            if (rs)
            {
                MessageBox.Show("Đã thêm mới thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Reset();
            }
            else
                MessageBox.Show("Thêm thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lblId.Text == string.Empty)
            {
                MessageBox.Show("Bạn chưa chọn khách hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool rs = cmbll.DeleteCustomer(lblId.Text.Trim());
                    if (rs)
                    {
                        MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Reset();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lblId.Text == string.Empty)
            {
                MessageBox.Show("Bạn chưa chọn khách hàng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var result = MessageBox.Show("Bạn có chắc chắn muốn sửa khách hàng này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool rs = cmbll.UpdateCustomer(lblId.Text, txtFirstName.Text, txtLastName.Text, txtIdentify.Text, txtPhone.Text,
                dateOfBirth.Value, txtAddress.Text, cboWards.Text, cboDistricts.Text, cboProvinces.Text, img1, img2);

                    if (rs)
                    {
                        MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Reset();
                    }
                    else
                    {
                        MessageBox.Show("Sửa thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtIdentify_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            if (txtIdentify.Text.Length >= 12)
            {
                e.Handled = true;
            }
        }


        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }
            if (txtPhone.Text.Length >= 10)
            {
                e.Handled = true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
