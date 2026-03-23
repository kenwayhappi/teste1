namespace teste1
{
    partial class FormInscription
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnSInscrire = new Button();
            txtMatricule = new TextBox();
            txtNom = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(187, 85);
            label1.Name = "label1";
            label1.Size = new Size(192, 25);
            label1.TabIndex = 0;
            label1.Text = "Demande d'Inscription";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 140);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 1;
            label2.Text = "Matricule Étudiant";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(96, 185);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 2;
            label3.Text = "Nom Complet";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(96, 228);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(96, 268);
            label5.Name = "label5";
            label5.Size = new Size(98, 20);
            label5.TabIndex = 4;
            label5.Text = "Mot de passe";
            // 
            // btnSInscrire
            // 
            btnSInscrire.Location = new Point(96, 318);
            btnSInscrire.Name = "btnSInscrire";
            btnSInscrire.Size = new Size(352, 62);
            btnSInscrire.TabIndex = 5;
            btnSInscrire.Text = "Soumettre ma demande";
            btnSInscrire.UseVisualStyleBackColor = true;
            btnSInscrire.Click += btnSInscrire_Click;
            // 
            // txtMatricule
            // 
            txtMatricule.Location = new Point(232, 137);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(216, 27);
            txtMatricule.TabIndex = 6;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(232, 178);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(216, 27);
            txtNom.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(232, 225);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(216, 27);
            txtEmail.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(232, 265);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(216, 27);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 192);
            label6.Location = new Point(136, 26);
            label6.Name = "label6";
            label6.Size = new Size(312, 50);
            label6.TabIndex = 10;
            label6.Text = "Bibliothèque Univ";
            label6.Click += label6_Click;
            // 
            // FormInscription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 430);
            Controls.Add(label6);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtNom);
            Controls.Add(txtMatricule);
            Controls.Add(btnSInscrire);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormInscription";
            Text = "FormInscription";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnSInscrire;
        private TextBox txtMatricule;
        private TextBox txtNom;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label label6;
    }
}