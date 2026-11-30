using Hospital2;
using Hospital2.UI.CashierDashboard;
using HospitalPRAC.BusinessLogic.Controller;
using HospitalPRAC.Model;
using System.Drawing.Printing;

namespace HospitalPRAC
{
    public partial class Patient_Bill_List_Downpayment : Form
    {
        private readonly BillingController _controller =
            new BillingController();

        private readonly PromissoryController _discharge =
            new PromissoryController();

        private readonly int patientId;
        private BillSummary _bill = new BillSummary();
        private bool openingPayment = false;

        private Font balanceFont = null!;

        // Statement of Account printing
        private List<ReceiptLine> receiptLines =
            new List<ReceiptLine>();

        private int printIndex = 0;

        // Same ReceiptLine architecture as Payment.cs
        private sealed class ReceiptLine
        {
            public string Left = "";
            public string Right = "";
            public bool Bold;
            public bool Center;
            public bool Rule;
            public bool Wrap; // long text that goes to the next line
        }

        // Designer constructor
        public Patient_Bill_List_Downpayment() : this(-1)
        {
        }

        public Patient_Bill_List_Downpayment(int patientId)
        {
            InitializeComponent();

            this.patientId = patientId;

            Load -= Patient_Bill_List_Downpayment_Load;
            Load += Patient_Bill_List_Downpayment_Load;

            btnDownPayment.Click -= btnDownPayment_Click;
            btnDownPayment.Click += btnDownPayment_Click;

            btnPayment.Click -= btnPayment_Click;
            btnPayment.Click -= btnPayment_Click_1;
            btnPayment.Click += btnPayment_Click;

            // Request Bill of Statement button
            btnRequestStatement.Click -= btnRequestStatement_Click;
            btnRequestStatement.Click += btnRequestStatement_Click;

            // Promissory Note button
            btnPromissory.Click -= btnPromissory_Click;
            btnPromissory.Click += btnPromissory_Click;

            dgvBills.CellFormatting -= dgvBills_CellFormatting;
            dgvBills.CellFormatting += dgvBills_CellFormatting;

            SetupGrid();
        }

        // -----------------------------------------
        // 1. FORM LOAD
        // -----------------------------------------
        private void Patient_Bill_List_Downpayment_Load(
            object? sender, EventArgs e)
        {
            ClearAll();

            if (patientId < 0)
            {
                MessageBox.Show(
                    "No patient selected. Please open this from the Cashier Dashboard (View button).",
                    "Billing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                SetPaymentControls(false);
                btnRequestStatement.Enabled = false;
                btnPromissory.Enabled = false;
                return;
            }

            ShowPatient();
            ShowBill();
        }

        private void SetupGrid()
        {
            dgvBills.ReadOnly = true;
            dgvBills.AllowUserToAddRows = false;
            dgvBills.AllowUserToDeleteRows = false;

            dgvBills.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBills.MultiSelect = false;

            dgvBills.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBills.RowHeadersVisible = false;
            dgvBills.BackgroundColor = Color.White;

            balanceFont = new Font(
                dgvBills.Font,
                FontStyle.Bold);
        }

