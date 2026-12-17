<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPersonEditor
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
      pnlFooter = New Panel()
      btnDelete = New FlatButton()
      btnCancel = New FlatButton()
      btnSave = New FlatButton()
      pnlSide = New Panel()
      picPhoto = New PhotoBox()
      btnPhotoRemove = New FlatButton()
      lblSumName = New Label()
      lblSumInfo = New Label()
      pnlTabs = New Panel()
      btnTabDetails = New FlatButton()
      btnTabFamily = New FlatButton()
      btnTabNotes = New FlatButton()
      pnlDetails = New Panel()
      lblFirstName = New Label()
      txtFirstName = New TextBox()
      lblLastName = New Label()
      txtLastName = New TextBox()
      lblBirthName = New Label()
      txtBirthName = New TextBox()
      lblSex = New Label()
      btnSexUnknown = New FlatButton()
      btnSexMale = New FlatButton()
      btnSexFemale = New FlatButton()
      lblBirthHeader = New Label()
      lblBirthDate = New Label()
      txtBirthDate = New TextBox()
      btnBirthCalendar = New FlatButton()
      lblBirthPlace = New Label()
      txtBirthPlace = New TextBox()
      lblDeathHeader = New Label()
      lblDeathDate = New Label()
      txtDeathDate = New TextBox()
      btnDeathCalendar = New FlatButton()
      lblDeathPlace = New Label()
      txtDeathPlace = New TextBox()
      lblLinkHeader = New Label()
      cbTreeLink = New ComboBox()
      lblLinkHint = New Label()
      lblDateHint = New Label()
      pnlFamily = New Panel()
      lblParentsHeader = New Label()
      lblFatherCaption = New Label()
      lblFather = New Label()
      btnFatherPick = New FlatButton()
      btnFatherClear = New FlatButton()
      lblMotherCaption = New Label()
      lblMother = New Label()
      btnMotherPick = New FlatButton()
      btnMotherClear = New FlatButton()
      lblPartnersHeader = New Label()
      lvPartners = New ListView()
      colPartnerName = New ColumnHeader()
      colPartnerType = New ColumnHeader()
      btnPartnerAdd = New FlatButton()
      cbPartnerType = New ComboBox()
      btnPartnerRemove = New FlatButton()
      lblChildrenHeader = New Label()
      lvChildren = New ListView()
      colChildName = New ColumnHeader()
      colChildBorn = New ColumnHeader()
      btnChildAdd = New FlatButton()
      btnChildRemove = New FlatButton()
      lblChildHint = New Label()
      pnlNotes = New Panel()
      txtNotes = New TextBox()
      tip = New ToolTip(components)
      pnlFooter.SuspendLayout()
      pnlSide.SuspendLayout()
      pnlTabs.SuspendLayout()
      pnlDetails.SuspendLayout()
      pnlFamily.SuspendLayout()
      pnlNotes.SuspendLayout()
      SuspendLayout()
      '
      ' pnlFooter
      '
      pnlFooter.BackColor = Color.White
      pnlFooter.Controls.Add(btnDelete)
      pnlFooter.Controls.Add(btnCancel)
      pnlFooter.Controls.Add(btnSave)
      pnlFooter.Dock = DockStyle.Bottom
      pnlFooter.Location = New Point(0, 536)
      pnlFooter.Name = "pnlFooter"
      pnlFooter.Size = New Size(820, 64)
      pnlFooter.TabIndex = 4
      '
      ' btnDelete
      '
      btnDelete.Kind = FlatButtonKind.Danger
      btnDelete.Location = New Point(16, 16)
      btnDelete.Name = "btnDelete"
      btnDelete.Size = New Size(130, 32)
      btnDelete.TabIndex = 2
      btnDelete.Text = "Delete person"
      '
      ' btnCancel
      '
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(578, 16)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(110, 32)
      btnCancel.TabIndex = 1
      btnCancel.Text = "Cancel"
      '
      ' btnSave
      '
      btnSave.Kind = FlatButtonKind.Primary
      btnSave.Location = New Point(696, 16)
      btnSave.Name = "btnSave"
      btnSave.Size = New Size(110, 32)
      btnSave.TabIndex = 0
      btnSave.Text = "Save"
      '
      ' pnlSide
      '
      pnlSide.BackColor = Color.FromArgb(247, 248, 250)
      pnlSide.Controls.Add(picPhoto)
      pnlSide.Controls.Add(btnPhotoRemove)
      pnlSide.Controls.Add(lblSumName)
      pnlSide.Controls.Add(lblSumInfo)
      pnlSide.Dock = DockStyle.Left
      pnlSide.Location = New Point(0, 0)
      pnlSide.Name = "pnlSide"
      pnlSide.Size = New Size(232, 536)
      pnlSide.TabIndex = 3
      '
      ' picPhoto
      '
      picPhoto.Location = New Point(26, 24)
      picPhoto.Name = "picPhoto"
      picPhoto.Size = New Size(180, 220)
      picPhoto.TabIndex = 0
      '
      ' btnPhotoRemove
      '
      btnPhotoRemove.Kind = FlatButtonKind.Ghost
      btnPhotoRemove.Location = New Point(26, 250)
      btnPhotoRemove.Name = "btnPhotoRemove"
      btnPhotoRemove.Size = New Size(180, 30)
      btnPhotoRemove.TabIndex = 1
      btnPhotoRemove.Text = "Remove photo"
      '
      ' lblSumName
      '
      lblSumName.Font = New Font("Segoe UI Semibold", 13F)
      lblSumName.ForeColor = Color.FromArgb(30, 38, 52)
      lblSumName.Location = New Point(22, 290)
      lblSumName.Name = "lblSumName"
      lblSumName.UseMnemonic = False
      lblSumName.Size = New Size(190, 56)
      lblSumName.TabIndex = 2
      lblSumName.Text = "New person"
      lblSumName.TextAlign = ContentAlignment.TopCenter
      '
      ' lblSumInfo
      '
      lblSumInfo.ForeColor = Color.FromArgb(108, 117, 133)
      lblSumInfo.Location = New Point(22, 348)
      lblSumInfo.Name = "lblSumInfo"
      lblSumInfo.Size = New Size(190, 120)
      lblSumInfo.TabIndex = 3
      lblSumInfo.TextAlign = ContentAlignment.TopCenter
      '
      ' pnlTabs
      '
      pnlTabs.BackColor = Color.White
      pnlTabs.Controls.Add(btnTabDetails)
      pnlTabs.Controls.Add(btnTabFamily)
      pnlTabs.Controls.Add(btnTabNotes)
      pnlTabs.Dock = DockStyle.Top
      pnlTabs.Location = New Point(232, 0)
      pnlTabs.Name = "pnlTabs"
      pnlTabs.Size = New Size(588, 56)
      pnlTabs.TabIndex = 2
      '
      ' btnTabDetails
      '
      btnTabDetails.Kind = FlatButtonKind.Tab
      btnTabDetails.Location = New Point(16, 8)
      btnTabDetails.Name = "btnTabDetails"
      btnTabDetails.Size = New Size(120, 47)
      btnTabDetails.TabIndex = 0
      btnTabDetails.Text = "Details"
      '
      ' btnTabFamily
      '
      btnTabFamily.Kind = FlatButtonKind.Tab
      btnTabFamily.Location = New Point(140, 8)
      btnTabFamily.Name = "btnTabFamily"
      btnTabFamily.Size = New Size(120, 47)
      btnTabFamily.TabIndex = 1
      btnTabFamily.Text = "Family"
      '
      ' btnTabNotes
      '
      btnTabNotes.Kind = FlatButtonKind.Tab
      btnTabNotes.Location = New Point(264, 8)
      btnTabNotes.Name = "btnTabNotes"
      btnTabNotes.Size = New Size(120, 47)
      btnTabNotes.TabIndex = 2
      btnTabNotes.Text = "Notes"
      '
      ' pnlDetails
      '
      pnlDetails.BackColor = Color.White
      pnlDetails.Controls.Add(lblFirstName)
      pnlDetails.Controls.Add(txtFirstName)
      pnlDetails.Controls.Add(lblLastName)
      pnlDetails.Controls.Add(txtLastName)
      pnlDetails.Controls.Add(lblBirthName)
      pnlDetails.Controls.Add(txtBirthName)
      pnlDetails.Controls.Add(lblSex)
      pnlDetails.Controls.Add(btnSexUnknown)
      pnlDetails.Controls.Add(btnSexMale)
      pnlDetails.Controls.Add(btnSexFemale)
      pnlDetails.Controls.Add(lblBirthHeader)
      pnlDetails.Controls.Add(lblBirthDate)
      pnlDetails.Controls.Add(txtBirthDate)
      pnlDetails.Controls.Add(btnBirthCalendar)
      pnlDetails.Controls.Add(lblBirthPlace)
      pnlDetails.Controls.Add(txtBirthPlace)
      pnlDetails.Controls.Add(lblDeathHeader)
      pnlDetails.Controls.Add(lblDeathDate)
      pnlDetails.Controls.Add(txtDeathDate)
      pnlDetails.Controls.Add(btnDeathCalendar)
      pnlDetails.Controls.Add(lblDeathPlace)
      pnlDetails.Controls.Add(txtDeathPlace)
      pnlDetails.Controls.Add(lblLinkHeader)
      pnlDetails.Controls.Add(cbTreeLink)
      pnlDetails.Controls.Add(lblLinkHint)
      pnlDetails.Controls.Add(lblDateHint)
      pnlDetails.Dock = DockStyle.Fill
      pnlDetails.Location = New Point(232, 56)
      pnlDetails.Name = "pnlDetails"
      pnlDetails.Size = New Size(588, 480)
      pnlDetails.TabIndex = 0
      '
      ' lblFirstName
      '
      lblFirstName.AutoSize = True
      lblFirstName.ForeColor = Color.FromArgb(108, 117, 133)
      lblFirstName.Location = New Point(22, 14)
      lblFirstName.Name = "lblFirstName"
      lblFirstName.TabIndex = 0
      lblFirstName.Text = "First name"
      '
      ' txtFirstName
      '
      txtFirstName.Location = New Point(24, 34)
      txtFirstName.Name = "txtFirstName"
      txtFirstName.Size = New Size(262, 23)
      txtFirstName.TabIndex = 1
      '
      ' lblLastName
      '
      lblLastName.AutoSize = True
      lblLastName.ForeColor = Color.FromArgb(108, 117, 133)
      lblLastName.Location = New Point(302, 14)
      lblLastName.Name = "lblLastName"
      lblLastName.TabIndex = 2
      lblLastName.Text = "Last name"
      '
      ' txtLastName
      '
      txtLastName.Location = New Point(304, 34)
      txtLastName.Name = "txtLastName"
      txtLastName.Size = New Size(262, 23)
      txtLastName.TabIndex = 3
      '
      ' lblBirthName
      '
      lblBirthName.AutoSize = True
      lblBirthName.ForeColor = Color.FromArgb(108, 117, 133)
      lblBirthName.Location = New Point(22, 70)
      lblBirthName.Name = "lblBirthName"
      lblBirthName.TabIndex = 4
      lblBirthName.Text = "Birth name (e.g. maiden name)"
      '
      ' txtBirthName
      '
      txtBirthName.Location = New Point(24, 90)
      txtBirthName.Name = "txtBirthName"
      txtBirthName.Size = New Size(262, 23)
      txtBirthName.TabIndex = 5
      '
      ' lblSex
      '
      lblSex.AutoSize = True
      lblSex.ForeColor = Color.FromArgb(108, 117, 133)
      lblSex.Location = New Point(302, 70)
      lblSex.Name = "lblSex"
      lblSex.TabIndex = 6
      lblSex.Text = "Sex"
      '
      ' btnSexUnknown
      '
      btnSexUnknown.Kind = FlatButtonKind.Segment
      btnSexUnknown.Location = New Point(304, 88)
      btnSexUnknown.Name = "btnSexUnknown"
      btnSexUnknown.Size = New Size(84, 28)
      btnSexUnknown.TabIndex = 7
      btnSexUnknown.Text = "Not set"
      '
      ' btnSexMale
      '
      btnSexMale.Kind = FlatButtonKind.Segment
      btnSexMale.Location = New Point(393, 88)
      btnSexMale.Name = "btnSexMale"
      btnSexMale.Size = New Size(84, 28)
      btnSexMale.TabIndex = 8
      btnSexMale.Text = "Male"
      '
      ' btnSexFemale
      '
      btnSexFemale.Kind = FlatButtonKind.Segment
      btnSexFemale.Location = New Point(482, 88)
      btnSexFemale.Name = "btnSexFemale"
      btnSexFemale.Size = New Size(84, 28)
      btnSexFemale.TabIndex = 9
      btnSexFemale.Text = "Female"
      '
      ' lblBirthHeader
      '
      lblBirthHeader.AutoSize = True
      lblBirthHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblBirthHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblBirthHeader.Location = New Point(22, 136)
      lblBirthHeader.Name = "lblBirthHeader"
      lblBirthHeader.TabIndex = 10
      lblBirthHeader.Text = "BIRTH"
      '
      ' lblBirthDate
      '
      lblBirthDate.AutoSize = True
      lblBirthDate.ForeColor = Color.FromArgb(108, 117, 133)
      lblBirthDate.Location = New Point(22, 158)
      lblBirthDate.Name = "lblBirthDate"
      lblBirthDate.TabIndex = 11
      lblBirthDate.Text = "Date"
      '
      ' txtBirthDate
      '
      txtBirthDate.Location = New Point(24, 178)
      txtBirthDate.Name = "txtBirthDate"
      txtBirthDate.Size = New Size(226, 23)
      txtBirthDate.TabIndex = 12
      '
      ' btnBirthCalendar
      '
      btnBirthCalendar.Kind = FlatButtonKind.Ghost
      btnBirthCalendar.Location = New Point(254, 175)
      btnBirthCalendar.Name = "btnBirthCalendar"
      btnBirthCalendar.Size = New Size(32, 29)
      btnBirthCalendar.TabIndex = 13
      '
      ' lblBirthPlace
      '
      lblBirthPlace.AutoSize = True
      lblBirthPlace.ForeColor = Color.FromArgb(108, 117, 133)
      lblBirthPlace.Location = New Point(302, 158)
      lblBirthPlace.Name = "lblBirthPlace"
      lblBirthPlace.TabIndex = 14
      lblBirthPlace.Text = "Place"
      '
      ' txtBirthPlace
      '
      txtBirthPlace.Location = New Point(304, 178)
      txtBirthPlace.Name = "txtBirthPlace"
      txtBirthPlace.Size = New Size(262, 23)
      txtBirthPlace.TabIndex = 15
      '
      ' lblDeathHeader
      '
      lblDeathHeader.AutoSize = True
      lblDeathHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblDeathHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblDeathHeader.Location = New Point(22, 222)
      lblDeathHeader.Name = "lblDeathHeader"
      lblDeathHeader.TabIndex = 16
      lblDeathHeader.Text = "DEATH"
      '
      ' lblDeathDate
      '
      lblDeathDate.AutoSize = True
      lblDeathDate.ForeColor = Color.FromArgb(108, 117, 133)
      lblDeathDate.Location = New Point(22, 244)
      lblDeathDate.Name = "lblDeathDate"
      lblDeathDate.TabIndex = 17
      lblDeathDate.Text = "Date"
      '
      ' txtDeathDate
      '
      txtDeathDate.Location = New Point(24, 264)
      txtDeathDate.Name = "txtDeathDate"
      txtDeathDate.Size = New Size(226, 23)
      txtDeathDate.TabIndex = 18
      '
      ' btnDeathCalendar
      '
      btnDeathCalendar.Kind = FlatButtonKind.Ghost
      btnDeathCalendar.Location = New Point(254, 261)
      btnDeathCalendar.Name = "btnDeathCalendar"
      btnDeathCalendar.Size = New Size(32, 29)
      btnDeathCalendar.TabIndex = 19
      '
      ' lblDeathPlace
      '
      lblDeathPlace.AutoSize = True
      lblDeathPlace.ForeColor = Color.FromArgb(108, 117, 133)
      lblDeathPlace.Location = New Point(302, 244)
      lblDeathPlace.Name = "lblDeathPlace"
      lblDeathPlace.TabIndex = 20
      lblDeathPlace.Text = "Place"
      '
      ' txtDeathPlace
      '
      txtDeathPlace.Location = New Point(304, 264)
      txtDeathPlace.Name = "txtDeathPlace"
      txtDeathPlace.Size = New Size(262, 23)
      txtDeathPlace.TabIndex = 21
      '
      ' lblLinkHeader
      '
      lblLinkHeader.AutoSize = True
      lblLinkHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblLinkHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblLinkHeader.Location = New Point(22, 308)
      lblLinkHeader.Name = "lblLinkHeader"
      lblLinkHeader.TabIndex = 22
      lblLinkHeader.Text = "LINKED FAMILY TREE"
      '
      ' cbTreeLink
      '
      cbTreeLink.FormattingEnabled = True
      cbTreeLink.Location = New Point(24, 330)
      cbTreeLink.Name = "cbTreeLink"
      cbTreeLink.Size = New Size(542, 23)
      cbTreeLink.TabIndex = 23
      '
      ' lblLinkHint
      '
      lblLinkHint.ForeColor = Color.FromArgb(108, 117, 133)
      lblLinkHint.Location = New Point(22, 358)
      lblLinkHint.Name = "lblLinkHint"
      lblLinkHint.Size = New Size(544, 36)
      lblLinkHint.TabIndex = 24
      lblLinkHint.Text = "Optional: another family tree, e.g. a spouse's own family. The person's card then gets a blue + button that opens it."
      '
      ' lblDateHint
      '
      lblDateHint.ForeColor = Color.FromArgb(108, 117, 133)
      lblDateHint.Location = New Point(22, 420)
      lblDateHint.Name = "lblDateHint"
      lblDateHint.Size = New Size(544, 40)
      lblDateHint.TabIndex = 25
      lblDateHint.Text = "Dates are written as year-month-day, e.g. 1890-05-21 (any year works). Leave a date empty if it is unknown."
      '
      ' pnlFamily
      '
      pnlFamily.BackColor = Color.White
      pnlFamily.Controls.Add(lblParentsHeader)
      pnlFamily.Controls.Add(lblFatherCaption)
      pnlFamily.Controls.Add(lblFather)
      pnlFamily.Controls.Add(btnFatherPick)
      pnlFamily.Controls.Add(btnFatherClear)
      pnlFamily.Controls.Add(lblMotherCaption)
      pnlFamily.Controls.Add(lblMother)
      pnlFamily.Controls.Add(btnMotherPick)
      pnlFamily.Controls.Add(btnMotherClear)
      pnlFamily.Controls.Add(lblPartnersHeader)
      pnlFamily.Controls.Add(lvPartners)
      pnlFamily.Controls.Add(btnPartnerAdd)
      pnlFamily.Controls.Add(cbPartnerType)
      pnlFamily.Controls.Add(btnPartnerRemove)
      pnlFamily.Controls.Add(lblChildrenHeader)
      pnlFamily.Controls.Add(lvChildren)
      pnlFamily.Controls.Add(btnChildAdd)
      pnlFamily.Controls.Add(btnChildRemove)
      pnlFamily.Controls.Add(lblChildHint)
      pnlFamily.Dock = DockStyle.Fill
      pnlFamily.Location = New Point(232, 56)
      pnlFamily.Name = "pnlFamily"
      pnlFamily.Size = New Size(588, 480)
      pnlFamily.TabIndex = 1
      pnlFamily.Visible = False
      '
      ' lblParentsHeader
      '
      lblParentsHeader.AutoSize = True
      lblParentsHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblParentsHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblParentsHeader.Location = New Point(22, 14)
      lblParentsHeader.Name = "lblParentsHeader"
      lblParentsHeader.TabIndex = 0
      lblParentsHeader.Text = "PARENTS"
      '
      ' lblFatherCaption
      '
      lblFatherCaption.ForeColor = Color.FromArgb(108, 117, 133)
      lblFatherCaption.Location = New Point(22, 38)
      lblFatherCaption.Name = "lblFatherCaption"
      lblFatherCaption.Size = New Size(70, 32)
      lblFatherCaption.TabIndex = 1
      lblFatherCaption.Text = "Father"
      lblFatherCaption.TextAlign = ContentAlignment.MiddleLeft
      '
      ' lblFather
      '
      lblFather.AutoEllipsis = True
      lblFather.BackColor = Color.FromArgb(243, 245, 248)
      lblFather.Location = New Point(96, 38)
      lblFather.Name = "lblFather"
      lblFather.UseMnemonic = False
      lblFather.Padding = New Padding(8, 0, 0, 0)
      lblFather.Size = New Size(328, 32)
      lblFather.TabIndex = 2
      lblFather.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnFatherPick
      '
      btnFatherPick.Location = New Point(436, 38)
      btnFatherPick.Name = "btnFatherPick"
      btnFatherPick.Size = New Size(92, 32)
      btnFatherPick.TabIndex = 3
      btnFatherPick.Text = "Choose..."
      '
      ' btnFatherClear
      '
      btnFatherClear.Kind = FlatButtonKind.Ghost
      btnFatherClear.Location = New Point(534, 38)
      btnFatherClear.Name = "btnFatherClear"
      btnFatherClear.Size = New Size(32, 32)
      btnFatherClear.TabIndex = 4
      '
      ' lblMotherCaption
      '
      lblMotherCaption.ForeColor = Color.FromArgb(108, 117, 133)
      lblMotherCaption.Location = New Point(22, 76)
      lblMotherCaption.Name = "lblMotherCaption"
      lblMotherCaption.Size = New Size(70, 32)
      lblMotherCaption.TabIndex = 5
      lblMotherCaption.Text = "Mother"
      lblMotherCaption.TextAlign = ContentAlignment.MiddleLeft
      '
      ' lblMother
      '
      lblMother.AutoEllipsis = True
      lblMother.BackColor = Color.FromArgb(243, 245, 248)
      lblMother.Location = New Point(96, 76)
      lblMother.Name = "lblMother"
      lblMother.UseMnemonic = False
      lblMother.Padding = New Padding(8, 0, 0, 0)
      lblMother.Size = New Size(328, 32)
      lblMother.TabIndex = 6
      lblMother.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnMotherPick
      '
      btnMotherPick.Location = New Point(436, 76)
      btnMotherPick.Name = "btnMotherPick"
      btnMotherPick.Size = New Size(92, 32)
      btnMotherPick.TabIndex = 7
      btnMotherPick.Text = "Choose..."
      '
      ' btnMotherClear
      '
      btnMotherClear.Kind = FlatButtonKind.Ghost
      btnMotherClear.Location = New Point(534, 76)
      btnMotherClear.Name = "btnMotherClear"
      btnMotherClear.Size = New Size(32, 32)
      btnMotherClear.TabIndex = 8
      '
      ' lblPartnersHeader
      '
      lblPartnersHeader.AutoSize = True
      lblPartnersHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblPartnersHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblPartnersHeader.Location = New Point(22, 124)
      lblPartnersHeader.Name = "lblPartnersHeader"
      lblPartnersHeader.TabIndex = 9
      lblPartnersHeader.Text = "SPOUSES && PARTNERS"
      lblPartnersHeader.UseMnemonic = True
      '
      ' lvPartners
      '
      lvPartners.Columns.AddRange(New ColumnHeader() {colPartnerName, colPartnerType})
      lvPartners.FullRowSelect = True
      lvPartners.HeaderStyle = ColumnHeaderStyle.Nonclickable
      lvPartners.HideSelection = False
      lvPartners.Location = New Point(24, 146)
      lvPartners.MultiSelect = False
      lvPartners.Name = "lvPartners"
      lvPartners.Size = New Size(400, 112)
      lvPartners.TabIndex = 10
      lvPartners.UseCompatibleStateImageBehavior = False
      lvPartners.View = View.Details
      '
      ' colPartnerName
      '
      colPartnerName.Text = "Name"
      colPartnerName.Width = 240
      '
      ' colPartnerType
      '
      colPartnerType.Text = "Relation"
      colPartnerType.Width = 130
      '
      ' btnPartnerAdd
      '
      btnPartnerAdd.Location = New Point(436, 146)
      btnPartnerAdd.Name = "btnPartnerAdd"
      btnPartnerAdd.Size = New Size(130, 32)
      btnPartnerAdd.TabIndex = 11
      btnPartnerAdd.Text = "Add..."
      '
      ' cbPartnerType
      '
      cbPartnerType.DropDownStyle = ComboBoxStyle.DropDownList
      cbPartnerType.FormattingEnabled = True
      cbPartnerType.Location = New Point(436, 186)
      cbPartnerType.Name = "cbPartnerType"
      cbPartnerType.Size = New Size(130, 23)
      cbPartnerType.TabIndex = 12
      '
      ' btnPartnerRemove
      '
      btnPartnerRemove.Kind = FlatButtonKind.Ghost
      btnPartnerRemove.Location = New Point(436, 220)
      btnPartnerRemove.Name = "btnPartnerRemove"
      btnPartnerRemove.Size = New Size(130, 32)
      btnPartnerRemove.TabIndex = 13
      btnPartnerRemove.Text = "Remove"
      '
      ' lblChildrenHeader
      '
      lblChildrenHeader.AutoSize = True
      lblChildrenHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblChildrenHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblChildrenHeader.Location = New Point(22, 274)
      lblChildrenHeader.Name = "lblChildrenHeader"
      lblChildrenHeader.TabIndex = 14
      lblChildrenHeader.Text = "CHILDREN"
      '
      ' lvChildren
      '
      lvChildren.Columns.AddRange(New ColumnHeader() {colChildName, colChildBorn})
      lvChildren.FullRowSelect = True
      lvChildren.HeaderStyle = ColumnHeaderStyle.Nonclickable
      lvChildren.HideSelection = False
      lvChildren.Location = New Point(24, 296)
      lvChildren.MultiSelect = False
      lvChildren.Name = "lvChildren"
      lvChildren.Size = New Size(400, 164)
      lvChildren.TabIndex = 15
      lvChildren.UseCompatibleStateImageBehavior = False
      lvChildren.View = View.Details
      '
      ' colChildName
      '
      colChildName.Text = "Name"
      colChildName.Width = 240
      '
      ' colChildBorn
      '
      colChildBorn.Text = "Born"
      colChildBorn.Width = 130
      '
      ' btnChildAdd
      '
      btnChildAdd.Location = New Point(436, 296)
      btnChildAdd.Name = "btnChildAdd"
      btnChildAdd.Size = New Size(130, 32)
      btnChildAdd.TabIndex = 16
      btnChildAdd.Text = "Add..."
      '
      ' btnChildRemove
      '
      btnChildRemove.Kind = FlatButtonKind.Ghost
      btnChildRemove.Location = New Point(436, 334)
      btnChildRemove.Name = "btnChildRemove"
      btnChildRemove.Size = New Size(130, 32)
      btnChildRemove.TabIndex = 17
      btnChildRemove.Text = "Remove"
      '
      ' lblChildHint
      '
      lblChildHint.ForeColor = Color.FromArgb(108, 117, 133)
      lblChildHint.Location = New Point(434, 376)
      lblChildHint.Name = "lblChildHint"
      lblChildHint.Size = New Size(134, 84)
      lblChildHint.TabIndex = 18
      lblChildHint.Text = "Children are linked to this person as their father or mother, by sex."
      '
      ' pnlNotes
      '
      pnlNotes.BackColor = Color.White
      pnlNotes.Controls.Add(txtNotes)
      pnlNotes.Dock = DockStyle.Fill
      pnlNotes.Location = New Point(232, 56)
      pnlNotes.Name = "pnlNotes"
      pnlNotes.Size = New Size(588, 480)
      pnlNotes.TabIndex = 5
      pnlNotes.Visible = False
      '
      ' txtNotes
      '
      txtNotes.AcceptsReturn = True
      txtNotes.Font = New Font("Segoe UI", 10F)
      txtNotes.Location = New Point(24, 16)
      txtNotes.Multiline = True
      txtNotes.Name = "txtNotes"
      txtNotes.ScrollBars = ScrollBars.Vertical
      txtNotes.Size = New Size(542, 444)
      txtNotes.TabIndex = 0
      '
      ' frmPersonEditor
      '
      AcceptButton = btnSave
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.White
      CancelButton = btnCancel
      ClientSize = New Size(820, 600)
      Controls.Add(pnlDetails)
      Controls.Add(pnlFamily)
      Controls.Add(pnlNotes)
      Controls.Add(pnlTabs)
      Controls.Add(pnlSide)
      Controls.Add(pnlFooter)
      Font = New Font("Segoe UI", 9F)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmPersonEditor"
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterParent
      Text = "Person"
      pnlFooter.ResumeLayout(False)
      pnlSide.ResumeLayout(False)
      pnlTabs.ResumeLayout(False)
      pnlDetails.ResumeLayout(False)
      pnlDetails.PerformLayout()
      pnlFamily.ResumeLayout(False)
      pnlFamily.PerformLayout()
      pnlNotes.ResumeLayout(False)
      pnlNotes.PerformLayout()
      ResumeLayout(False)
   End Sub

   Friend WithEvents pnlFooter As Panel
   Friend WithEvents btnDelete As FlatButton
   Friend WithEvents btnCancel As FlatButton
   Friend WithEvents btnSave As FlatButton
   Friend WithEvents pnlSide As Panel
   Friend WithEvents picPhoto As PhotoBox
   Friend WithEvents btnPhotoRemove As FlatButton
   Friend WithEvents lblSumName As Label
   Friend WithEvents lblSumInfo As Label
   Friend WithEvents pnlTabs As Panel
   Friend WithEvents btnTabDetails As FlatButton
   Friend WithEvents btnTabFamily As FlatButton
   Friend WithEvents btnTabNotes As FlatButton
   Friend WithEvents pnlDetails As Panel
   Friend WithEvents lblFirstName As Label
   Friend WithEvents txtFirstName As TextBox
   Friend WithEvents lblLastName As Label
   Friend WithEvents txtLastName As TextBox
   Friend WithEvents lblBirthName As Label
   Friend WithEvents txtBirthName As TextBox
   Friend WithEvents lblSex As Label
   Friend WithEvents btnSexUnknown As FlatButton
   Friend WithEvents btnSexMale As FlatButton
   Friend WithEvents btnSexFemale As FlatButton
   Friend WithEvents lblBirthHeader As Label
   Friend WithEvents lblBirthDate As Label
   Friend WithEvents txtBirthDate As TextBox
   Friend WithEvents btnBirthCalendar As FlatButton
   Friend WithEvents lblBirthPlace As Label
   Friend WithEvents txtBirthPlace As TextBox
   Friend WithEvents lblDeathHeader As Label
   Friend WithEvents lblDeathDate As Label
   Friend WithEvents txtDeathDate As TextBox
   Friend WithEvents btnDeathCalendar As FlatButton
   Friend WithEvents lblDeathPlace As Label
   Friend WithEvents txtDeathPlace As TextBox
   Friend WithEvents lblLinkHeader As Label
   Friend WithEvents cbTreeLink As ComboBox
   Friend WithEvents lblLinkHint As Label
   Friend WithEvents lblDateHint As Label
   Friend WithEvents pnlFamily As Panel
   Friend WithEvents lblParentsHeader As Label
   Friend WithEvents lblFatherCaption As Label
   Friend WithEvents lblFather As Label
   Friend WithEvents btnFatherPick As FlatButton
   Friend WithEvents btnFatherClear As FlatButton
   Friend WithEvents lblMotherCaption As Label
   Friend WithEvents lblMother As Label
   Friend WithEvents btnMotherPick As FlatButton
   Friend WithEvents btnMotherClear As FlatButton
   Friend WithEvents lblPartnersHeader As Label
   Friend WithEvents lvPartners As ListView
   Friend WithEvents colPartnerName As ColumnHeader
   Friend WithEvents colPartnerType As ColumnHeader
   Friend WithEvents btnPartnerAdd As FlatButton
   Friend WithEvents cbPartnerType As ComboBox
   Friend WithEvents btnPartnerRemove As FlatButton
   Friend WithEvents lblChildrenHeader As Label
   Friend WithEvents lvChildren As ListView
   Friend WithEvents colChildName As ColumnHeader
   Friend WithEvents colChildBorn As ColumnHeader
   Friend WithEvents btnChildAdd As FlatButton
   Friend WithEvents btnChildRemove As FlatButton
   Friend WithEvents lblChildHint As Label
   Friend WithEvents pnlNotes As Panel
   Friend WithEvents txtNotes As TextBox
   Friend WithEvents tip As ToolTip
End Class
