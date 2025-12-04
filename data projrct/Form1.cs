using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace data_projrct
{
    public partial class form1 : Form
    {

        private List<Word> wordsList = new List<Word>();





        public form1()
        {
            InitializeComponent();
            dgvword.AutoGenerateColumns = false;

        }

        private void btnaddword_Click(object sender, EventArgs e)
        {

            DataGridViewEvents.AddDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);

        }

        private void form1_Load(object sender, EventArgs e)
        {
            dgvword.AutoGenerateColumns = false;
            dgvword.CellValueChanged += dgvword_CellValueChanged;
            dgvword.CurrentCellDirtyStateChanged += dgvword_CurrentCellDirtyStateChanged;

        }

        private void btndeleteword_Click(object sender, EventArgs e)
        {



            DataGridViewEvents.DeleteDataGridView(wordsList, dgvword);

        }




        private void dgvword_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewEvents.CellClickDataGridView(wordsList, txtwordadd, txtdefinition, dgvword, e);
        }

        private void btneditword_Click(object sender, EventArgs e)
        {

            DataGridViewEvents.EditDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);
        }

        private void btnsearchword_Click(object sender, EventArgs e)
        {

            DataGridViewEvents.SearchDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);


        }

        private void dgvword_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvword.IsCurrentCellDirty)
                dgvword.EndEdit();
        }

        private void dgvword_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // الحصول على الكلمة
            string wordText = dgvword.Rows[e.RowIndex].Cells["colword"].Value.ToString();

            // ===== Favorite Column =====
            if (dgvword.Columns[e.ColumnIndex].Name == "colfavorite")
            {
                bool isFav = (bool)dgvword.Rows[e.RowIndex].Cells["colfavorite"].Value;

                if (isFav)
                {
                    if (!listBoxFavorites.Items.Contains(wordText))
                        listBoxFavorites.Items.Add(wordText);
                }
                else
                {
                    listBoxFavorites.Items.Remove(wordText);
                }
            }

            // ===== Review Column =====
            if (dgvword.Columns[e.ColumnIndex].Name == "colreview")
            {
                bool isReview = (bool)dgvword.Rows[e.RowIndex].Cells["colreview"].Value;

                if (isReview)
                {
                    if (!listBoxReviewQueue.Items.Contains(wordText))
                        listBoxReviewQueue.Items.Add(wordText);
                }
                else
                {
                    listBoxReviewQueue.Items.Remove(wordText);
                }
            }
        }
    }
}