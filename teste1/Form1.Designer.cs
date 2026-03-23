namespace teste1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            name2 = new Label();
            name1 = new Label();
            txtMatricule = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            linkLInscription = new LinkLabel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // name2
            // 
            name2.AutoSize = true;
            name2.Location = new Point(117, 165);
            name2.Name = "name2";
            name2.Size = new Size(71, 20);
            name2.TabIndex = 0;
            name2.Text = "Matricule";
            // 
            // name1
            // 
            name1.AutoSize = true;
            name1.Location = new Point(117, 215);
            name1.Name = "name1";
            name1.Size = new Size(96, 20);
            name1.TabIndex = 1;
            name1.Text = "Mot de Passe";
            // 
            // txtMatricule
            // 
            txtMatricule.Location = new Point(219, 162);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(238, 27);
            txtMatricule.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(219, 212);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(238, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(117, 269);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 48);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Se connecter";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // linkLInscription
            // 
            linkLInscription.AutoSize = true;
            linkLInscription.Location = new Point(277, 337);
            linkLInscription.Name = "linkLInscription";
            linkLInscription.Size = new Size(180, 20);
            linkLInscription.TabIndex = 5;
            linkLInscription.TabStop = true;
            linkLInscription.Text = "Demander une inscription";
            linkLInscription.LinkClicked += linkLInscription_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(117, 337);
            label1.Name = "label1";
            label1.Size = new Size(166, 20);
            label1.TabIndex = 6;
            label1.Text = "Pas encore de compte ?";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkBlue;
            label2.Location = new Point(160, 39);
            label2.Name = "label2";
            label2.Size = new Size(284, 46);
            label2.TabIndex = 7;
            label2.Text = "Bibliothèque Univ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(205, 101);
            label3.Name = "label3";
            label3.Size = new Size(194, 28);
            label3.TabIndex = 8;
            label3.Text = "Connexion au portail";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(581, 453);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(linkLInscription);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtMatricule);
            Controls.Add(name1);
            Controls.Add(name2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label name2;
        private Label name1;
        private TextBox txtMatricule;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel linkLInscription;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
