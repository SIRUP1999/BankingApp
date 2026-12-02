<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainMenuForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Private RootLayout As TableLayoutPanel
    Private SidebarLayout As TableLayoutPanel
    Private ContentLayout As TableLayoutPanel
    Private HeaderLayout As TableLayoutPanel
    Private IdentityLayout As TableLayoutPanel
    Private BalanceLayout As TableLayoutPanel
    Private ActivityLayout As TableLayoutPanel

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.RootLayout = New TableLayoutPanel()
        Me.SidebarLayout = New TableLayoutPanel()
        Me.ContentLayout = New TableLayoutPanel()
        Me.HeaderLayout = New TableLayoutPanel()
        Me.IdentityLayout = New TableLayoutPanel()
        Me.BalanceLayout = New TableLayoutPanel()
        Me.ActivityLayout = New TableLayoutPanel()
        Me.BrandLabel = New Label()
        Me.PageTitleLabel = New Label()
        Me.WelcomeLabel = New Label()
        Me.AccountNumberLabel = New Label()
        Me.AvatarPanel = New Panel()
        Me.ProfilePictureBox = New PictureBox()
        Me.InitialsLabel = New Label()
        Me.BalanceCard = New Panel()
        Me.BalanceTitleLabel = New Label()
        Me.BalanceLabel = New Label()
        Me.BalanceCaptionLabel = New Label()
        Me.BalanceButton = New Button()
        Me.ActivityCard = New Panel()
        Me.ActivityTitleLabel = New Label()
        Me.RecentTransactionsListBox = New ListBox()
        Me.ViewHistoryButton = New Button()
        Me.StatusLabel = New Label()
        Me.DashboardButton = New Button()
        Me.DepositButton = New Button()
        Me.WithdrawButton = New Button()
        Me.TransferButton = New Button()
        Me.HistoryButton = New Button()
        Me.ChangePinButton = New Button()
        Me.LogoutButton = New Button()
        Me.RootLayout.SuspendLayout()
        Me.SidebarLayout.SuspendLayout()
        Me.ContentLayout.SuspendLayout()
        Me.HeaderLayout.SuspendLayout()
        Me.IdentityLayout.SuspendLayout()
        Me.BalanceLayout.SuspendLayout()
        Me.ActivityLayout.SuspendLayout()
        Me.AvatarPanel.SuspendLayout()
        Me.BalanceCard.SuspendLayout()
        Me.ActivityCard.SuspendLayout()
        Me.SuspendLayout()

        Me.RootLayout.ColumnCount = 2
        Me.RootLayout.RowCount = 1
        Me.RootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 218.0!))
        Me.RootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.RootLayout.Dock = DockStyle.Fill
        Me.RootLayout.Controls.Add(Me.SidebarLayout, 0, 0)
        Me.RootLayout.Controls.Add(Me.ContentLayout, 1, 0)

        Me.SidebarLayout.BackColor = Color.FromArgb(25, 43, 67)
        Me.SidebarLayout.ColumnCount = 1
        Me.SidebarLayout.RowCount = 9
        Me.SidebarLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 82.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0!))
        Me.SidebarLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.SidebarLayout.Dock = DockStyle.Fill
        Me.SidebarLayout.Padding = New Padding(10, 14, 10, 12)
        Me.BrandLabel.AutoSize = True
        Me.BrandLabel.Dock = DockStyle.Fill
        Me.BrandLabel.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        Me.BrandLabel.ForeColor = Color.White
        Me.BrandLabel.Text = "NORTHSTAR" & Environment.NewLine & "BANKING DEMO"
        Me.BrandLabel.TextAlign = ContentAlignment.MiddleCenter
        Me.SidebarLayout.Controls.Add(Me.BrandLabel, 0, 0)
        Me.DashboardButton.Text = "Dashboard"
        Me.DashboardButton.Dock = DockStyle.Fill
        Me.DashboardButton.Margin = New Padding(2, 4, 2, 4)
        Me.DashboardButton.TextAlign = ContentAlignment.MiddleLeft
        Me.DashboardButton.Padding = New Padding(14, 0, 4, 0)
        Me.DashboardButton.FlatStyle = FlatStyle.Flat
        Me.DashboardButton.FlatAppearance.BorderSize = 0
        Me.DashboardButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.DashboardButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.DashboardButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.DashboardButton, 0, 1)
        Me.DepositButton.Text = "Deposit"
        Me.DepositButton.Dock = DockStyle.Fill
        Me.DepositButton.Margin = New Padding(2, 4, 2, 4)
        Me.DepositButton.TextAlign = ContentAlignment.MiddleLeft
        Me.DepositButton.Padding = New Padding(14, 0, 4, 0)
        Me.DepositButton.FlatStyle = FlatStyle.Flat
        Me.DepositButton.FlatAppearance.BorderSize = 0
        Me.DepositButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.DepositButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.DepositButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.DepositButton, 0, 2)
        Me.WithdrawButton.Text = "Withdraw"
        Me.WithdrawButton.Dock = DockStyle.Fill
        Me.WithdrawButton.Margin = New Padding(2, 4, 2, 4)
        Me.WithdrawButton.TextAlign = ContentAlignment.MiddleLeft
        Me.WithdrawButton.Padding = New Padding(14, 0, 4, 0)
        Me.WithdrawButton.FlatStyle = FlatStyle.Flat
        Me.WithdrawButton.FlatAppearance.BorderSize = 0
        Me.WithdrawButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.WithdrawButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.WithdrawButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.WithdrawButton, 0, 3)
        Me.TransferButton.Text = "Transfer"
        Me.TransferButton.Dock = DockStyle.Fill
        Me.TransferButton.Margin = New Padding(2, 4, 2, 4)
        Me.TransferButton.TextAlign = ContentAlignment.MiddleLeft
        Me.TransferButton.Padding = New Padding(14, 0, 4, 0)
        Me.TransferButton.FlatStyle = FlatStyle.Flat
        Me.TransferButton.FlatAppearance.BorderSize = 0
        Me.TransferButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.TransferButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.TransferButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.TransferButton, 0, 4)
        Me.HistoryButton.Text = "Transactions"
        Me.HistoryButton.Dock = DockStyle.Fill
        Me.HistoryButton.Margin = New Padding(2, 4, 2, 4)
        Me.HistoryButton.TextAlign = ContentAlignment.MiddleLeft
        Me.HistoryButton.Padding = New Padding(14, 0, 4, 0)
        Me.HistoryButton.FlatStyle = FlatStyle.Flat
        Me.HistoryButton.FlatAppearance.BorderSize = 0
        Me.HistoryButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.HistoryButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.HistoryButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.HistoryButton, 0, 5)
        Me.ChangePinButton.Text = "Change PIN"
        Me.ChangePinButton.Dock = DockStyle.Fill
        Me.ChangePinButton.Margin = New Padding(2, 4, 2, 4)
        Me.ChangePinButton.TextAlign = ContentAlignment.MiddleLeft
        Me.ChangePinButton.Padding = New Padding(14, 0, 4, 0)
        Me.ChangePinButton.FlatStyle = FlatStyle.Flat
        Me.ChangePinButton.FlatAppearance.BorderSize = 0
        Me.ChangePinButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.ChangePinButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.ChangePinButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.ChangePinButton, 0, 6)
        Me.LogoutButton.Text = "Log out"
        Me.LogoutButton.Dock = DockStyle.Fill
        Me.LogoutButton.Margin = New Padding(2, 4, 2, 4)
        Me.LogoutButton.TextAlign = ContentAlignment.MiddleLeft
        Me.LogoutButton.Padding = New Padding(14, 0, 4, 0)
        Me.LogoutButton.FlatStyle = FlatStyle.Flat
        Me.LogoutButton.FlatAppearance.BorderSize = 0
        Me.LogoutButton.BackColor = Color.FromArgb(25, 43, 67)
        Me.LogoutButton.ForeColor = Color.FromArgb(226, 235, 244)
        Me.LogoutButton.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.SidebarLayout.Controls.Add(Me.LogoutButton, 0, 7)

        Me.ContentLayout.BackColor = Color.FromArgb(243, 247, 251)
        Me.ContentLayout.ColumnCount = 1
        Me.ContentLayout.RowCount = 4
        Me.ContentLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.ContentLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 94.0!))
        Me.ContentLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 170.0!))
        Me.ContentLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.ContentLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0!))
        Me.ContentLayout.Dock = DockStyle.Fill
        Me.ContentLayout.Padding = New Padding(28, 16, 28, 14)

        Me.HeaderLayout.ColumnCount = 2
        Me.HeaderLayout.RowCount = 1
        Me.HeaderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 88.0!))
        Me.HeaderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.HeaderLayout.Dock = DockStyle.Fill
        Me.AvatarPanel.Size = New Size(72, 72)
        Me.AvatarPanel.BackColor = Color.FromArgb(22, 149, 135)
        Me.AvatarPanel.Margin = New Padding(0, 8, 12, 8)
        Me.AvatarPanel.Controls.Add(Me.ProfilePictureBox)
        Me.AvatarPanel.Controls.Add(Me.InitialsLabel)
        Me.ProfilePictureBox.Dock = DockStyle.Fill
        Me.ProfilePictureBox.SizeMode = PictureBoxSizeMode.Zoom
        Me.ProfilePictureBox.Visible = False
        Me.InitialsLabel.Dock = DockStyle.Fill
        Me.InitialsLabel.Font = New Font("Segoe UI", 20.0!, FontStyle.Bold)
        Me.InitialsLabel.ForeColor = Color.White
        Me.InitialsLabel.TextAlign = ContentAlignment.MiddleCenter
        Me.HeaderLayout.Controls.Add(Me.AvatarPanel, 0, 0)

        Me.IdentityLayout.ColumnCount = 1
        Me.IdentityLayout.RowCount = 3
        Me.IdentityLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.IdentityLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0!))
        Me.IdentityLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0!))
        Me.IdentityLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.IdentityLayout.Dock = DockStyle.Fill
        Me.PageTitleLabel.AutoSize = True
        Me.PageTitleLabel.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.PageTitleLabel.ForeColor = Color.FromArgb(22, 149, 135)
        Me.PageTitleLabel.Text = "YOUR DASHBOARD"
        Me.IdentityLayout.Controls.Add(Me.PageTitleLabel, 0, 0)
        Me.WelcomeLabel.AutoSize = True
        Me.WelcomeLabel.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        Me.WelcomeLabel.ForeColor = Color.FromArgb(25, 43, 67)
        Me.IdentityLayout.Controls.Add(Me.WelcomeLabel, 0, 1)
        Me.AccountNumberLabel.AutoSize = True
        Me.AccountNumberLabel.ForeColor = Color.FromArgb(91, 109, 130)
        Me.IdentityLayout.Controls.Add(Me.AccountNumberLabel, 0, 2)
        Me.HeaderLayout.Controls.Add(Me.IdentityLayout, 1, 0)
        Me.ContentLayout.Controls.Add(Me.HeaderLayout, 0, 0)

        Me.BalanceCard.BackColor = Color.White
        Me.BalanceCard.Dock = DockStyle.Fill
        Me.BalanceCard.Padding = New Padding(18, 12, 18, 12)
        Me.BalanceLayout.ColumnCount = 2
        Me.BalanceLayout.RowCount = 3
        Me.BalanceLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.BalanceLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0!))
        Me.BalanceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0!))
        Me.BalanceLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 70.0!))
        Me.BalanceLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.BalanceLayout.Dock = DockStyle.Fill
        Me.BalanceTitleLabel.AutoSize = True
        Me.BalanceTitleLabel.ForeColor = Color.FromArgb(91, 109, 130)
        Me.BalanceTitleLabel.Text = "AVAILABLE DEMO BALANCE"
        Me.BalanceLayout.Controls.Add(Me.BalanceTitleLabel, 0, 0)
        Me.BalanceLayout.SetColumnSpan(Me.BalanceTitleLabel, 2)
        Me.BalanceLabel.AutoSize = True
        Me.BalanceLabel.Dock = DockStyle.Fill
        Me.BalanceLabel.Font = New Font("Segoe UI", 27.0!, FontStyle.Bold)
        Me.BalanceLabel.ForeColor = Color.FromArgb(25, 43, 67)
        Me.BalanceLayout.Controls.Add(Me.BalanceLabel, 0, 1)
        Me.BalanceLayout.SetColumnSpan(Me.BalanceLabel, 2)
        Me.BalanceCaptionLabel.AutoSize = True
        Me.BalanceCaptionLabel.ForeColor = Color.FromArgb(91, 109, 130)
        Me.BalanceCaptionLabel.Text = "Classroom simulation only - not a real bank account"
        Me.BalanceLayout.Controls.Add(Me.BalanceCaptionLabel, 0, 2)
        Me.BalanceButton.Text = "View balance"
        Me.BalanceLayout.Controls.Add(Me.BalanceButton, 1, 2)
        Me.BalanceCard.Controls.Add(Me.BalanceLayout)
        Me.ContentLayout.Controls.Add(Me.BalanceCard, 0, 1)

        Me.ActivityCard.BackColor = Color.White
        Me.ActivityCard.Dock = DockStyle.Fill
        Me.ActivityCard.Padding = New Padding(18, 14, 18, 14)
        Me.ActivityLayout.ColumnCount = 1
        Me.ActivityLayout.RowCount = 3
        Me.ActivityLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.ActivityLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0!))
        Me.ActivityLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.ActivityLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.ActivityLayout.Dock = DockStyle.Fill
        Me.ActivityTitleLabel.AutoSize = True
        Me.ActivityTitleLabel.Font = New Font("Segoe UI", 13.0!, FontStyle.Bold)
        Me.ActivityTitleLabel.ForeColor = Color.FromArgb(25, 43, 67)
        Me.ActivityTitleLabel.Text = "Recent activity"
        Me.ActivityLayout.Controls.Add(Me.ActivityTitleLabel, 0, 0)
        Me.RecentTransactionsListBox.BorderStyle = BorderStyle.None
        Me.RecentTransactionsListBox.Dock = DockStyle.Fill
        Me.RecentTransactionsListBox.Font = New Font("Segoe UI", 10.0!)
        Me.RecentTransactionsListBox.HorizontalScrollbar = True
        Me.RecentTransactionsListBox.IntegralHeight = False
        Me.RecentTransactionsListBox.BackColor = Color.FromArgb(250, 252, 254)
        Me.ActivityLayout.Controls.Add(Me.RecentTransactionsListBox, 0, 1)
        Me.ViewHistoryButton.Text = "View full transaction history"
        Me.ViewHistoryButton.Anchor = AnchorStyles.Right
        Me.ActivityLayout.Controls.Add(Me.ViewHistoryButton, 0, 2)
        Me.ActivityCard.Controls.Add(Me.ActivityLayout)
        Me.ContentLayout.Controls.Add(Me.ActivityCard, 0, 2)

        Me.StatusLabel.AutoSize = True
        Me.StatusLabel.Dock = DockStyle.Fill
        Me.StatusLabel.ForeColor = Color.FromArgb(22, 149, 135)
        Me.ContentLayout.Controls.Add(Me.StatusLabel, 0, 3)

        Me.BalanceButton.AutoSize = True
        Me.BalanceButton.BackColor = Color.FromArgb(22, 149, 135)
        Me.BalanceButton.ForeColor = Color.White
        Me.BalanceButton.FlatStyle = FlatStyle.Flat
        Me.BalanceButton.FlatAppearance.BorderSize = 0
        Me.BalanceButton.Margin = New Padding(4)
        Me.BalanceButton.Padding = New Padding(12, 6, 12, 6)
        Me.ViewHistoryButton.AutoSize = True
        Me.ViewHistoryButton.BackColor = Color.FromArgb(22, 149, 135)
        Me.ViewHistoryButton.ForeColor = Color.White
        Me.ViewHistoryButton.FlatStyle = FlatStyle.Flat
        Me.ViewHistoryButton.FlatAppearance.BorderSize = 0
        Me.ViewHistoryButton.Margin = New Padding(4)
        Me.ViewHistoryButton.Padding = New Padding(12, 6, 12, 6)
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(243, 247, 251)
        Me.ClientSize = New Size(1040, 680)
        Me.MinimumSize = New Size(850, 580)
        Me.Controls.Add(Me.RootLayout)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterParent
        Me.Text = "Banking App - Dashboard"
        Me.RootLayout.ResumeLayout(False)
        Me.SidebarLayout.ResumeLayout(False)
        Me.ContentLayout.ResumeLayout(False)
        Me.ContentLayout.PerformLayout()
        Me.HeaderLayout.ResumeLayout(False)
        Me.IdentityLayout.ResumeLayout(False)
        Me.IdentityLayout.PerformLayout()
        Me.BalanceLayout.ResumeLayout(False)
        Me.BalanceLayout.PerformLayout()
        Me.ActivityLayout.ResumeLayout(False)
        Me.ActivityLayout.PerformLayout()
        Me.AvatarPanel.ResumeLayout(False)
        Me.BalanceCard.ResumeLayout(False)
        Me.ActivityCard.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents BrandLabel As Label
    Friend WithEvents PageTitleLabel As Label
    Friend WithEvents WelcomeLabel As Label
    Friend WithEvents AccountNumberLabel As Label
    Friend WithEvents AvatarPanel As Panel
    Friend WithEvents ProfilePictureBox As PictureBox
    Friend WithEvents InitialsLabel As Label
    Friend WithEvents BalanceCard As Panel
    Friend WithEvents BalanceTitleLabel As Label
    Friend WithEvents BalanceLabel As Label
    Friend WithEvents BalanceCaptionLabel As Label
    Friend WithEvents BalanceButton As Button
    Friend WithEvents ActivityCard As Panel
    Friend WithEvents ActivityTitleLabel As Label
    Friend WithEvents RecentTransactionsListBox As ListBox
    Friend WithEvents ViewHistoryButton As Button
    Friend WithEvents StatusLabel As Label
    Friend WithEvents DashboardButton As Button
    Friend WithEvents DepositButton As Button
    Friend WithEvents WithdrawButton As Button
    Friend WithEvents TransferButton As Button
    Friend WithEvents HistoryButton As Button
    Friend WithEvents ChangePinButton As Button
    Friend WithEvents LogoutButton As Button
End Class
