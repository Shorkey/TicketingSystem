namespace TicketingSystem.Forms
{
    partial class FrmTrains
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.nudCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.txtTrainName = new System.Windows.Forms.TextBox();
            this.lblTrainName = new System.Windows.Forms.Label();
            this.txtTrainNumber = new System.Windows.Forms.TextBox();
            this.lblTrainNumber = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvTrains = new System.Windows.Forms.DataGridView();
            this.errTrains = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrains)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTrains)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(169, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Trains";
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.nudCapacity);
            this.grpDetails.Controls.Add(this.lblCapacity);
            this.grpDetails.Controls.Add(this.txtTrainName);
            this.grpDetails.Controls.Add(this.lblTrainName);
            this.grpDetails.Controls.Add(this.txtTrainNumber);
            this.grpDetails.Controls.Add(this.lblTrainNumber);
            this.grpDetails.Location = new System.Drawing.Point(17, 53);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(600, 140);
            this.grpDetails.TabIndex = 1;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Train Details";
            // 
            // nudCapacity
            // 
            this.nudCapacity.Location = new System.Drawing.Point(140, 97);
            this.nudCapacity.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudCapacity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCapacity.Name = "nudCapacity";
            this.nudCapacity.Size = new System.Drawing.Size(100, 20);
            this.nudCapacity.TabIndex = 5;
            this.nudCapacity.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(20, 100);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(51, 13);
            this.lblCapacity.TabIndex = 4;
            this.lblCapacity.Text = "Capacity:";
            // 
            // txtTrainName
            // 
            this.txtTrainName.Location = new System.Drawing.Point(140, 62);
            this.txtTrainName.MaxLength = 20;
            this.txtTrainName.Name = "txtTrainName";
            this.txtTrainName.Size = new System.Drawing.Size(250, 20);
            this.txtTrainName.TabIndex = 3;
            this.txtTrainName.Validating += new System.ComponentModel.CancelEventHandler(this.txtTrainName_Validating);
            // 
            // lblTrainName
            // 
            this.lblTrainName.AutoSize = true;
            this.lblTrainName.Location = new System.Drawing.Point(20, 65);
            this.lblTrainName.Name = "lblTrainName";
            this.lblTrainName.Size = new System.Drawing.Size(65, 13);
            this.lblTrainName.TabIndex = 2;
            this.lblTrainName.Text = "Train Name:";
            // 
            // txtTrainNumber
            // 
            this.txtTrainNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrainNumber.Location = new System.Drawing.Point(140, 27);
            this.txtTrainNumber.MaxLength = 20;
            this.txtTrainNumber.Name = "txtTrainNumber";
            this.txtTrainNumber.Size = new System.Drawing.Size(250, 20);
            this.txtTrainNumber.TabIndex = 1;
            this.txtTrainNumber.Validating += new System.ComponentModel.CancelEventHandler(this.txtTrainNumber_Validating);
            // 
            // lblTrainNumber
            // 
            this.lblTrainNumber.AutoSize = true;
            this.lblTrainNumber.Location = new System.Drawing.Point(20, 30);
            this.lblTrainNumber.Name = "lblTrainNumber";
            this.lblTrainNumber.Size = new System.Drawing.Size(74, 13);
            this.lblTrainNumber.TabIndex = 0;
            this.lblTrainNumber.Text = "Train Number:";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(16, 199);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(97, 199);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(178, 199);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.CausesValidation = false;
            this.btnClear.Location = new System.Drawing.Point(259, 199);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvTrains
            // 
            this.dgvTrains.AllowUserToAddRows = false;
            this.dgvTrains.AllowUserToDeleteRows = false;
            this.dgvTrains.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTrains.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrains.BackgroundColor = System.Drawing.Color.White;
            this.dgvTrains.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrains.Location = new System.Drawing.Point(16, 228);
            this.dgvTrains.MultiSelect = false;
            this.dgvTrains.Name = "dgvTrains";
            this.dgvTrains.ReadOnly = true;
            this.dgvTrains.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrains.Size = new System.Drawing.Size(856, 271);
            this.dgvTrains.TabIndex = 6;
            this.dgvTrains.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTrains_CellClick);
            // 
            // errTrains
            // 
            this.errTrains.ContainerControl = this;
            // 
            // FrmTrains
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.dgvTrains);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.lblTitle);
            this.Name = "FrmTrains";
            this.Text = "Trains";
            this.Load += new System.EventHandler(this.FrmTrains_Load);
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrains)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errTrains)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.TextBox txtTrainName;
        private System.Windows.Forms.Label lblTrainName;
        private System.Windows.Forms.TextBox txtTrainNumber;
        private System.Windows.Forms.Label lblTrainNumber;
        private System.Windows.Forms.NumericUpDown nudCapacity;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvTrains;
        private System.Windows.Forms.ErrorProvider errTrains;
    }
}