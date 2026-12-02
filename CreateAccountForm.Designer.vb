<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CreateAccountForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Private MainLayout As TableLayoutPanel
    Private ButtonFlow As FlowLayoutPanel
    Private PhotoFlow As FlowLayoutPanel

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.NameLabel = New Label()
        Me.NameTextBox = New TextBox()
        Me.PinLabel = New Label()
        Me.PinTextBox = New TextBox()
        Me.ConfirmPinLabel = New Label()
        Me.ConfirmPinTextBox = New TextBox()
        Me.OpeningDepositLabel = New Label()
        Me.OpeningDepositTextBox = New TextBox()
        Me.CreateButton = New Button()
        Me.CancelFormButton = New Button()
        Me.NoteLabel = New Label()
        Me.MainLayout = New TableLayoutPanel()
        Me.ButtonFlow = New FlowLayoutPanel()
        Me.PhotoFlow = New FlowLayoutPanel()
        Me.PhotoLabel = New Label()
        Me.PhotoPreviewPictureBox = New PictureBox()
        Me.ChoosePhotoButton = New Button()
        Me.RemovePhotoButton = New Button()
        Me.MainLayout.SuspendLayout()
        Me.ButtonFlow.SuspendLayout()
        Me.PhotoFlow.SuspendLayout()
        Me.SuspendLayout()

        Me.MainLayout.ColumnCount = 2
        Me.MainLayout.RowCount = 7
        Me.MainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145.0!))
        Me.MainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 94.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.MainLayout.Dock = DockStyle.Fill
        Me.MainLayout.Padding = New Padding(24, 18, 24, 12)

        Me.NameLabel.AutoSize = True
        Me.NameLabel.Anchor = AnchorStyles.Left
        Me.NameLabel.Text = "Name"
        Me.NameTextBox.Dock = DockStyle.Fill
        Me.MainLayout.Controls.Add(Me.NameLabel, 0, 0)
        Me.MainLayout.Controls.Add(Me.NameTextBox, 1, 0)
        Me.PinLabel.AutoSize = True
        Me.PinLabel.Anchor = AnchorStyles.Left
        Me.PinLabel.Text = "4-digit PIN"
        Me.PinTextBox.Dock = DockStyle.Fill
        Me.PinTextBox.PasswordChar = "*"c
        Me.PinTextBox.MaxLength = 4
        Me.MainLayout.Controls.Add(Me.PinLabel, 0, 1)
        Me.MainLayout.Controls.Add(Me.PinTextBox, 1, 1)
        Me.ConfirmPinLabel.AutoSize = True
        Me.ConfirmPinLabel.Anchor = AnchorStyles.Left
        Me.ConfirmPinLabel.Text = "Confirm PIN"
        Me.ConfirmPinTextBox.Dock = DockStyle.Fill
        Me.ConfirmPinTextBox.PasswordChar = "*"c
        Me.ConfirmPinTextBox.MaxLength = 4
        Me.MainLayout.Controls.Add(Me.ConfirmPinLabel, 0, 2)
        Me.MainLayout.Controls.Add(Me.ConfirmPinTextBox, 1, 2)
        Me.OpeningDepositLabel.AutoSize = True
        Me.OpeningDepositLabel.Anchor = AnchorStyles.Left
        Me.OpeningDepositLabel.Text = "Opening deposit"
        Me.OpeningDepositTextBox.Dock = DockStyle.Fill
        Me.MainLayout.Controls.Add(Me.OpeningDepositLabel, 0, 3)
        Me.MainLayout.Controls.Add(Me.OpeningDepositTextBox, 1, 3)

        Me.PhotoLabel.AutoSize = True
        Me.PhotoLabel.Anchor = AnchorStyles.Left
        Me.PhotoLabel.Text = "Profile photo"
        Me.MainLayout.Controls.Add(Me.PhotoLabel, 0, 4)
        Me.PhotoFlow.AutoSize = True
        Me.PhotoFlow.Dock = DockStyle.Fill
        Me.PhotoFlow.WrapContents = False
        Me.PhotoFlow.Controls.Add(Me.PhotoPreviewPictureBox)
        Me.PhotoFlow.Controls.Add(Me.ChoosePhotoButton)
        Me.PhotoFlow.Controls.Add(Me.RemovePhotoButton)
        Me.PhotoPreviewPictureBox.Size = New Size(72, 72)
        Me.PhotoPreviewPictureBox.SizeMode = PictureBoxSizeMode.Zoom
        Me.PhotoPreviewPictureBox.BorderStyle = BorderStyle.FixedSingle
        Me.PhotoPreviewPictureBox.BackColor = Color.FromArgb(230, 238, 246)
        Me.ChoosePhotoButton.Text = "Choose photo"
        Me.ChoosePhotoButton.AutoSize = True
        Me.ChoosePhotoButton.Margin = New Padding(8, 20, 4, 4)
        Me.RemovePhotoButton.Text = "Remove"
        Me.RemovePhotoButton.AutoSize = True
        Me.RemovePhotoButton.Enabled = False
        Me.RemovePhotoButton.Margin = New Padding(4, 20, 4, 4)
        Me.MainLayout.Controls.Add(Me.PhotoFlow, 1, 4)

        Me.ButtonFlow.AutoSize = True
        Me.ButtonFlow.Dock = DockStyle.Fill
        Me.ButtonFlow.Controls.Add(Me.CreateButton)
        Me.ButtonFlow.Controls.Add(Me.CancelFormButton)
        Me.CreateButton.Text = "Create"
        Me.CancelFormButton.Text = "Cancel"
        Me.CreateButton.AutoSize = True
        Me.CancelFormButton.AutoSize = True
        Me.MainLayout.Controls.Add(Me.ButtonFlow, 0, 5)
        Me.MainLayout.SetColumnSpan(Me.ButtonFlow, 2)
        Me.NoteLabel.AutoSize = True
        Me.NoteLabel.ForeColor = Color.FromArgb(92, 108, 128)
        Me.NoteLabel.Text = "Local classroom demo. Do not use a real PIN or passport/ID scan."
        Me.MainLayout.Controls.Add(Me.NoteLabel, 0, 6)
        Me.MainLayout.SetColumnSpan(Me.NoteLabel, 2)

        Me.AcceptButton = Me.CreateButton
        Me.CancelButton = Me.CancelFormButton
        Me.BackColor = Color.FromArgb(243, 247, 251)
        Me.ForeColor = Color.FromArgb(32, 48, 69)
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.ClientSize = New Size(580, 440)
        Me.MinimumSize = New Size(500, 410)
        Me.Controls.Add(Me.MainLayout)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Create account"
        Me.CreateButton.BackColor = Color.FromArgb(22, 149, 135)
        Me.CreateButton.ForeColor = Color.White
        Me.CreateButton.FlatStyle = FlatStyle.Flat
        Me.CreateButton.FlatAppearance.BorderSize = 0
        Me.CancelFormButton.BackColor = Color.FromArgb(91, 109, 130)
        Me.CancelFormButton.ForeColor = Color.White
        Me.CancelFormButton.FlatStyle = FlatStyle.Flat
        Me.CancelFormButton.FlatAppearance.BorderSize = 0
        Me.ChoosePhotoButton.BackColor = Color.FromArgb(37, 79, 120)
        Me.ChoosePhotoButton.ForeColor = Color.White
        Me.ChoosePhotoButton.FlatStyle = FlatStyle.Flat
        Me.ChoosePhotoButton.FlatAppearance.BorderSize = 0
        Me.RemovePhotoButton.BackColor = Color.FromArgb(91, 109, 130)
        Me.RemovePhotoButton.ForeColor = Color.White
        Me.RemovePhotoButton.FlatStyle = FlatStyle.Flat
        Me.RemovePhotoButton.FlatAppearance.BorderSize = 0
        Me.MainLayout.BackColor = Me.BackColor
        Me.NameLabel.ForeColor = Color.FromArgb(32, 48, 69)
        Me.PinLabel.ForeColor = Me.NameLabel.ForeColor
        Me.ConfirmPinLabel.ForeColor = Me.NameLabel.ForeColor
        Me.OpeningDepositLabel.ForeColor = Me.NameLabel.ForeColor
        Me.PhotoLabel.ForeColor = Me.NameLabel.ForeColor
        Me.MainLayout.ResumeLayout(False)
        Me.MainLayout.PerformLayout()
        Me.ButtonFlow.ResumeLayout(False)
        Me.ButtonFlow.PerformLayout()
        Me.PhotoFlow.ResumeLayout(False)
        Me.PhotoFlow.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents NameLabel As Label
    Friend WithEvents NameTextBox As TextBox
    Friend WithEvents PinLabel As Label
    Friend WithEvents PinTextBox As TextBox
    Friend WithEvents ConfirmPinLabel As Label
    Friend WithEvents ConfirmPinTextBox As TextBox
    Friend WithEvents OpeningDepositLabel As Label
    Friend WithEvents OpeningDepositTextBox As TextBox
    Friend WithEvents CreateButton As Button
    Friend WithEvents CancelFormButton As Button
    Friend WithEvents NoteLabel As Label
    Friend WithEvents PhotoLabel As Label
    Friend WithEvents PhotoPreviewPictureBox As PictureBox
    Friend WithEvents ChoosePhotoButton As Button
    Friend WithEvents RemovePhotoButton As Button
End Class
