namespace EXAMEN_2DO_PARCIAL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.TextBox tbnombre;
        private System.Windows.Forms.Label labelFecha;
        private System.Windows.Forms.TextBox tbfecha;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.Label lbCelsius;
        private System.Windows.Forms.Label labelF;
        private System.Windows.Forms.Label lbFahrenheit;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.Label lbConexion;
        private System.Windows.Forms.Button btnServo;
        private System.Windows.Forms.Label labelServo;
        private System.Windows.Forms.Label lbServoEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelNombre = new System.Windows.Forms.Label();
            this.tbnombre = new System.Windows.Forms.TextBox();
            this.labelFecha = new System.Windows.Forms.Label();
            this.tbfecha = new System.Windows.Forms.TextBox();
            this.labelC = new System.Windows.Forms.Label();
            this.lbCelsius = new System.Windows.Forms.Label();
            this.labelF = new System.Windows.Forms.Label();
            this.lbFahrenheit = new System.Windows.Forms.Label();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.lbConexion = new System.Windows.Forms.Label();
            this.btnServo = new System.Windows.Forms.Button();
            this.labelServo = new System.Windows.Forms.Label();
            this.lbServoEstado = new System.Windows.Forms.Label();
            this.labelRaw = new System.Windows.Forms.Label();
            this.lbRawValue = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(20, 20);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(54, 16);
            this.labelNombre.TabIndex = 0;
            this.labelNombre.Text = "Usuario";
            // 
            // tbnombre
            // 
            this.tbnombre.Location = new System.Drawing.Point(150, 16);
            this.tbnombre.Name = "tbnombre";
            this.tbnombre.Size = new System.Drawing.Size(180, 22);
            this.tbnombre.TabIndex = 1;
            // 
            // labelFecha
            // 
            this.labelFecha.AutoSize = true;
            this.labelFecha.Location = new System.Drawing.Point(20, 55);
            this.labelFecha.Name = "labelFecha";
            this.labelFecha.Size = new System.Drawing.Size(48, 16);
            this.labelFecha.TabIndex = 2;
            this.labelFecha.Text = "Fecha:";
            this.labelFecha.Click += new System.EventHandler(this.labelFecha_Click);
            // 
            // tbfecha
            // 
            this.tbfecha.Location = new System.Drawing.Point(150, 51);
            this.tbfecha.Name = "tbfecha";
            this.tbfecha.Size = new System.Drawing.Size(180, 22);
            this.tbfecha.TabIndex = 3;
            // 
            // labelC
            // 
            this.labelC.AutoSize = true;
            this.labelC.Location = new System.Drawing.Point(20, 120);
            this.labelC.Name = "labelC";
            this.labelC.Size = new System.Drawing.Size(104, 16);
            this.labelC.TabIndex = 6;
            this.labelC.Text = "Temperatura °C:";
            // 
            // lbCelsius
            // 
            this.lbCelsius.AutoSize = true;
            this.lbCelsius.Location = new System.Drawing.Point(150, 120);
            this.lbCelsius.Name = "lbCelsius";
            this.lbCelsius.Size = new System.Drawing.Size(24, 16);
            this.lbCelsius.TabIndex = 7;
            this.lbCelsius.Text = "0.0";
            // 
            // labelF
            // 
            this.labelF.AutoSize = true;
            this.labelF.Location = new System.Drawing.Point(20, 145);
            this.labelF.Name = "labelF";
            this.labelF.Size = new System.Drawing.Size(103, 16);
            this.labelF.TabIndex = 8;
            this.labelF.Text = "Temperatura °F:";
            // 
            // lbFahrenheit
            // 
            this.lbFahrenheit.AutoSize = true;
            this.lbFahrenheit.Location = new System.Drawing.Point(150, 145);
            this.lbFahrenheit.Name = "lbFahrenheit";
            this.lbFahrenheit.Size = new System.Drawing.Size(24, 16);
            this.lbFahrenheit.TabIndex = 9;
            this.lbFahrenheit.Text = "0.0";
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(360, 16);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(100, 25);
            this.btnConectar.TabIndex = 10;
            this.btnConectar.Text = "Conectar";
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(360, 51);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(100, 25);
            this.btnDesconectar.TabIndex = 11;
            this.btnDesconectar.Text = "Desconectar";
            // 
            // lbConexion
            // 
            this.lbConexion.AutoSize = true;
            this.lbConexion.Location = new System.Drawing.Point(360, 85);
            this.lbConexion.Name = "lbConexion";
            this.lbConexion.Size = new System.Drawing.Size(96, 16);
            this.lbConexion.TabIndex = 12;
            this.lbConexion.Text = "Desconectado";
            // 
            // btnServo
            // 
            this.btnServo.Location = new System.Drawing.Point(360, 120);
            this.btnServo.Name = "btnServo";
            this.btnServo.Size = new System.Drawing.Size(100, 25);
            this.btnServo.TabIndex = 13;
            this.btnServo.Text = "Servo";
            this.btnServo.Click += new System.EventHandler(this.btnServo_Click_1);
            // 
            // labelServo
            // 
            this.labelServo.AutoSize = true;
            this.labelServo.Location = new System.Drawing.Point(360, 155);
            this.labelServo.Name = "labelServo";
            this.labelServo.Size = new System.Drawing.Size(54, 16);
            this.labelServo.TabIndex = 14;
            this.labelServo.Text = "SERVO";
            this.labelServo.Click += new System.EventHandler(this.labelServo_Click);
            // 
            // lbServoEstado
            // 
            this.lbServoEstado.AutoSize = true;
            this.lbServoEstado.Location = new System.Drawing.Point(424, 155);
            this.lbServoEstado.Name = "lbServoEstado";
            this.lbServoEstado.Size = new System.Drawing.Size(64, 16);
            this.lbServoEstado.TabIndex = 15;
            this.lbServoEstado.Text = "Apagado";
            this.lbServoEstado.Click += new System.EventHandler(this.lbServoEstado_Click);
            // 
            // labelRaw
            // 
            this.labelRaw.AutoSize = true;
            this.labelRaw.Location = new System.Drawing.Point(20, 95);
            this.labelRaw.Name = "labelRaw";
            this.labelRaw.Size = new System.Drawing.Size(72, 16);
            this.labelRaw.TabIndex = 4;
            this.labelRaw.Text = "RawValue:";
            // 
            // lbRawValue
            // 
            this.lbRawValue.AutoSize = true;
            this.lbRawValue.Location = new System.Drawing.Point(150, 95);
            this.lbRawValue.Name = "lbRawValue";
            this.lbRawValue.Size = new System.Drawing.Size(14, 16);
            this.lbRawValue.TabIndex = 5;
            this.lbRawValue.Text = "0";
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(500, 190);
            this.Controls.Add(this.labelNombre);
            this.Controls.Add(this.tbnombre);
            this.Controls.Add(this.labelFecha);
            this.Controls.Add(this.tbfecha);
            this.Controls.Add(this.labelRaw);
            this.Controls.Add(this.lbRawValue);
            this.Controls.Add(this.labelC);
            this.Controls.Add(this.lbCelsius);
            this.Controls.Add(this.labelF);
            this.Controls.Add(this.lbFahrenheit);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.lbConexion);
            this.Controls.Add(this.btnServo);
            this.Controls.Add(this.labelServo);
            this.Controls.Add(this.lbServoEstado);
            this.Name = "Form1";
            this.Text = "EXAMEN";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label labelRaw;
        private System.Windows.Forms.Label lbRawValue;
    }
}