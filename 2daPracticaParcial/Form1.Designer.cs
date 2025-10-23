namespace _2daPracticaParcial
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtIngresoLegajo = new System.Windows.Forms.TextBox();
            this.txtIngresoCantMaterias = new System.Windows.Forms.TextBox();
            this.txtIngresoCondicion = new System.Windows.Forms.TextBox();
            this.cmbSeleccionCarrera = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvTodos = new System.Windows.Forms.DataGridView();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTotalCuotaSubsidiados = new System.Windows.Forms.Label();
            this.lblEstudianteMayCuota = new System.Windows.Forms.Label();
            this.dgvFiltrada = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltrada)).BeginInit();
            this.SuspendLayout();
            // 
            // txtIngresoLegajo
            // 
            this.txtIngresoLegajo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngresoLegajo.Location = new System.Drawing.Point(49, 74);
            this.txtIngresoLegajo.Name = "txtIngresoLegajo";
            this.txtIngresoLegajo.Size = new System.Drawing.Size(193, 38);
            this.txtIngresoLegajo.TabIndex = 0;
            // 
            // txtIngresoCantMaterias
            // 
            this.txtIngresoCantMaterias.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngresoCantMaterias.Location = new System.Drawing.Point(49, 170);
            this.txtIngresoCantMaterias.Name = "txtIngresoCantMaterias";
            this.txtIngresoCantMaterias.Size = new System.Drawing.Size(193, 38);
            this.txtIngresoCantMaterias.TabIndex = 1;
            // 
            // txtIngresoCondicion
            // 
            this.txtIngresoCondicion.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngresoCondicion.Location = new System.Drawing.Point(49, 252);
            this.txtIngresoCondicion.Name = "txtIngresoCondicion";
            this.txtIngresoCondicion.Size = new System.Drawing.Size(193, 38);
            this.txtIngresoCondicion.TabIndex = 2;
            // 
            // cmbSeleccionCarrera
            // 
            this.cmbSeleccionCarrera.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSeleccionCarrera.FormattingEnabled = true;
            this.cmbSeleccionCarrera.Location = new System.Drawing.Point(49, 358);
            this.cmbSeleccionCarrera.Name = "cmbSeleccionCarrera";
            this.cmbSeleccionCarrera.Size = new System.Drawing.Size(193, 39);
            this.cmbSeleccionCarrera.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(104, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 26);
            this.label1.TabIndex = 4;
            this.label1.Text = "Legajo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 26);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cantidad de Materias";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(89, 223);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 26);
            this.label3.TabIndex = 6;
            this.label3.Text = "Condicion";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(47, 293);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(195, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Becado / Subsidiado / Normal";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(96, 329);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 26);
            this.label5.TabIndex = 8;
            this.label5.Text = "Carrera";
            // 
            // dgvTodos
            // 
            this.dgvTodos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTodos.Location = new System.Drawing.Point(411, 12);
            this.dgvTodos.Name = "dgvTodos";
            this.dgvTodos.Size = new System.Drawing.Size(899, 406);
            this.dgvTodos.TabIndex = 9;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.Location = new System.Drawing.Point(60, 428);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(169, 85);
            this.btnAgregar.TabIndex = 10;
            this.btnAgregar.Text = "AGREGAR";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 541);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(307, 31);
            this.label6.TabIndex = 11;
            this.label6.Text = "Estudiante mayor cuota:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 587);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(308, 31);
            this.label7.TabIndex = 12;
            this.label7.Text = "Total cuota subsidiados:";
            // 
            // lblTotalCuotaSubsidiados
            // 
            this.lblTotalCuotaSubsidiados.AutoSize = true;
            this.lblTotalCuotaSubsidiados.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCuotaSubsidiados.Location = new System.Drawing.Point(326, 587);
            this.lblTotalCuotaSubsidiados.Name = "lblTotalCuotaSubsidiados";
            this.lblTotalCuotaSubsidiados.Size = new System.Drawing.Size(29, 31);
            this.lblTotalCuotaSubsidiados.TabIndex = 13;
            this.lblTotalCuotaSubsidiados.Text = "0";
            // 
            // lblEstudianteMayCuota
            // 
            this.lblEstudianteMayCuota.AutoSize = true;
            this.lblEstudianteMayCuota.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstudianteMayCuota.Location = new System.Drawing.Point(326, 541);
            this.lblEstudianteMayCuota.Name = "lblEstudianteMayCuota";
            this.lblEstudianteMayCuota.Size = new System.Drawing.Size(29, 31);
            this.lblEstudianteMayCuota.TabIndex = 14;
            this.lblEstudianteMayCuota.Text = "0";
            // 
            // dgvFiltrada
            // 
            this.dgvFiltrada.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiltrada.Location = new System.Drawing.Point(873, 428);
            this.dgvFiltrada.Name = "dgvFiltrada";
            this.dgvFiltrada.Size = new System.Drawing.Size(437, 252);
            this.dgvFiltrada.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(1322, 692);
            this.Controls.Add(this.dgvFiltrada);
            this.Controls.Add(this.lblEstudianteMayCuota);
            this.Controls.Add(this.lblTotalCuotaSubsidiados);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.dgvTodos);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbSeleccionCarrera);
            this.Controls.Add(this.txtIngresoCondicion);
            this.Controls.Add(this.txtIngresoCantMaterias);
            this.Controls.Add(this.txtIngresoLegajo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltrada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIngresoLegajo;
        private System.Windows.Forms.TextBox txtIngresoCantMaterias;
        private System.Windows.Forms.TextBox txtIngresoCondicion;
        private System.Windows.Forms.ComboBox cmbSeleccionCarrera;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvTodos;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTotalCuotaSubsidiados;
        private System.Windows.Forms.Label lblEstudianteMayCuota;
        private System.Windows.Forms.DataGridView dgvFiltrada;
    }
}

