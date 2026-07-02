namespace FarmaciaPedidos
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMedicamento = new TextBox();
            txtCantidad = new TextBox();
            cmbTipo = new ComboBox();
            rbCofarma = new RadioButton();
            rbEmpsephar = new RadioButton();
            rbCemefar = new RadioButton();
            chkPrincipal = new CheckBox();
            chkSecundaria = new CheckBox();
            btnConfirmar = new Button();
            btnBorrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 34);
            label1.Name = "label1";
            label1.Size = new Size(128, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre medicamento";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 60);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 1;
            label2.Text = "Tipo medicamento";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 89);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 2;
            label3.Text = "Cantidad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 123);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 3;
            label4.Text = "Distribuidor";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 156);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 4;
            label5.Text = "Sucursal";
            // 
            // txtMedicamento
            // 
            txtMedicamento.Location = new Point(166, 31);
            txtMedicamento.Name = "txtMedicamento";
            txtMedicamento.Size = new Size(159, 23);
            txtMedicamento.TabIndex = 5;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(95, 86);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(159, 23);
            txtCantidad.TabIndex = 6;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(166, 60);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(121, 23);
            cmbTipo.TabIndex = 7;
            // 
            // rbCofarma
            // 
            rbCofarma.AutoSize = true;
            rbCofarma.Location = new Point(96, 123);
            rbCofarma.Name = "rbCofarma";
            rbCofarma.Size = new Size(71, 19);
            rbCofarma.TabIndex = 8;
            rbCofarma.TabStop = true;
            rbCofarma.Text = "Cofarma";
            rbCofarma.UseVisualStyleBackColor = true;
            // 
            // rbEmpsephar
            // 
            rbEmpsephar.AutoSize = true;
            rbEmpsephar.Location = new Point(173, 123);
            rbEmpsephar.Name = "rbEmpsephar";
            rbEmpsephar.Size = new Size(84, 19);
            rbEmpsephar.TabIndex = 9;
            rbEmpsephar.TabStop = true;
            rbEmpsephar.Text = "Empsephar";
            rbEmpsephar.UseVisualStyleBackColor = true;
            // 
            // rbCemefar
            // 
            rbCemefar.AutoSize = true;
            rbCemefar.Location = new Point(282, 121);
            rbCemefar.Name = "rbCemefar";
            rbCemefar.Size = new Size(70, 19);
            rbCemefar.TabIndex = 10;
            rbCemefar.TabStop = true;
            rbCemefar.Text = "Cemefar";
            rbCemefar.UseVisualStyleBackColor = true;
            // 
            // chkPrincipal
            // 
            chkPrincipal.AutoSize = true;
            chkPrincipal.Location = new Point(85, 156);
            chkPrincipal.Name = "chkPrincipal";
            chkPrincipal.Size = new Size(72, 19);
            chkPrincipal.TabIndex = 11;
            chkPrincipal.Text = "Principal";
            chkPrincipal.UseVisualStyleBackColor = true;
            // 
            // chkSecundaria
            // 
            chkSecundaria.AutoSize = true;
            chkSecundaria.Location = new Point(175, 156);
            chkSecundaria.Name = "chkSecundaria";
            chkSecundaria.Size = new Size(84, 19);
            chkSecundaria.TabIndex = 12;
            chkSecundaria.Text = "Secundaria";
            chkSecundaria.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(15, 203);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 13;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(96, 203);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(75, 23);
            btnBorrar.TabIndex = 14;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBorrar);
            Controls.Add(btnConfirmar);
            Controls.Add(chkSecundaria);
            Controls.Add(chkPrincipal);
            Controls.Add(rbCemefar);
            Controls.Add(rbEmpsephar);
            Controls.Add(rbCofarma);
            Controls.Add(cmbTipo);
            Controls.Add(txtCantidad);
            Controls.Add(txtMedicamento);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMedicamento;
        private TextBox txtCantidad;
        private ComboBox cmbTipo;
        private RadioButton rbCofarma;
        private RadioButton rbEmpsephar;
        private RadioButton rbCemefar;
        private CheckBox chkPrincipal;
        private CheckBox chkSecundaria;
        private Button btnConfirmar;
        private Button btnBorrar;
    }
}
