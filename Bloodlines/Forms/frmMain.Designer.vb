<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()>
   Protected Overrides Sub Dispose(disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()>
   Private Sub InitializeComponent()
      components = New System.ComponentModel.Container()
      pnlSidebar = New Panel()
      pnlTreesArea = New Panel()
      lstTrees = New ListBox()
      lblTreesHeader = New Label()
      btnNewTree = New FlatButton()
      pnlNav = New Panel()
      lblViewHeader = New Label()
      btnNavTree = New FlatButton()
      btnNavMembers = New FlatButton()
      btnNavAdd = New FlatButton()
      lblToolsHeader = New Label()
      btnNavPrint = New FlatButton()
      btnNavExport = New FlatButton()
      btnNavSettings = New FlatButton()
      btnNavAbout = New FlatButton()
      pnlBrand = New Panel()
      lblAppName = New Label()
      lblAppVersion = New Label()
      pnlHeader = New Panel()
      lblTreeName = New Label()
      lblTreeInfo = New Label()
      pnlStatus = New Panel()
      lblStatus = New Label()
      pnlContent = New Panel()
      pnlWelcome = New Panel()
      lblWelcomeTitle = New Label()
      lblWelcomeText = New Label()
      btnWelcomeNew = New FlatButton()
      tip = New ToolTip(components)
      pnlSidebar.SuspendLayout()
      pnlTreesArea.SuspendLayout()
      pnlNav.SuspendLayout()
      pnlBrand.SuspendLayout()
      pnlHeader.SuspendLayout()
      pnlStatus.SuspendLayout()
      pnlContent.SuspendLayout()
      pnlWelcome.SuspendLayout()
      SuspendLayout()
      '
      ' pnlSidebar
      '
      pnlSidebar.BackColor = Color.FromArgb(24, 32, 46)
      pnlSidebar.Controls.Add(pnlTreesArea)
      pnlSidebar.Controls.Add(pnlNav)
      pnlSidebar.Controls.Add(pnlBrand)
      pnlSidebar.Dock = DockStyle.Left
      pnlSidebar.Location = New Point(0, 0)
      pnlSidebar.Name = "pnlSidebar"
      pnlSidebar.Size = New Size(248, 760)
      pnlSidebar.TabIndex = 0
      '
      ' pnlTreesArea
      '
      pnlTreesArea.Controls.Add(lstTrees)
      pnlTreesArea.Controls.Add(lblTreesHeader)
      pnlTreesArea.Controls.Add(btnNewTree)
      pnlTreesArea.Dock = DockStyle.Fill
      pnlTreesArea.Location = New Point(0, 72)
      pnlTreesArea.Name = "pnlTreesArea"
      pnlTreesArea.Size = New Size(248, 332)
      pnlTreesArea.TabIndex = 1
      '
      ' lstTrees
      '
      lstTrees.BackColor = Color.FromArgb(24, 32, 46)
      lstTrees.BorderStyle = BorderStyle.None
      lstTrees.Dock = DockStyle.Fill
      lstTrees.DrawMode = DrawMode.OwnerDrawFixed
      lstTrees.ForeColor = Color.FromArgb(214, 221, 232)
      lstTrees.IntegralHeight = False
      lstTrees.ItemHeight = 36
      lstTrees.Location = New Point(0, 32)
      lstTrees.Name = "lstTrees"
      lstTrees.Size = New Size(248, 260)
      lstTrees.TabIndex = 1
      '
      ' lblTreesHeader
      '
      lblTreesHeader.Dock = DockStyle.Top
      lblTreesHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblTreesHeader.ForeColor = Color.FromArgb(122, 136, 158)
      lblTreesHeader.Location = New Point(0, 0)
      lblTreesHeader.Name = "lblTreesHeader"
      lblTreesHeader.Padding = New Padding(16, 0, 0, 0)
      lblTreesHeader.Size = New Size(248, 32)
      lblTreesHeader.TabIndex = 0
      lblTreesHeader.Text = "FAMILY TREES"
      lblTreesHeader.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnNewTree
      '
      btnNewTree.Dock = DockStyle.Bottom
      btnNewTree.Kind = FlatButtonKind.Nav
      btnNewTree.Location = New Point(0, 292)
      btnNewTree.Name = "btnNewTree"
      btnNewTree.Size = New Size(248, 40)
      btnNewTree.TabIndex = 2
      btnNewTree.Text = "New family tree"
      '
      ' pnlNav
      '
      pnlNav.Controls.Add(lblViewHeader)
      pnlNav.Controls.Add(btnNavTree)
      pnlNav.Controls.Add(btnNavMembers)
      pnlNav.Controls.Add(btnNavAdd)
      pnlNav.Controls.Add(lblToolsHeader)
      pnlNav.Controls.Add(btnNavPrint)
      pnlNav.Controls.Add(btnNavExport)
      pnlNav.Controls.Add(btnNavSettings)
      pnlNav.Controls.Add(btnNavAbout)
      pnlNav.Dock = DockStyle.Bottom
      pnlNav.Location = New Point(0, 404)
      pnlNav.Name = "pnlNav"
      pnlNav.Size = New Size(248, 356)
      pnlNav.TabIndex = 2
      '
      ' lblViewHeader
      '
      lblViewHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblViewHeader.ForeColor = Color.FromArgb(122, 136, 158)
      lblViewHeader.Location = New Point(0, 0)
      lblViewHeader.Name = "lblViewHeader"
      lblViewHeader.Padding = New Padding(16, 0, 0, 0)
      lblViewHeader.Size = New Size(248, 32)
      lblViewHeader.TabIndex = 0
      lblViewHeader.Text = "VIEW"
      lblViewHeader.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnNavTree
      '
      btnNavTree.Kind = FlatButtonKind.Nav
      btnNavTree.Location = New Point(0, 32)
      btnNavTree.Name = "btnNavTree"
      btnNavTree.Size = New Size(248, 40)
      btnNavTree.TabIndex = 1
      btnNavTree.Text = "Family tree"
      '
      ' btnNavMembers
      '
      btnNavMembers.Kind = FlatButtonKind.Nav
      btnNavMembers.Location = New Point(0, 72)
      btnNavMembers.Name = "btnNavMembers"
      btnNavMembers.Size = New Size(248, 40)
      btnNavMembers.TabIndex = 2
      btnNavMembers.Text = "Members"
      '
      ' btnNavAdd
      '
      btnNavAdd.Kind = FlatButtonKind.Nav
      btnNavAdd.Location = New Point(0, 112)
      btnNavAdd.Name = "btnNavAdd"
      btnNavAdd.Size = New Size(248, 40)
      btnNavAdd.TabIndex = 3
      btnNavAdd.Text = "Add person"
      '
      ' lblToolsHeader
      '
      lblToolsHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblToolsHeader.ForeColor = Color.FromArgb(122, 136, 158)
      lblToolsHeader.Location = New Point(0, 152)
      lblToolsHeader.Name = "lblToolsHeader"
      lblToolsHeader.Padding = New Padding(16, 0, 0, 0)
      lblToolsHeader.Size = New Size(248, 32)
      lblToolsHeader.TabIndex = 4
      lblToolsHeader.Text = "TOOLS"
      lblToolsHeader.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnNavPrint
      '
      btnNavPrint.Kind = FlatButtonKind.Nav
      btnNavPrint.Location = New Point(0, 184)
      btnNavPrint.Name = "btnNavPrint"
      btnNavPrint.Size = New Size(248, 40)
      btnNavPrint.TabIndex = 5
      btnNavPrint.Text = "Print"
      '
      ' btnNavExport
      '
      btnNavExport.Kind = FlatButtonKind.Nav
      btnNavExport.Location = New Point(0, 224)
      btnNavExport.Name = "btnNavExport"
      btnNavExport.Size = New Size(248, 40)
      btnNavExport.TabIndex = 6
      btnNavExport.Text = "Export image"
      '
      ' btnNavSettings
      '
      btnNavSettings.Kind = FlatButtonKind.Nav
      btnNavSettings.Location = New Point(0, 264)
      btnNavSettings.Name = "btnNavSettings"
      btnNavSettings.Size = New Size(248, 40)
      btnNavSettings.TabIndex = 7
      btnNavSettings.Text = "Settings"
      '
      ' btnNavAbout
      '
      btnNavAbout.Kind = FlatButtonKind.Nav
      btnNavAbout.Location = New Point(0, 304)
      btnNavAbout.Name = "btnNavAbout"
      btnNavAbout.Size = New Size(248, 40)
      btnNavAbout.TabIndex = 8
      btnNavAbout.Text = "About"
      '
      ' pnlBrand
      '
      pnlBrand.Controls.Add(lblAppName)
      pnlBrand.Controls.Add(lblAppVersion)
      pnlBrand.Dock = DockStyle.Top
      pnlBrand.Location = New Point(0, 0)
      pnlBrand.Name = "pnlBrand"
      pnlBrand.Size = New Size(248, 72)
      pnlBrand.TabIndex = 0
      '
      ' lblAppName
      '
      lblAppName.AutoSize = True
      lblAppName.Font = New Font("Segoe UI Semibold", 17F)
      lblAppName.ForeColor = Color.White
      lblAppName.Location = New Point(14, 14)
      lblAppName.Name = "lblAppName"
      lblAppName.TabIndex = 0
      lblAppName.Text = "Bloodlines"
      '
      ' lblAppVersion
      '
      lblAppVersion.AutoSize = True
      lblAppVersion.Font = New Font("Segoe UI Semibold", 8.25F)
      lblAppVersion.ForeColor = Color.FromArgb(198, 52, 70)
      lblAppVersion.Location = New Point(150, 28)
      lblAppVersion.Name = "lblAppVersion"
      lblAppVersion.TabIndex = 1
      lblAppVersion.Text = "v2"
      '
      ' pnlHeader
      '
      pnlHeader.BackColor = Color.White
      pnlHeader.Controls.Add(lblTreeName)
      pnlHeader.Controls.Add(lblTreeInfo)
      pnlHeader.Dock = DockStyle.Top
      pnlHeader.Location = New Point(248, 0)
      pnlHeader.Name = "pnlHeader"
      pnlHeader.Size = New Size(952, 76)
      pnlHeader.TabIndex = 1
      '
      ' lblTreeName
      '
      lblTreeName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblTreeName.AutoEllipsis = True
      lblTreeName.Font = New Font("Segoe UI Semibold", 16F)
      lblTreeName.ForeColor = Color.FromArgb(30, 38, 52)
      lblTreeName.Location = New Point(22, 10)
      lblTreeName.Name = "lblTreeName"
      lblTreeName.UseMnemonic = False
      lblTreeName.Size = New Size(900, 34)
      lblTreeName.TabIndex = 0
      lblTreeName.Text = "Bloodlines"
      '
      ' lblTreeInfo
      '
      lblTreeInfo.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      lblTreeInfo.AutoEllipsis = True
      lblTreeInfo.ForeColor = Color.FromArgb(108, 117, 133)
      lblTreeInfo.Location = New Point(25, 46)
      lblTreeInfo.Name = "lblTreeInfo"
      lblTreeInfo.UseMnemonic = False
      lblTreeInfo.Size = New Size(900, 20)
      lblTreeInfo.TabIndex = 1
      '
      ' pnlStatus
      '
      pnlStatus.BackColor = Color.FromArgb(243, 245, 248)
      pnlStatus.Controls.Add(lblStatus)
      pnlStatus.Dock = DockStyle.Bottom
      pnlStatus.Location = New Point(248, 734)
      pnlStatus.Name = "pnlStatus"
      pnlStatus.Size = New Size(952, 26)
      pnlStatus.TabIndex = 2
      '
      ' lblStatus
      '
      lblStatus.AutoEllipsis = True
      lblStatus.Dock = DockStyle.Fill
      lblStatus.ForeColor = Color.FromArgb(108, 117, 133)
      lblStatus.Location = New Point(0, 0)
      lblStatus.Name = "lblStatus"
      lblStatus.UseMnemonic = False
      lblStatus.Padding = New Padding(12, 0, 0, 0)
      lblStatus.Size = New Size(952, 26)
      lblStatus.TabIndex = 0
      lblStatus.TextAlign = ContentAlignment.MiddleLeft
      '
      ' pnlContent
      '
      pnlContent.BackColor = Color.FromArgb(243, 245, 248)
      pnlContent.Controls.Add(pnlWelcome)
      pnlContent.Dock = DockStyle.Fill
      pnlContent.Location = New Point(248, 76)
      pnlContent.Name = "pnlContent"
      pnlContent.Size = New Size(952, 658)
      pnlContent.TabIndex = 3
      '
      ' pnlWelcome
      '
      pnlWelcome.Controls.Add(lblWelcomeTitle)
      pnlWelcome.Controls.Add(lblWelcomeText)
      pnlWelcome.Controls.Add(btnWelcomeNew)
      pnlWelcome.Dock = DockStyle.Fill
      pnlWelcome.Location = New Point(0, 0)
      pnlWelcome.Name = "pnlWelcome"
      pnlWelcome.Size = New Size(952, 658)
      pnlWelcome.TabIndex = 0
      '
      ' lblWelcomeTitle
      '
      lblWelcomeTitle.Font = New Font("Segoe UI Semibold", 18F)
      lblWelcomeTitle.ForeColor = Color.FromArgb(30, 38, 52)
      lblWelcomeTitle.Location = New Point(176, 220)
      lblWelcomeTitle.Name = "lblWelcomeTitle"
      lblWelcomeTitle.Size = New Size(600, 40)
      lblWelcomeTitle.TabIndex = 0
      lblWelcomeTitle.Text = "Welcome to Bloodlines"
      lblWelcomeTitle.TextAlign = ContentAlignment.MiddleCenter
      '
      ' lblWelcomeText
      '
      lblWelcomeText.Font = New Font("Segoe UI", 10F)
      lblWelcomeText.ForeColor = Color.FromArgb(108, 117, 133)
      lblWelcomeText.Location = New Point(176, 264)
      lblWelcomeText.Name = "lblWelcomeText"
      lblWelcomeText.Size = New Size(600, 48)
      lblWelcomeText.TabIndex = 1
      lblWelcomeText.Text = "Open a family tree from the list on the left, or create a new one."
      lblWelcomeText.TextAlign = ContentAlignment.MiddleCenter
      '
      ' btnWelcomeNew
      '
      btnWelcomeNew.Kind = FlatButtonKind.Primary
      btnWelcomeNew.Location = New Point(386, 324)
      btnWelcomeNew.Name = "btnWelcomeNew"
      btnWelcomeNew.Size = New Size(180, 38)
      btnWelcomeNew.TabIndex = 2
      btnWelcomeNew.Text = "Create a family tree"
      '
      ' frmMain
      '
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.FromArgb(243, 245, 248)
      ClientSize = New Size(1200, 760)
      Controls.Add(pnlContent)
      Controls.Add(pnlHeader)
      Controls.Add(pnlStatus)
      Controls.Add(pnlSidebar)
      Font = New Font("Segoe UI", 9F)
      KeyPreview = True
      MinimumSize = New Size(900, 640)
      Name = "frmMain"
      StartPosition = FormStartPosition.CenterScreen
      Text = "Bloodlines"
      WindowState = FormWindowState.Maximized
      pnlSidebar.ResumeLayout(False)
      pnlTreesArea.ResumeLayout(False)
      pnlNav.ResumeLayout(False)
      pnlBrand.ResumeLayout(False)
      pnlBrand.PerformLayout()
      pnlHeader.ResumeLayout(False)
      pnlStatus.ResumeLayout(False)
      pnlContent.ResumeLayout(False)
      pnlWelcome.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents pnlSidebar As Panel
   Friend WithEvents pnlTreesArea As Panel
   Friend WithEvents lstTrees As ListBox
   Friend WithEvents lblTreesHeader As Label
   Friend WithEvents btnNewTree As FlatButton
   Friend WithEvents pnlNav As Panel
   Friend WithEvents lblViewHeader As Label
   Friend WithEvents btnNavTree As FlatButton
   Friend WithEvents btnNavMembers As FlatButton
   Friend WithEvents btnNavAdd As FlatButton
   Friend WithEvents lblToolsHeader As Label
   Friend WithEvents btnNavPrint As FlatButton
   Friend WithEvents btnNavExport As FlatButton
   Friend WithEvents btnNavSettings As FlatButton
   Friend WithEvents btnNavAbout As FlatButton
   Friend WithEvents pnlBrand As Panel
   Friend WithEvents lblAppName As Label
   Friend WithEvents lblAppVersion As Label
   Friend WithEvents pnlHeader As Panel
   Friend WithEvents lblTreeName As Label
   Friend WithEvents lblTreeInfo As Label
   Friend WithEvents pnlStatus As Panel
   Friend WithEvents lblStatus As Label
   Friend WithEvents pnlContent As Panel
   Friend WithEvents pnlWelcome As Panel
   Friend WithEvents lblWelcomeTitle As Label
   Friend WithEvents lblWelcomeText As Label
   Friend WithEvents btnWelcomeNew As FlatButton
   Friend WithEvents tip As ToolTip
End Class
