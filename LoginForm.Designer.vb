<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Private MainLayout As TableLayoutPanel
    Private ButtonFlow As FlowLayoutPanel

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TitleLabel = New Label()
        Me.AccountNumberLabel = New Label()
        Me.AccountNumberTextBox = New TextBox()
        Me.PinLabel = New Label()
        Me.PinTextBox = New TextBox()
        Me.LoginButton = New Button()
        Me.CreateAccountButton = New Button()
        Me.ExitButton = New Button()
        Me.StatusLabel = New Label()
        Me.DisclaimerLabel = New Label()
        Me.MainLayout = New TableLayoutPanel()
        Me.ButtonFlow = New FlowLayoutPanel()
        Me.MainLayout.SuspendLayout()
        Me.ButtonFlow.SuspendLayout()
        Me.SuspendLayout()

        Me.MainLayout.ColumnCount = 2
        Me.MainLayout.RowCount = 6
        Me.MainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0!))
        Me.MainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 60.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.MainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0!))
        Me.MainLayout.Dock = DockStyle.Fill
        Me.MainLayout.Padding = New Padding(24, 18, 24, 12)

        Me.TitleLabel.AutoSize = True
        Me.TitleLabel.Font = New Font("Segoe UI", 18.0!, FontStyle.Bold)
        Me.TitleLabel.Text = "Simple Banking App"
        Me.MainLayout.Controls.Add(Me.TitleLabel, 0, 0)
        Me.MainLayout.SetColumnSpan(Me.TitleLabel, 2)

        Me.AccountNumberLabel.Anchor = AnchorStyles.Left
        Me.AccountNumberLabel.AutoSize = True
        Me.AccountNumberLabel.Text = "Account number"
        Me.MainLayout.Controls.Add(Me.AccountNumberLabel, 0, 1)
        Me.AccountNumberTextBox.Dock = DockStyle.Fill
        Me.MainLayout.Controls.Add(Me.AccountNumberTextBox, 1, 1)

        Me.PinLabel.Anchor = AnchorStyles.Left
        Me.PinLabel.AutoSize = True
        Me.PinLabel.Text = "4-digit demo PIN"
        Me.MainLayout.Controls.Add(Me.PinLabel, 0, 2)
        Me.PinTextBox.Dock = DockStyle.Fill
        Me.PinTextBox.PasswordChar = "*"c
        Me.MainLayout.Controls.Add(Me.PinTextBox, 1, 2)

        Me.ButtonFlow.AutoSize = True
        Me.ButtonFlow.Dock = DockStyle.Fill
        Me.ButtonFlow.FlowDirection = FlowDirection.LeftToRight
        Me.ButtonFlow.Controls.Add(Me.LoginButton)
        Me.ButtonFlow.Controls.Add(Me.CreateAccountButton)
        Me.ButtonFlow.Controls.Add(Me.ExitButton)
        Me.LoginButton.Text = "Log in"
        Me.CreateAccountButton.Text = "Create account"
        Me.ExitButton.Text = "Exit"
        Me.LoginButton.AutoSize = True
        Me.CreateAccountButton.AutoSize = True
        Me.ExitButton.AutoSize = True
        Me.MainLayout.Controls.Add(Me.ButtonFlow, 0, 3)
        Me.MainLayout.SetColumnSpan(Me.ButtonFlow, 2)

        Me.StatusLabel.AutoSize = True
        Me.StatusLabel.ForeColor = Color.DarkGreen
        Me.MainLayout.Controls.Add(Me.StatusLabel, 0, 4)
        Me.MainLayout.SetColumnSpan(Me.StatusLabel, 2)
        Me.DisclaimerLabel.AutoSize = True
        Me.DisclaimerLabel.ForeColor = Color.DimGray
        Me.DisclaimerLabel.Text = "Educational local demo only - never use a real PIN."
        Me.MainLayout.Controls.Add(Me.DisclaimerLabel, 0, 5)
        Me.MainLayout.SetColumnSpan(Me.DisclaimerLabel, 2)

        Me.AcceptButton = Me.LoginButton
        Me.CancelButton = Me.ExitButton
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.ClientSize = New Size(520, 330)
        Me.MinimumSize = New Size(460, 300)
        Me.Controls.Add(Me.MainLayout)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Banking App - Login"
        Me.MainLayout.ResumeLayout(False)
        Me.MainLayout.PerformLayout()
        Me.ButtonFlow.ResumeLayout(False)
        Me.ButtonFlow.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents TitleLabel As Label
    Friend WithEvents AccountNumberLabel As Label
    Friend WithEvents AccountNumberTextBox As TextBox
    Friend WithEvents PinLabel As Label
    Friend WithEvents PinTextBox As TextBox
    Friend WithEvents LoginButton As Button
    Friend WithEvents CreateAccountButton As Button
    Friend WithEvents ExitButton As Button
    Friend WithEvents StatusLabel As Label
    Friend WithEvents DisclaimerLabel As Label
End Class
