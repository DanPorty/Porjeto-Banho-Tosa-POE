namespace BanhoTosaApp.Cadastros
{
    partial class CadastroAgendamento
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
            cmbPet = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbServico = new ReaLTaiizor.Controls.MaterialComboBox();
            lblData = new ReaLTaiizor.Controls.MaterialLabel();
            dtpData = new DateTimePicker();
            lblHora = new ReaLTaiizor.Controls.MaterialLabel();
            dtpHora = new DateTimePicker();
            cmbStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            cmbDesconto = new ReaLTaiizor.Controls.MaterialComboBox();
            lblPorcentagem = new ReaLTaiizor.Controls.MaterialLabel();
            nudPorcentagem = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPorcentagem).BeginInit();
            SuspendLayout();
            //
            // tabPageCadastro
            //
            tabPageCadastro.Controls.Add(nudPorcentagem);
            tabPageCadastro.Controls.Add(lblPorcentagem);
            tabPageCadastro.Controls.Add(cmbDesconto);
            tabPageCadastro.Controls.Add(cmbStatus);
            tabPageCadastro.Controls.Add(dtpHora);
            tabPageCadastro.Controls.Add(lblHora);
            tabPageCadastro.Controls.Add(dtpData);
            tabPageCadastro.Controls.Add(lblData);
            tabPageCadastro.Controls.Add(cmbServico);
            tabPageCadastro.Controls.Add(cmbPet);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Size = new Size(786, 418);
            tabPageCadastro.Controls.SetChildIndex(cmbPet, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbServico, 0);
            tabPageCadastro.Controls.SetChildIndex(lblData, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpData, 0);
            tabPageCadastro.Controls.SetChildIndex(lblHora, 0);
            tabPageCadastro.Controls.SetChildIndex(dtpHora, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbStatus, 0);
            tabPageCadastro.Controls.SetChildIndex(cmbDesconto, 0);
            tabPageCadastro.Controls.SetChildIndex(lblPorcentagem, 0);
            tabPageCadastro.Controls.SetChildIndex(nudPorcentagem, 0);
            //
            // tabControlCadastro
            //
            tabControlCadastro.Size = new Size(794, 451);
            //
            // cmbPet
            //
            cmbPet.AutoResize = false;
            cmbPet.BackColor = Color.FromArgb(255, 255, 255);
            cmbPet.Depth = 0;
            cmbPet.DrawMode = DrawMode.OwnerDrawVariable;
            cmbPet.DropDownHeight = 218;
            cmbPet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPet.DropDownWidth = 121;
            cmbPet.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbPet.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbPet.FormattingEnabled = true;
            cmbPet.Hint = "Pet";
            cmbPet.IntegralHeight = false;
            cmbPet.ItemHeight = 43;
            cmbPet.Location = new Point(20, 100);
            cmbPet.MaxDropDownItems = 4;
            cmbPet.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbPet.Name = "cmbPet";
            cmbPet.Size = new Size(250, 49);
            cmbPet.StartIndex = 0;
            cmbPet.TabIndex = 4;
            cmbPet.SelectedIndexChanged += cmbPet_SelectedIndexChanged;
            //
            // cmbServico
            //
            cmbServico.AutoResize = false;
            cmbServico.BackColor = Color.FromArgb(255, 255, 255);
            cmbServico.Depth = 0;
            cmbServico.DrawMode = DrawMode.OwnerDrawVariable;
            cmbServico.DropDownHeight = 218;
            cmbServico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServico.DropDownWidth = 121;
            cmbServico.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbServico.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbServico.FormattingEnabled = true;
            cmbServico.Hint = "Serviço";
            cmbServico.IntegralHeight = false;
            cmbServico.ItemHeight = 43;
            cmbServico.Location = new Point(290, 100);
            cmbServico.MaxDropDownItems = 4;
            cmbServico.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbServico.Name = "cmbServico";
            cmbServico.Size = new Size(250, 49);
            cmbServico.StartIndex = 0;
            cmbServico.TabIndex = 5;
            //
            // lblData
            //
            lblData.AutoSize = true;
            lblData.Depth = 0;
            lblData.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblData.Location = new Point(20, 165);
            lblData.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblData.Name = "lblData";
            lblData.Size = new Size(40, 19);
            lblData.TabIndex = 6;
            lblData.Text = "Data";
            //
            // dtpData
            //
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(20, 190);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(130, 27);
            dtpData.TabIndex = 7;
            //
            // lblHora
            //
            lblHora.AutoSize = true;
            lblHora.Depth = 0;
            lblHora.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblHora.Location = new Point(170, 165);
            lblHora.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(40, 19);
            lblHora.TabIndex = 8;
            lblHora.Text = "Hora";
            //
            // dtpHora
            //
            dtpHora.CustomFormat = "HH:mm";
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.Location = new Point(170, 190);
            dtpHora.Name = "dtpHora";
            dtpHora.ShowUpDown = true;
            dtpHora.Size = new Size(100, 27);
            dtpHora.TabIndex = 9;
            //
            // cmbStatus
            //
            cmbStatus.AutoResize = false;
            cmbStatus.BackColor = Color.FromArgb(255, 255, 255);
            cmbStatus.Depth = 0;
            cmbStatus.DrawMode = DrawMode.OwnerDrawVariable;
            cmbStatus.DropDownHeight = 218;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownWidth = 121;
            cmbStatus.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Hint = "Status";
            cmbStatus.IntegralHeight = false;
            cmbStatus.ItemHeight = 43;
            cmbStatus.Location = new Point(290, 170);
            cmbStatus.MaxDropDownItems = 4;
            cmbStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(250, 49);
            cmbStatus.StartIndex = 0;
            cmbStatus.TabIndex = 10;
            //
            // cmbDesconto
            //
            cmbDesconto.AutoResize = false;
            cmbDesconto.BackColor = Color.FromArgb(255, 255, 255);
            cmbDesconto.Depth = 0;
            cmbDesconto.Enabled = false;
            cmbDesconto.DrawMode = DrawMode.OwnerDrawVariable;
            cmbDesconto.DropDownHeight = 218;
            cmbDesconto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDesconto.DropDownWidth = 121;
            cmbDesconto.Font = new Font("Microsoft Sans Serif", 17.5F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbDesconto.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbDesconto.FormattingEnabled = true;
            cmbDesconto.Hint = "Desconto";
            cmbDesconto.IntegralHeight = false;
            cmbDesconto.ItemHeight = 43;
            cmbDesconto.Location = new Point(20, 240);
            cmbDesconto.MaxDropDownItems = 4;
            cmbDesconto.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cmbDesconto.Name = "cmbDesconto";
            cmbDesconto.Size = new Size(250, 49);
            cmbDesconto.StartIndex = 0;
            cmbDesconto.TabIndex = 11;
            //
            // lblPorcentagem
            //
            lblPorcentagem.AutoSize = true;
            lblPorcentagem.Depth = 0;
            lblPorcentagem.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPorcentagem.Location = new Point(290, 240);
            lblPorcentagem.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblPorcentagem.Name = "lblPorcentagem";
            lblPorcentagem.Size = new Size(120, 19);
            lblPorcentagem.TabIndex = 12;
            lblPorcentagem.Text = "Desconto (%)";
            //
            // nudPorcentagem
            //
            nudPorcentagem.DecimalPlaces = 2;
            nudPorcentagem.Enabled = false;
            nudPorcentagem.Location = new Point(290, 265);
            nudPorcentagem.Name = "nudPorcentagem";
            nudPorcentagem.Size = new Size(120, 27);
            nudPorcentagem.TabIndex = 13;
            //
            // CadastroAgendamento
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 533);
            Location = new Point(0, 0);
            Name = "CadastroAgendamento";
            Text = "Cadastro de Agendamento";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudPorcentagem).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cmbPet;
        private ReaLTaiizor.Controls.MaterialComboBox cmbServico;
        private ReaLTaiizor.Controls.MaterialLabel lblData;
        private DateTimePicker dtpData;
        private ReaLTaiizor.Controls.MaterialLabel lblHora;
        private DateTimePicker dtpHora;
        private ReaLTaiizor.Controls.MaterialComboBox cmbStatus;
        private ReaLTaiizor.Controls.MaterialComboBox cmbDesconto;
        private ReaLTaiizor.Controls.MaterialLabel lblPorcentagem;
        private NumericUpDown nudPorcentagem;
    }
}
