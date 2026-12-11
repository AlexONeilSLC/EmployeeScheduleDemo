namespace EmployeeScheduleDemo
{
    partial class Form1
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
            this.startTimeDtp = new System.Windows.Forms.DateTimePicker();
            this.endTimeDtp = new System.Windows.Forms.DateTimePicker();
            this.startTimeLbl = new System.Windows.Forms.Label();
            this.endTimeLbl = new System.Windows.Forms.Label();
            this.empScheduleLbl = new System.Windows.Forms.Label();
            this.submitTimeBtn = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.startDateDtp = new System.Windows.Forms.DateTimePicker();
            this.endDateDtp = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // startTimeDtp
            // 
            this.startTimeDtp.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.startTimeDtp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.startTimeDtp.Location = new System.Drawing.Point(514, 131);
            this.startTimeDtp.Name = "startTimeDtp";
            this.startTimeDtp.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.startTimeDtp.Size = new System.Drawing.Size(167, 22);
            this.startTimeDtp.TabIndex = 0;
            // 
            // endTimeDtp
            // 
            this.endTimeDtp.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.endTimeDtp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.endTimeDtp.Location = new System.Drawing.Point(514, 198);
            this.endTimeDtp.Name = "endTimeDtp";
            this.endTimeDtp.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.endTimeDtp.Size = new System.Drawing.Size(167, 22);
            this.endTimeDtp.TabIndex = 1;
            // 
            // startTimeLbl
            // 
            this.startTimeLbl.AutoSize = true;
            this.startTimeLbl.Location = new System.Drawing.Point(422, 136);
            this.startTimeLbl.Name = "startTimeLbl";
            this.startTimeLbl.Size = new System.Drawing.Size(71, 16);
            this.startTimeLbl.TabIndex = 2;
            this.startTimeLbl.Text = "Start Time:";
            // 
            // endTimeLbl
            // 
            this.endTimeLbl.AutoSize = true;
            this.endTimeLbl.Location = new System.Drawing.Point(422, 200);
            this.endTimeLbl.Name = "endTimeLbl";
            this.endTimeLbl.Size = new System.Drawing.Size(68, 16);
            this.endTimeLbl.TabIndex = 3;
            this.endTimeLbl.Text = "End Time:";
            // 
            // empScheduleLbl
            // 
            this.empScheduleLbl.AutoSize = true;
            this.empScheduleLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.empScheduleLbl.Location = new System.Drawing.Point(95, 36);
            this.empScheduleLbl.Name = "empScheduleLbl";
            this.empScheduleLbl.Size = new System.Drawing.Size(577, 46);
            this.empScheduleLbl.TabIndex = 4;
            this.empScheduleLbl.Text = "Employee Scheduling System";
            // 
            // submitTimeBtn
            // 
            this.submitTimeBtn.Location = new System.Drawing.Point(425, 255);
            this.submitTimeBtn.Name = "submitTimeBtn";
            this.submitTimeBtn.Size = new System.Drawing.Size(199, 34);
            this.submitTimeBtn.TabIndex = 5;
            this.submitTimeBtn.Text = "Add to Schedule";
            this.submitTimeBtn.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(268, 200);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(120, 20);
            this.listBox1.TabIndex = 6;
            // 
            // startDateDtp
            // 
            this.startDateDtp.Location = new System.Drawing.Point(514, 160);
            this.startDateDtp.Name = "startDateDtp";
            this.startDateDtp.Size = new System.Drawing.Size(167, 22);
            this.startDateDtp.TabIndex = 7;
            // 
            // endDateDtp
            // 
            this.endDateDtp.Location = new System.Drawing.Point(514, 227);
            this.endDateDtp.Name = "endDateDtp";
            this.endDateDtp.Size = new System.Drawing.Size(167, 22);
            this.endDateDtp.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.endDateDtp);
            this.Controls.Add(this.startDateDtp);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.submitTimeBtn);
            this.Controls.Add(this.empScheduleLbl);
            this.Controls.Add(this.endTimeLbl);
            this.Controls.Add(this.startTimeLbl);
            this.Controls.Add(this.endTimeDtp);
            this.Controls.Add(this.startTimeDtp);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker startTimeDtp;
        private System.Windows.Forms.DateTimePicker endTimeDtp;
        private System.Windows.Forms.Label startTimeLbl;
        private System.Windows.Forms.Label endTimeLbl;
        private System.Windows.Forms.Label empScheduleLbl;
        private System.Windows.Forms.Button submitTimeBtn;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.DateTimePicker startDateDtp;
        private System.Windows.Forms.DateTimePicker endDateDtp;
    }
}