        // -----------------------------------------
        // 2. PATIENT INFORMATION
        // -----------------------------------------
        private void ShowPatient()
        {
            try
            {
                PatientDetails? d =
                    _controller.GetPatientDetails(patientId);

                if (d == null)
                    return;

                lblLastName.Text = d.LastName;
                lblFirstName.Text = d.FirstName;
                lblMI.Text = d.MiddleInitial;
                lblBirthdate.Text = d.Birthdate;
                lblAge.Text = d.Age;
                lblSex.Text = d.Sex;
                lblAddress.Text = d.Address;
                lblContact.Text = d.ContactNo;

                lblAccName.Text = d.AccName;
                lblAccRelationship.Text = d.AccRelationship;
                lblAccContact.Text = d.AccContact;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading patient:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------
        // 3. ADMISSION AND BILL
        // -----------------------------------------
        private void ShowBill()
        {
            try
            {
                _bill = _controller.GetBill(patientId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading admission and bill:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            lblAdmissionId.Text =
                _bill.HasAdmission
                ? _bill.AdmissionId.ToString()
                : "N/A";

            lblAdmissionDate.Text = _bill.AdmissionDate;
            lblDoctor.Text = _bill.Doctor;
            lblAdmissionType.Text = _bill.AdmissionType;
            lblRoomNo.Text = _bill.RoomNo;
            lblBedNo.Text = _bill.BedNo;

            BindBillGrid();
            UpdateTotals();

            if (!string.IsNullOrEmpty(_bill.PaymentsWarning))
            {
                MessageBox.Show(
                    _bill.PaymentsWarning,
                    "Payments",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BindBillGrid()
        {
            dgvBills.DataSource = _bill.Lines;

            dgvBills.Columns[nameof(BillLine.Amount)]
                .DefaultCellStyle.Format = "N2";

            dgvBills.Columns[nameof(BillLine.Amount)]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvBills.Columns[nameof(BillLine.Amount)].FillWeight = 25;
            dgvBills.Columns[nameof(BillLine.Item)].FillWeight = 25;
            dgvBills.Columns[nameof(BillLine.Details)].FillWeight = 50;

            foreach (DataGridViewColumn col in dgvBills.Columns)
            {
                col.SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            dgvBills.ClearSelection();
        }

        private void dgvBills_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvBills.Rows[e.RowIndex].DataBoundItem
                is not BillLine line)
                return;

            if (line.Item == BillingController.TypeDownpayment ||
                line.Item == BillingController.TypePayment)
            {
                e.CellStyle.ForeColor = Color.Green;
            }
            else if (line.Item == BillingController.ItemBalance)
            {
                e.CellStyle.Font = balanceFont;
            }
        }

        private void UpdateTotals()
        {
            lblTotalBill.Text =
                BillingController.Money(_bill.TotalBill);

            lblPreviousPayments.Text =
                BillingController.Money(_bill.Paid);

            lblRemainingBalance.Text =
                BillingController.Money(_bill.Remaining);

            SetPaymentControls(
                _bill.HasAdmission && _bill.Remaining > 0m);

            // Available even when the bill is fully paid.
            btnRequestStatement.Enabled = _bill.HasAdmission;

            // Only when there is still an unpaid balance.
            btnPromissory.Enabled =
                _bill.HasAdmission && _bill.Remaining > 0m;
        }

        private void SetPaymentControls(bool enabled)
        {
            txtAmount.Enabled = enabled;
            btnDownPayment.Enabled = enabled;
            btnPayment.Enabled = enabled;
        }

        // -----------------------------------------
        // 4. DOWNPAYMENT AND PAYMENT
        // -----------------------------------------
        private void btnDownPayment_Click(
            object? sender, EventArgs e)
        {
            SavePayment(BillingController.TypeDownpayment);
        }

        private void btnPayment_Click(
            object? sender, EventArgs e)
        {
            OpenPaymentModule();
        }

        // Old handler, in case it is connected in Designer.
        private void btnPayment_Click_1(
            object? sender, EventArgs e)
        {
            OpenPaymentModule();
        }

        private void OpenPaymentModule()
        {
            if (openingPayment)
                return;

            if (patientId < 0 || !_bill.HasAdmission)
            {
                MessageBox.Show(
                    "This patient has no admission record, so there is no payment due.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            openingPayment = true;

            try
            {
                using (var paymentForm = new Payment(patientId))
                {
                    Hide();
                    paymentForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the Payment form:\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                openingPayment = false;

                Show();
                Activate();

                ShowPatient();
                ShowBill();
            }
        }

        private void SavePayment(string type)
        {
            PaymentCheck check =
                _controller.PreparePayment(patientId, txtAmount.Text);

            if (!check.Success)
            {
                if (check.AlreadyPaid)
                {
                    ShowBill();

                    MessageBox.Show(
                        check.Message,
                        type,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        check.Message,
                        type,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    if (_bill.HasAdmission)
                        txtAmount.Focus();
                }

                return;
            }

            var confirm = MessageBox.Show(
                "Save " + type + " the " +
                BillingController.Money(check.Amount) +
                "?\n\nRemaining balance after: " +
                BillingController.Money(
                    check.Remaining - check.Amount),
                type,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            OperationResult result =
                _controller.SavePayment(
                    check.AdmissionId,
                    type,
                    check.Amount);

            if (!result.Success)
            {
                MessageBox.Show(
                    "Failed to save the " + type + ":\n" +
                    result.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            ShowBill();
            txtAmount.Clear();

            MessageBox.Show(
                result.Message,
                type,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        // -----------------------------------------
        // 5. REQUEST BILL OF STATEMENT
        // -----------------------------------------
        private void btnRequestStatement_Click(
            object? sender, EventArgs e)
        {
            if (patientId < 0)
            {
                MessageBox.Show(
                    "No patient selected.",
                    "Statement of Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Load latest patient and billing information.
            ShowPatient();
            ShowBill();

            if (!_bill.HasAdmission)
            {
                MessageBox.Show(
                    "This patient has no admission record.",
                    "Statement of Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Preview only. No payment is saved.
            PrintReceipt();
        }

        // -----------------------------------------
        // 6. BUILD STATEMENT OF ACCOUNT
        // -----------------------------------------
        private void BuildReceipt()
        {
            receiptLines = new List<ReceiptLine>();

            AddHeader("STATEMENT OF ACCOUNT");
            AddPatientAndAdmission();
            AddBillingDetails();

            // FOOTER
            receiptLines.Add(new ReceiptLine
            {
                Left = "This is a statement of account, not an official receipt.",
                Center = true
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = ""
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = "Prepared by: __________________________"
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = "Cashier / Authorized Personnel"
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = ""
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = "Patient / Representative: __________________________"
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = "Signature"
            });

            receiptLines.Add(new ReceiptLine
            {
                Left = "Thank you!",
                Center = true
            });
        }

        // -----------------------------------------
        // SHARED SECTIONS (Statement and Promissory)
        // -----------------------------------------
        private void AddText(
            string left, string right = "", bool bold = false)
        {
            receiptLines.Add(new ReceiptLine
            {
                Left = left,
                Right = right,
                Bold = bold
            });
        }

        private void AddCenter(string text, bool bold = false)
        {
            receiptLines.Add(new ReceiptLine
            {
                Left = text,
                Bold = bold,
                Center = true
            });
        }

        private void AddParagraph(string text)
        {
            receiptLines.Add(new ReceiptLine
            {
                Left = text,
                Wrap = true
            });
        }

        private void AddRule()
        {
            receiptLines.Add(new ReceiptLine { Rule = true });
        }

        private void AddHeader(string title)
        {
            AddCenter(title, true);

            AddCenter(
                "Printed: " +
                DateTime.Now.ToString("MMM dd, yyyy h:mm tt"));

            AddRule();
        }

        private string GetFullName()
        {
            return (lblFirstName.Text + " " +
                    lblMI.Text + " " +
                    lblLastName.Text)
                .Replace("  ", " ")
                .Trim();
        }

        private void AddPatientAndAdmission()
        {
            // PATIENT INFORMATION
            AddText("PATIENT INFORMATION", "", true);

            AddText("Patient: " + GetFullName());
            AddText("Birthdate: " + lblBirthdate.Text);
            AddText(
                "Age / Sex: " +
                lblAge.Text + " / " + lblSex.Text);
            AddText("Address: " + lblAddress.Text);
            AddText("Contact: " + lblContact.Text);

            if (!string.IsNullOrWhiteSpace(lblAccName.Text))
            {
                AddText("Accompanying Person: " + lblAccName.Text);
                AddText("Relationship: " + lblAccRelationship.Text);
                AddText("Accompanying Contact: " + lblAccContact.Text);
            }

            AddRule();

            // ADMISSION INFORMATION
            AddText("ADMISSION INFORMATION", "", true);

            AddText("Admission ID: " + lblAdmissionId.Text);
            AddText("Admission Date: " + lblAdmissionDate.Text);
            AddText("Admission Type: " + lblAdmissionType.Text);
            AddText("Attending Doctor: " + lblDoctor.Text);
            AddText("Room No.: " + lblRoomNo.Text);
            AddText("Bed No.: " + lblBedNo.Text);

            AddRule();
        }

        private void AddBillingDetails()
        {
            // BILLING DETAILS
            AddText("BILLING DETAILS", "AMOUNT", true);

            // All hospital charges, including previous room charges.
            foreach (BillLine row in _bill.Charges)
            {
                AddText(
                    row.Item + " - " + row.Details,
                    BillingController.Money(row.Amount));
            }

            AddRule();

            AddText(
                "TOTAL BILL",
                BillingController.Money(_bill.TotalBill),
                true);

            // PAYMENT HISTORY
            if (_bill.PaymentLines.Count > 0)
            {
                AddText("PAYMENTS", "", true);

                foreach (BillLine row in _bill.PaymentLines)
                {
                    AddText(
                        row.Item + " - " + row.Details,
                        BillingController.Money(
                            Math.Abs(row.Amount)));
                }
            }

            AddRule();

            AddText(
                "TOTAL PAID",
                BillingController.Money(_bill.Paid),
                true);

            AddText(
                "REMAINING BALANCE",
                BillingController.Money(_bill.Remaining),
                true);

            AddRule();
        }

        // -----------------------------------------
        // 7. PRINT RECEIPT / STATEMENT PREVIEW
        // -----------------------------------------
        private void PrintReceipt()
        {
            BuildReceipt();
            ShowPreview("Statement of Account");
        }

        private void ShowPreview(string documentName)
        {
            using (var doc = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                doc.DocumentName = documentName;

                // Smaller margins so it fits on one page
                doc.DefaultPageSettings.Margins =
                    new Margins(75, 75, 50, 50);

                doc.BeginPrint += Doc_BeginPrint;
                doc.PrintPage += Doc_PrintPage;

                // The print button of the preview will save as PDF.
                foreach (string printer in
                    PrinterSettings.InstalledPrinters)
                {
                    if (printer == "Microsoft Print to PDF")
                        doc.PrinterSettings.PrinterName = printer;
                }

                preview.Document = doc;

                preview.StartPosition =
                    FormStartPosition.CenterScreen;

                preview.WindowState =
                    FormWindowState.Maximized;

                preview.ShowIcon = false;

                preview.KeyPreview = true;

                preview.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Escape)
                        preview.Close();
                };

                preview.ShowDialog(this);

                doc.BeginPrint -= Doc_BeginPrint;
                doc.PrintPage -= Doc_PrintPage;
            }
        }

        // -----------------------------------------
        // 8. BEGIN PRINT
        // -----------------------------------------
        private void Doc_BeginPrint(
            object? sender, PrintEventArgs e)
        {
            printIndex = 0;
        }
        // -----------------------------------------
        // 9. PRINT PAGE
        // -----------------------------------------
        private void Doc_PrintPage(
            object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null)
                return;

            float x = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            const float amountWidth = 140f;

            using (var regular = new Font("Segoe UI", 9f))
            using (var bold = new Font(
                "Segoe UI", 9f, FontStyle.Bold))
            using (var leftFmt = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (var rightFmt = new StringFormat
            {
                Alignment = StringAlignment.Far,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (var centerFmt = new StringFormat
            {
                Alignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                while (printIndex < receiptLines.Count)
                {
                    ReceiptLine line = receiptLines[printIndex];

                    Font selectedFont =
                        line.Bold ? bold : regular;

                    float height =
                        selectedFont.GetHeight(e.Graphics) + 2f;

                    if (line.Wrap)
                    {
                        height = e.Graphics.MeasureString(
                            line.Left,
                            selectedFont,
                            (int)width).Height + 2f;
                    }

                    // Lines need less space than text
                    if (line.Rule)
                        height = 10f;

                    if (y + height > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    if (line.Rule)
                    {
                        e.Graphics.DrawLine(
                            Pens.Black,
                            x,
                            y + height / 2f,
                            x + width,
                            y + height / 2f);
                    }
                    else if (line.Wrap)
                    {
                        e.Graphics.DrawString(
                            line.Left,
                            selectedFont,
                            Brushes.Black,
                            new RectangleF(
                                x, y, width, height));
                    }
                    else if (line.Center)
                    {
                        e.Graphics.DrawString(
                            line.Left,
                            selectedFont,
                            Brushes.Black,
                            new RectangleF(
                                x, y, width, height),
                            centerFmt);
                    }
                    else
                    {
                        float leftWidth =
                            line.Right != ""
                            ? width - amountWidth
                            : width;

                        e.Graphics.DrawString(
                            line.Left,
                            selectedFont,
                            Brushes.Black,
                            new RectangleF(
                                x, y, leftWidth, height),
                            leftFmt);

                        if (line.Right != "")
                        {
                            e.Graphics.DrawString(
                                line.Right,
                                selectedFont,
                                Brushes.Black,
                                new RectangleF(
                                    x + width - amountWidth,
                                    y,
                                    amountWidth,
                                    height),
                                rightFmt);
                        }
                    }

                    y += height;
                    printIndex++;
                }
            }

            e.HasMorePages = false;
        }

        // -----------------------------------------
        // 10. HELPERS
        // -----------------------------------------
        private void ClearAll()
        {
            _bill = new BillSummary();

            lblLastName.Text = "";
            lblFirstName.Text = "";
            lblMI.Text = "";
            lblBirthdate.Text = "";
            lblAge.Text = "";
            lblSex.Text = "";
            lblAddress.Text = "";
            lblContact.Text = "";

            lblRoomNo.Text = "";
            lblBedNo.Text = "";

            lblAccName.Text = "";
            lblAccRelationship.Text = "";
            lblAccContact.Text = "";

            lblAdmissionId.Text = "";
            lblAdmissionDate.Text = "";
            lblDoctor.Text = "";
            lblAdmissionType.Text = "";

            lblTotalBill.Text =
                BillingController.Money(0m);

            lblPreviousPayments.Text =
                BillingController.Money(0m);

            lblRemainingBalance.Text =
                BillingController.Money(0m);

            txtAmount.Clear();

            btnRequestStatement.Enabled = false;
            btnPromissory.Enabled = false;
        }

        // -----------------------------------------
        // 11. PROMISSORY NOTE AND DISCHARGE
        // -----------------------------------------
        private void btnPromissory_Click(
            object? sender, EventArgs e)
        {
            if (patientId < 0)
                return;

            // Load latest patient and billing information.
            ShowPatient();
            ShowBill();

            if (!_bill.HasAdmission || _bill.Remaining <= 0m)
            {
                MessageBox.Show(
                    "This patient has no unpaid balance.",
                    "Promissory Note",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DateTime? dischargeDate;

            try
            {
                dischargeDate =
                    _discharge.GetDischargeDate(_bill.AdmissionId);

                // Not yet discharged: confirm, then discharge.
                // Already discharged: just show the note again.
                if (dischargeDate == null)
                {
                    var confirm = MessageBox.Show(
                        "Create a Promissory Note for the balance of " +
                        BillingController.Money(_bill.Remaining) +
                        " and DISCHARGE " + GetFullName() + "?",
                        "Promissory Note",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                        return;

                    dischargeDate =
                        _discharge.Discharge(_bill.AdmissionId);

                    MessageBox.Show(
                        "Patient has been discharged.",
                        "Discharge",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to discharge the patient:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            BuildPromissoryNote(dischargeDate.Value);
            ShowPreview("Promissory Note");

            ShowPatient();
            ShowBill();
        }

        private void BuildPromissoryNote(DateTime dischargeDate)
        {
            receiptLines = new List<ReceiptLine>();

            // Due date: 30 days after discharge
            DateTime dueDate = dischargeDate.AddDays(30);

            string balance =
                BillingController.Money(_bill.Remaining);

            AddHeader("PROMISSORY NOTE");
            AddPatientAndAdmission();

            AddText(
                "Discharge Date: " +
                dischargeDate.ToString("MMM dd, yyyy h:mm tt"));
            AddRule();

            AddBillingDetails();

            // AGREEMENT
            AddText("AGREEMENT BETWEEN HOSPITAL AND PATIENT", "", true);

            AddParagraph(
                "1. I, " + GetFullName() + ", acknowledge that I owe " +
                "the Hospital the remaining balance of " + balance + ".");

            AddParagraph(
                "2. I promise to pay this balance on or before " +
                dueDate.ToString("MMMM dd, yyyy") + ". Partial " +
                "payments may be made at the Cashier before that date.");

            AddParagraph(
                "3. The Co-Maker is jointly and severally liable with " +
                "the Patient for any unpaid amount.");

            AddParagraph(
                "4. The Hospital allows the discharge of the Patient " +
                "upon signing of this Promissory Note.");

            AddParagraph(
                "5. If the balance is not paid on the due date, the " +
                "Hospital may take lawful action to collect it.");

            AddRule();

            // SIGNATURES
            AddText("");
            AddText("Patient / Representative: __________________________");
            AddText("");
            AddText("Co-Maker (Name and Signature): __________________________");
            AddText("Co-Maker Address: __________________________");
            AddText("Co-Maker Contact: __________________________");
            AddText("");
            AddText("Approved by: __________________________");
            AddText("Cashier / Authorized Personnel");
        }

        // -----------------------------------------
        // 12. LOGOUT
        // -----------------------------------------
        private void btnLogout_Click(
            object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();

            loginForm.FormClosed += (s, args) =>
                this.Close();

            loginForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CashierDashboard dashboard = new CashierDashboard();
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();
            this.Hide();
        }
    }
}