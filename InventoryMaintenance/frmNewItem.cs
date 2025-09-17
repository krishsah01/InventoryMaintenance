using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        public frmNewItem()
        {
            InitializeComponent();
        }

        // TODO: Declare a variable that declares a new InvItem object and set it to null.
        // Hint: Make it public so frmInvMaint can access the item after this form closes.
        public InvItem invItem = null;

        // Krish Sah
        // Displays the form as a dialog window and returns the InvItem created by the user (or null if canceled).
        public InvItem GetNewItem()
        {
            var result = this.ShowDialog();
            return result == DialogResult.OK ? invItem : null;
        }


        // Krish Sah
        // Saves a valid InvItem constructed from user input, sets DialogResult to OK, and closes the form.
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                // Create a new InvItem object using the values from the text boxes.
                invItem = new InvItem
                {
                    ItemNo = Convert.ToInt32(txtItemNo.Text.Trim()),
                    Description = txtDescription.Text.Trim(),
                    Price = Convert.ToDecimal(txtPrice.Text.Trim())
                };

                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }

        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
