namespace Academic_Tracking_SMS1_
{
    partial class StudentGrades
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentGrades));
            this.txtStudentid = new System.Windows.Forms.TextBox();
            this.lblStudentId = new System.Windows.Forms.Label();
            this.dgvsemester = new System.Windows.Forms.DataGridView();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvprogress = new System.Windows.Forms.DataGridView();
            this.dgvInc = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsemester)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvprogress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInc)).BeginInit();
            this.SuspendLayout();
            // 
            // txtStudentid
            // 
            this.txtStudentid.Location = new System.Drawing.Point(101, 51);
            this.txtStudentid.Name = "txtStudentid";
            this.txtStudentid.Size = new System.Drawing.Size(205, 20);
            this.txtStudentid.TabIndex = 0;
            // 
            // lblStudentId
            // 
            this.lblStudentId.AutoSize = true;
            this.lblStudentId.BackColor = System.Drawing.Color.Linen;
            this.lblStudentId.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentId.ForeColor = System.Drawing.Color.Maroon;
            this.lblStudentId.Location = new System.Drawing.Point(20, 53);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(75, 16);
            this.lblStudentId.TabIndex = 4;
            this.lblStudentId.Text = "Student Id:";
            // 
            // dgvsemester
            // 
            this.dgvsemester.BackgroundColor = System.Drawing.Color.White;
            this.dgvsemester.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsemester.Location = new System.Drawing.Point(23, 77);
            this.dgvsemester.Name = "dgvsemester";
            this.dgvsemester.Size = new System.Drawing.Size(502, 371);
            this.dgvsemester.TabIndex = 8;
            this.dgvsemester.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.LightCoral;
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(324, 43);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(187, 33);
            this.btnSubmit.TabIndex = 12;
            this.btnSubmit.Text = "SUBMIT";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.LightCoral;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(533, 43);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(105, 31);
            this.btnRefresh.TabIndex = 13;
            this.btnRefresh.Text = "REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvprogress
            // 
            this.dgvprogress.BackgroundColor = System.Drawing.Color.White;
            this.dgvprogress.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvprogress.Location = new System.Drawing.Point(533, 77);
            this.dgvprogress.Name = "dgvprogress";
            this.dgvprogress.Size = new System.Drawing.Size(300, 170);
            this.dgvprogress.TabIndex = 14;
            // 
            // dgvInc
            // 
            this.dgvInc.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvInc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInc.Location = new System.Drawing.Point(533, 253);
            this.dgvInc.Name = "dgvInc";
            this.dgvInc.Size = new System.Drawing.Size(300, 195);
            this.dgvInc.TabIndex = 15;
            this.dgvInc.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgcINC_CellContentClick);
            // 
            // StudentGrades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(854, 464);
            this.Controls.Add(this.dgvInc);
            this.Controls.Add(this.dgvprogress);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.dgvsemester);
            this.Controls.Add(this.lblStudentId);
            this.Controls.Add(this.txtStudentid);
            this.Name = "StudentGrades";
            this.Text = "StudentGrades";
            this.Load += new System.EventHandler(this.StudentGrades_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvsemester)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvprogress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStudentid;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.DataGridView dgvsemester;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvprogress;
        private System.Windows.Forms.DataGridView dgvInc;
    }
}