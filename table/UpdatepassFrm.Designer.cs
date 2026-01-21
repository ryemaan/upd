namespace table
{
    partial class UpdatepassFrm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.updpassbtn = new System.Windows.Forms.Button();
            this.newpasstxt = new System.Windows.Forms.TextBox();
            this.confnewpasstxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(248, 166);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "New password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(248, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Confirm new password";
            // 
            // updpassbtn
            // 
            this.updpassbtn.Location = new System.Drawing.Point(372, 243);
            this.updpassbtn.Name = "updpassbtn";
            this.updpassbtn.Size = new System.Drawing.Size(122, 23);
            this.updpassbtn.TabIndex = 2;
            this.updpassbtn.Text = "Update password";
            this.updpassbtn.UseVisualStyleBackColor = true;
            this.updpassbtn.Click += new System.EventHandler(this.updpassbtn_Click);
            // 
            // newpasstxt
            // 
            this.newpasstxt.Location = new System.Drawing.Point(372, 166);
            this.newpasstxt.Name = "newpasstxt";
            this.newpasstxt.Size = new System.Drawing.Size(122, 20);
            this.newpasstxt.TabIndex = 3;
            // 
            // confnewpasstxt
            // 
            this.confnewpasstxt.Location = new System.Drawing.Point(372, 197);
            this.confnewpasstxt.Name = "confnewpasstxt";
            this.confnewpasstxt.Size = new System.Drawing.Size(122, 20);
            this.confnewpasstxt.TabIndex = 4;
            // 
            // UpdatepassFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.confnewpasstxt);
            this.Controls.Add(this.newpasstxt);
            this.Controls.Add(this.updpassbtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "UpdatepassFrm";
            this.Text = "UpdatepassFrm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button updpassbtn;
        private System.Windows.Forms.TextBox newpasstxt;
        private System.Windows.Forms.TextBox confnewpasstxt;
    }
}