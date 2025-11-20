namespace Ejemplo_MezclaNatural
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
            btnOrdenar = new Button();
            btnAgregar = new Button();
            txtNombre = new TextBox();
            lstEmpleados = new ListBox();
            txtSalario = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnOrdenar
            // 
            btnOrdenar.BackColor = Color.MediumAquamarine;
            btnOrdenar.Font = new Font("Bubble Shine", 14.25F);
            btnOrdenar.ForeColor = SystemColors.Control;
            btnOrdenar.Location = new Point(213, 21);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(75, 32);
            btnOrdenar.TabIndex = 0;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = false;
            btnOrdenar.Click += btnOrdenar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.MediumAquamarine;
            btnAgregar.Font = new Font("Bubble Shine", 14.25F);
            btnAgregar.ForeColor = SystemColors.Control;
            btnAgregar.Location = new Point(213, 71);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 32);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(76, 23);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // lstEmpleados
            // 
            lstEmpleados.FormattingEnabled = true;
            lstEmpleados.Location = new Point(12, 144);
            lstEmpleados.Name = "lstEmpleados";
            lstEmpleados.Size = new Size(249, 244);
            lstEmpleados.TabIndex = 3;
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(76, 71);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(100, 23);
            txtSalario.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bubble Shine", 14.25F);
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(58, 22);
            label1.TabIndex = 5;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bubble Shine", 14.25F);
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(53, 22);
            label2.TabIndex = 6;
            label2.Text = "Salario";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSalario);
            Controls.Add(lstEmpleados);
            Controls.Add(txtNombre);
            Controls.Add(btnAgregar);
            Controls.Add(btnOrdenar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOrdenar;
        private Button btnAgregar;
        private TextBox txtNombre;
        private ListBox lstEmpleados;
        private TextBox txtSalario;
        private Label label1;
        private Label label2;
    }
}
