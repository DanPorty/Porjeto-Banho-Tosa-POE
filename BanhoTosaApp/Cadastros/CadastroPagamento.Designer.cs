namespace BanhoTosaApp.Cadastros
{
    partial class CadastroPagamento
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
            cmbAgendamento = new ReaLTaiizor.Controls.MaterialComboBox();
            lblResumo = new ReaLTaiizor.Controls.MaterialLabel();
            lblValorTotal = new ReaLTaiizor.Controls.MaterialLabel();
            nudValorTotal = new NumericUpDown();
            cmbMetodoPag = new ReaLTaiizor.Controls.MaterialComboBox();
            chkFoiPago = new ReaLTaiizor.Controls.MaterialCheckBox();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorTotal).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(chkFoiPago);
            tabPageCadastro.Controls.Add(cmbMetodoPag);
            tabPageCadastro.Controls.Add(nudValorTotal);
            tabPageCadastro.Controls.Add(lblValorTotal);
            tabPageCadastro.Controls.Add(lblResumo);
            tabPageCadastro.Controls.Add(cmbAgendamento);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Size = new Size(786, 418);
            tabPageCadastro.Controls.SetChildIndex(txtId, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbAgendamento, 0);
            tabPageCadastro.Controls.SetChildIndex(lblResumo, 0);
            tabPageCadastro.Controls.SetChildIndex(lblValorTotal, 0);
            tabPageCadastro.Controls.SetChildIndex(nudValorTotal, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbMetodoPag, 0);
            tabPageCadastro.Controls.SetChildIndex(chkFoiPago, 0);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Size = new Size(794, 451);
            // 
            // cmbAgendamento
            // 
            cmbAgendamento.AutoResize = false;
            cmbAgendamento.BackColor = Color.FromArgb(255, 255, 255);
            cmbAgendamento.Depth = 0;
            cmbAgendamento.DrawMode = DrawMode.OwnerDrawVariable;
            cmbAgendamento.DropDownHeight = 218;
            cmbAgendamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAgendamento.DropDownWidth = 121;
            cmbAgendamento.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbAgendamento.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbAgendamento.FormattingEnabled = true;
            cmbAgendamento.Hint = "Agendamento";
            cmbAgendamento.IntegralHeight = false;
            cmbAgendamento.ItemHeight = 54;
            cmbAgendamento.Location = new Point(20, 100);
            cmbAgendamento.MaxDropDownItems = 4;
            cmbAgendamento.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbAgendamento.Name = "cmbAgendamento";
            cmbAgendamento.Size = new Size(520, 60);
            cmbAgendamento.StartIndex = 0;
            cmbAgendamento.TabIndex = 4;
            cmbAgendamento.SelectedIndexChanged += cmbAgendamento_SelectedIndexChanged;
            // 
            // lblResumo
            // 
            lblResumo.AutoSize = true;
            lblResumo.Depth = 0;
            lblResumo.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblResumo.Location = new Point(20, 160);
            lblResumo.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblResumo.Name = "lblResumo";
            lblResumo.Size = new Size(441, 24);
            lblResumo.TabIndex = 5;
            lblResumo.Text = "Selecione um agendamento para calcular o valor.";
            // 
            // lblValorTotal
            // 
            lblValorTotal.AutoSize = true;
            lblValorTotal.Depth = 0;
            lblValorTotal.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblValorTotal.Location = new Point(20, 195);
            lblValorTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(141, 24);
            lblValorTotal.TabIndex = 6;
            lblValorTotal.Text = "Valor Total (R$)";
            // 
            // nudValorTotal
            // 
            nudValorTotal.DecimalPlaces = 2;
            nudValorTotal.Enabled = false;
            nudValorTotal.Location = new Point(20, 220);
            nudValorTotal.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudValorTotal.Name = "nudValorTotal";
            nudValorTotal.Size = new Size(150, 27);
            nudValorTotal.TabIndex = 7;
            nudValorTotal.ThousandsSeparator = true;
            // 
            // cmbMetodoPag
            // 
            cmbMetodoPag.AutoResize = false;
            cmbMetodoPag.BackColor = Color.FromArgb(255, 255, 255);
            cmbMetodoPag.Depth = 0;
            cmbMetodoPag.DrawMode = DrawMode.OwnerDrawVariable;
            cmbMetodoPag.DropDownHeight = 218;
            cmbMetodoPag.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPag.DropDownWidth = 121;
            cmbMetodoPag.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbMetodoPag.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbMetodoPag.FormattingEnabled = true;
            cmbMetodoPag.Hint = "Método de Pagamento";
            cmbMetodoPag.IntegralHeight = false;
            cmbMetodoPag.ItemHeight = 54;
            cmbMetodoPag.Items.AddRange(new object[] { "Dinheiro", "Pix", "Cartão de Crédito", "Cartão de Débito" });
            cmbMetodoPag.Location = new Point(290, 195);
            cmbMetodoPag.MaxDropDownItems = 4;
            cmbMetodoPag.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbMetodoPag.Name = "cmbMetodoPag";
            cmbMetodoPag.Size = new Size(250, 60);
            cmbMetodoPag.StartIndex = 0;
            cmbMetodoPag.TabIndex = 8;
            // 
            // chkFoiPago
            // 
            chkFoiPago.AutoSize = true;
            chkFoiPago.Depth = 0;
            chkFoiPago.Location = new Point(20, 265);
            chkFoiPago.Margin = new Padding(0);
            chkFoiPago.MouseLocation = new Point(-1, -1);
            chkFoiPago.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            chkFoiPago.Name = "chkFoiPago";
            chkFoiPago.ReadOnly = false;
            chkFoiPago.Ripple = true;
            chkFoiPago.Size = new Size(150, 46);
            chkFoiPago.TabIndex = 9;
            chkFoiPago.Text = "Foi pago";
            chkFoiPago.UseAccentColor = false;
            chkFoiPago.UseVisualStyleBackColor = true;
            // 
            // CadastroPagamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Location = new Point(0, 0);
            Name = "CadastroPagamento";
            Text = "Cadastro de Pagamento";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudValorTotal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cmbAgendamento;
        private ReaLTaiizor.Controls.MaterialLabel lblResumo;
        private ReaLTaiizor.Controls.MaterialLabel lblValorTotal;
        private NumericUpDown nudValorTotal;
        private ReaLTaiizor.Controls.MaterialComboBox cmbMetodoPag;
        private ReaLTaiizor.Controls.MaterialCheckBox chkFoiPago;
    }
}
