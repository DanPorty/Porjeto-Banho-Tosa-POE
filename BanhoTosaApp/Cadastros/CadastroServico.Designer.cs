namespace BanhoTosaApp.Cadastros
{
    partial class CadastroServico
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
            cmbTarefa = new ReaLTaiizor.Controls.MaterialComboBox();
            lblValor = new ReaLTaiizor.Controls.MaterialLabel();
            nudValor = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(nudValor);
            tabPageCadastro.Controls.Add(lblValor);
            tabPageCadastro.Controls.Add(cmbTarefa);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Size = new Size(786, 418);
            tabPageCadastro.Controls.SetChildIndex(cmbTarefa, 0);
            tabPageCadastro.Controls.SetChildIndex(lblValor, 0);
            tabPageCadastro.Controls.SetChildIndex(nudValor, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(794, 451);
            //
            // cmbTarefa
            //
            cmbTarefa.AutoResize = false;
            cmbTarefa.BackColor = Color.FromArgb(255, 255, 255);
            cmbTarefa.Depth = 0;
            cmbTarefa.DrawMode = DrawMode.OwnerDrawVariable;
            cmbTarefa.DropDownHeight = 218;
            cmbTarefa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTarefa.DropDownWidth = 121;
            cmbTarefa.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbTarefa.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbTarefa.FormattingEnabled = true;
            cmbTarefa.Hint = "Tarefa";
            cmbTarefa.IntegralHeight = false;
            cmbTarefa.ItemHeight = 43;
            cmbTarefa.Location = new Point(20, 100);
            cmbTarefa.MaxDropDownItems = 4;
            cmbTarefa.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbTarefa.Name = "cmbTarefa";
            cmbTarefa.Size = new Size(250, 49);
            cmbTarefa.StartIndex = 0;
            cmbTarefa.TabIndex = 4;
            //
            // lblValor
            //
            lblValor.AutoSize = true;
            lblValor.Depth = 0;
            lblValor.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblValor.Location = new Point(20, 170);
            lblValor.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(80, 19);
            lblValor.TabIndex = 5;
            lblValor.Text = "Valor (R$)";
            //
            // nudValor
            //
            nudValor.DecimalPlaces = 2;
            nudValor.Location = new Point(20, 195);
            nudValor.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new Size(150, 27);
            nudValor.TabIndex = 6;
            nudValor.ThousandsSeparator = true;
            //
            // CadastroServico
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Location = new Point(0, 0);
            Name = "CadastroServico";
            Text = "Cadastro de Serviço";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cmbTarefa;
        private ReaLTaiizor.Controls.MaterialLabel lblValor;
        private NumericUpDown nudValor;
    }
}
