'--------------------------------------------------------------------------------------------------
' Bloodlines v2: frmPersonEditor.vb: add or edit one person
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------
' The new way to add/edit people (v1 had one form that browsed everyone with Prev/Next and
' saved on every move):
'   - one person per editor, opened from the chart, the Members list or "Add person"
'   - three tabs: Details, Family, Notes; a live summary card with the photo on the left
'   - family is edited by role (Father, Mother, Spouses & partners, Children) and relatives are
'     picked from a searchable list, or created on the spot with "New person..."
'   - nothing is written until Save; Cancel (or Esc) discards, asking first if anything changed
'   - dates are typed (any year, e.g. 1650-03-01) or picked from a calendar
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel
Imports System.IO
Imports RelationType = Bloodlines.Relationship.RelationType

Public Class frmPersonEditor

   Private ReadOnly _tree As FamilyTree
   Private _person As Person                            ' Nothing until a new person is saved

   ' --- draft: what is on screen, applied to the tree only on Save ---
   Private _sex As Person.SexType?
   Private _fatherId As Integer?
   Private _motherId As Integer?
   Private ReadOnly _partners As New List(Of Relationship)     ' copies: RelativeID + Type
   Private ReadOnly _children As New List(Of Integer)
   Private ReadOnly _originalChildren As New List(Of Integer)

   Private _photo As Image                              ' shown in picPhoto (owned here)
   Private _pendingPhotoFile As String                  ' chosen, saved on Save
   Private _removePhoto As Boolean                      ' "Remove photo", applied on Save

   Private _dirty As Boolean
   Private _loading As Boolean = True

   ' The saved person (the new one, after Save), or Nothing.
   <Browsable(False)>
   Public ReadOnly Property Person As Person
      Get
         Return _person
      End Get
   End Property

   ' True when the person was deleted from the editor (DialogResult is OK then too).
   <Browsable(False)>
   Public ReadOnly Property Deleted As Boolean

   ' Required by the designer.
   Public Sub New()
      InitializeComponent()
   End Sub

   ' Edit `person` of `tree`, or add a new person when `person` is Nothing.
   Public Sub New(tree As FamilyTree, person As Person)
      Me.New()
      _tree = tree
      _person = person
      If person Is Nothing Then Return

      txtFirstName.Text = person.FirstName
      txtLastName.Text = person.LastName
      txtBirthName.Text = person.BirthName
      _sex = person.Sex
      txtBirthDate.Text = FormatDate(person.BirthDate)
      txtBirthPlace.Text = person.BirthPlace
      txtDeathDate.Text = FormatDate(person.DeathDate)
      txtDeathPlace.Text = person.DeathPlace
      cbTreeLink.Text = person.TreeLink
      txtNotes.Text = person.Notes

      _fatherId = person.ParentID(RelationType.Father)
      _motherId = person.ParentID(RelationType.Mother)
      For Each r As Relationship In person.Relationships.Where(Function(x) Relationship.IsCouple(x.Type))
         If _partners.Any(Function(x) x.RelativeID = r.RelativeID) Then Continue For   ' one relation per couple
         _partners.Add(New Relationship With {.RelativeID = r.RelativeID, .Type = r.Type})
      Next
      _originalChildren.AddRange(tree.GetChildren(person.ID).OrderBy(Function(c) c.BirthDate).ThenBy(Function(c) c.ID).Select(Function(c) c.ID))
      _children.AddRange(_originalChildren)
   End Sub

   ' ------------------------------------------------------------ presets ---
   ' Used before ShowDialog, when a new person is added as someone's relative.

   Public Sub PresetSex(sex As Person.SexType)
      _sex = sex
   End Sub

   Public Sub PresetLastName(lastName As String)
      If txtLastName.Text.Trim().Length = 0 Then txtLastName.Text = If(lastName, "").Trim()
   End Sub

   ' Sets `parent` as this person's father or mother (by the parent's sex).
   Public Sub PresetParent(parent As Person)
      If Not parent.Sex.HasValue Then Return
      If parent.Sex.Value = Person.SexType.Male Then _fatherId = parent.ID Else _motherId = parent.ID
   End Sub

   ' Adds `child` to this person's children (linked as Father/Mother by this person's sex on Save).
   Public Sub PresetChild(child As Person)
      If Not _children.Contains(child.ID) Then _children.Add(child.ID)
   End Sub

   Public Sub PresetPartner(partner As Person, type As RelationType)
      _partners.RemoveAll(Function(x) x.RelativeID = partner.ID)
      _partners.Add(New Relationship With {.RelativeID = partner.ID, .Type = type})
   End Sub

   ' --------------------------------------------------------------- load ---

   Private Sub frmPersonEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
      Text = If(_person Is Nothing, "Add person", "Edit person") & If(_tree Is Nothing, "", "  ·  " & _tree.Name)

      btnTabDetails.Glyph = GlyphContact
      btnTabFamily.Glyph = GlyphPeople
      btnTabNotes.Glyph = GlyphEdit
      btnDelete.Glyph = GlyphDelete
      btnPhotoRemove.Glyph = GlyphDelete
      btnBirthCalendar.Glyph = GlyphCalendar
      btnDeathCalendar.Glyph = GlyphCalendar
      btnFatherClear.Glyph = GlyphClose
      btnMotherClear.Glyph = GlyphClose
      btnPartnerAdd.Glyph = GlyphAdd
      btnChildAdd.Glyph = GlyphAdd
      btnPartnerRemove.Glyph = GlyphDelete
      btnChildRemove.Glyph = GlyphDelete
      tip.SetToolTip(btnBirthCalendar, "Pick a date")
      tip.SetToolTip(btnDeathCalendar, "Pick a date")
      tip.SetToolTip(btnFatherClear, "No father")
      tip.SetToolTip(btnMotherClear, "No mother")
      tip.SetToolTip(cbPartnerType, "Relation to the selected spouse or partner")

      SetPlaceholder(txtFirstName, "First name")
      SetPlaceholder(txtLastName, "Last name")
      SetPlaceholder(txtBirthName, "Birth name")
      SetPlaceholder(txtBirthDate, "yyyy-mm-dd")
      SetPlaceholder(txtDeathDate, "yyyy-mm-dd")
      SetPlaceholder(txtBirthPlace, "City, country")
      SetPlaceholder(txtDeathPlace, "City, country")

      ' linked tree: every other tree in the Trees folder (free text is allowed too)
      Dim link As String = cbTreeLink.Text
      cbTreeLink.Items.Clear()
      For Each name As String In FamilyTree.ListTrees()
         If Not IsOwnTree(name) Then cbTreeLink.Items.Add(name)
      Next
      cbTreeLink.Text = link

      cbPartnerType.Items.AddRange(New Object() {RelationType.Spouse, RelationType.Divorced, RelationType.Partner})

      btnDelete.Visible = _person IsNot Nothing
      SetPhoto(If(_person Is Nothing, Nothing, LoadPhoto(_tree.FindPhoto(_person.ID), 600)))

      ' any edit marks the draft as changed (asked about on Cancel)
      For Each tb As TextBox In {txtFirstName, txtLastName, txtBirthName, txtBirthDate, txtBirthPlace, txtDeathDate, txtDeathPlace, txtNotes}
         AddHandler tb.TextChanged, AddressOf AnyTextChanged
      Next
      AddHandler cbTreeLink.TextChanged, AddressOf AnyTextChanged

      RefreshSex()
      RefreshFamily()
      RefreshSummary()
      UpdateTreeLinkState()
      ShowTab(btnTabDetails)
      _loading = False
      ActiveControl = txtFirstName
   End Sub

   Private Sub frmPersonEditor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
      If DialogResult = DialogResult.OK OrElse Not _dirty Then Return
      Dim answer As DialogResult = MessageBox.Show(Me, "Discard the changes to this person?", Text,
                                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
      If answer <> DialogResult.Yes Then e.Cancel = True
   End Sub

   Private Sub frmPersonEditor_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      picPhoto.Image = Nothing
      _photo?.Dispose()
      _photo = Nothing
   End Sub

   Private Sub AnyTextChanged(sender As Object, e As EventArgs)
      MarkDirty()
      If sender Is txtFirstName OrElse sender Is txtLastName OrElse sender Is txtBirthDate OrElse sender Is txtDeathDate Then RefreshSummary()
   End Sub

   Private Sub MarkDirty()
      If Not _loading Then _dirty = True
   End Sub

   ' --------------------------------------------------------------- tabs ---

   Private Sub ShowTab(tab As FlatButton)
      btnTabDetails.Selected = tab Is btnTabDetails
      btnTabFamily.Selected = tab Is btnTabFamily
      btnTabNotes.Selected = tab Is btnTabNotes
      pnlDetails.Visible = tab Is btnTabDetails
      pnlFamily.Visible = tab Is btnTabFamily
      pnlNotes.Visible = tab Is btnTabNotes
   End Sub

   Private Sub btnTab_Click(sender As Object, e As EventArgs) Handles btnTabDetails.Click, btnTabFamily.Click, btnTabNotes.Click
      ShowTab(DirectCast(sender, FlatButton))
      If sender Is btnTabNotes Then txtNotes.Focus()
   End Sub

   ' Bottom border under the tab strip.
   Private Sub pnlTabs_Paint(sender As Object, e As PaintEventArgs) Handles pnlTabs.Paint
      Using p As New Pen(Theme.Border)
         e.Graphics.DrawLine(p, 0, pnlTabs.Height - 1, pnlTabs.Width, pnlTabs.Height - 1)
      End Using
   End Sub

   Private Sub pnlFooter_Paint(sender As Object, e As PaintEventArgs) Handles pnlFooter.Paint
      Using p As New Pen(Theme.Border)
         e.Graphics.DrawLine(p, 0, 0, pnlFooter.Width, 0)
      End Using
   End Sub

   ' ------------------------------------------------------------ summary ---

   Private Sub RefreshSummary()
      Dim name As String = $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}".Trim()
      lblSumName.Text = If(name.Length > 0, name, If(_person Is Nothing, "New person", "#" & _person.ID))

      Dim lines As New List(Of String)
      Dim idText As String = If(_person Is Nothing, "New", "ID " & _person.ID)
      lines.Add(idText & "  ·  " & If(_sex.HasValue, _sex.Value.ToString(), "Sex not set"))
      Dim born, died As Date?
      If TryParseDate(txtBirthDate.Text, born) AndAlso born.HasValue Then lines.Add("Born " & FormatDate(born))
      If TryParseDate(txtDeathDate.Text, died) AndAlso died.HasValue Then lines.Add("Died " & FormatDate(died))
      If born.HasValue Then
         Dim until As Date = If(died, Date.Today)
         Dim age As Integer = until.Year - born.Value.Year
         If until < born.Value.AddYears(age) Then age -= 1
         If age >= 0 AndAlso age < 150 Then lines.Add(If(died.HasValue, "Lived " & age & " years", "Age " & age))
      End If
      lblSumInfo.Text = String.Join(Environment.NewLine, lines)
      picPhoto.AccentColor = SexColor(_sex)
   End Sub

   ' ---------------------------------------------------------------- sex ---

   Private Sub RefreshSex()
      btnSexUnknown.Selected = Not _sex.HasValue
      btnSexMale.Selected = _sex.HasValue AndAlso _sex.Value = Person.SexType.Male
      btnSexFemale.Selected = _sex.HasValue AndAlso _sex.Value = Person.SexType.Female
   End Sub

   Private Sub btnSex_Click(sender As Object, e As EventArgs) Handles btnSexUnknown.Click, btnSexMale.Click, btnSexFemale.Click
      If sender Is btnSexMale Then
         _sex = Person.SexType.Male
      ElseIf sender Is btnSexFemale Then
         _sex = Person.SexType.Female
      Else
         _sex = Nothing
      End If
      MarkDirty()
      RefreshSex()
      RefreshSummary()
   End Sub

   ' -------------------------------------------------------------- dates ---

   ' A valid date is reformatted to yyyy-MM-dd; an invalid one is tinted red (Save explains).
   Private Sub DateBox_Leave(sender As Object, e As EventArgs) Handles txtBirthDate.Leave, txtDeathDate.Leave
      Dim tb As TextBox = DirectCast(sender, TextBox)
      Dim d As Date?
      If TryParseDate(tb.Text, d) Then
         Dim formatted As String = FormatDate(d)
         If tb.Text <> formatted Then tb.Text = formatted
         tb.BackColor = SystemColors.Window
      Else
         tb.BackColor = Theme.ErrorFill
      End If
   End Sub

   Private Sub btnBirthCalendar_Click(sender As Object, e As EventArgs) Handles btnBirthCalendar.Click
      ShowCalendar(txtBirthDate, btnBirthCalendar)
   End Sub

   Private Sub btnDeathCalendar_Click(sender As Object, e As EventArgs) Handles btnDeathCalendar.Click
      ShowCalendar(txtDeathDate, btnDeathCalendar)
   End Sub

   ' A drop-down calendar under `anchor`; picking a day writes it into `target`.
   ' (The calendar itself only goes back to 1753; older dates are typed.)
   Private Sub ShowCalendar(target As TextBox, anchor As Control)
      Dim cal As New MonthCalendar With {.MaxSelectionCount = 1, .ShowToday = True}
      Dim current As Date?
      If TryParseDate(target.Text, current) AndAlso current.HasValue AndAlso
         current.Value >= cal.MinDate AndAlso current.Value <= cal.MaxDate Then
         cal.SetDate(current.Value)
      End If

      Dim host As New ToolStripControlHost(cal) With {.Margin = Padding.Empty, .Padding = Padding.Empty, .AutoSize = False, .Size = cal.Size}
      Dim drop As New ToolStripDropDown With {.Padding = Padding.Empty}
      drop.Items.Add(host)
      AddHandler cal.DateSelected, Sub(s As Object, ev As DateRangeEventArgs)
                                      target.Text = FormatDate(ev.Start)
                                      target.BackColor = SystemColors.Window
                                      drop.Close()
                                   End Sub
      ' dispose after the drop-down has finished closing, not from inside its own event
      AddHandler drop.Closed, Sub(s As Object, ev As ToolStripDropDownClosedEventArgs) BeginInvoke(New Action(AddressOf drop.Dispose))
      drop.Show(anchor, New Point(anchor.Width - cal.Width, anchor.Height))
   End Sub

   ' -------------------------------------------------------- linked tree ---

   Private Function IsOwnTree(link As String) As Boolean
      Return link IsNot Nothing AndAlso _tree IsNot Nothing AndAlso String.Equals(link, _tree.Name, StringComparison.OrdinalIgnoreCase)
   End Function

   ' Tree links are stored as the bare tree name: "Remus Rigo", not "Remus Rigo.json" or a path.
   ' Only ".json" is stripped (GetFileNameWithoutExtension would also chop "J. Smith" to "J").
   Private Shared Function NormalizeTreeLink(text As String) As String
      Dim link As String = If(text, "").Trim()
      If link.Length = 0 Then Return Nothing
      link = Path.GetFileName(link)
      If link.EndsWith(".json", StringComparison.OrdinalIgnoreCase) Then link = link.Substring(0, link.Length - 5).TrimEnd()
      Return If(link.Length = 0, Nothing, link)
   End Function

   Private Sub cbTreeLink_Leave(sender As Object, e As EventArgs) Handles cbTreeLink.Leave
      Dim link As String = NormalizeTreeLink(cbTreeLink.Text)
      If IsOwnTree(link) Then
         MessageBox.Show(Me, $"'{link}' is the tree that's already open, so it can't be used as a link.",
                         "Linked family tree", MessageBoxButtons.OK, MessageBoxIcon.Information)
         link = Nothing
      End If
      If cbTreeLink.Text <> If(link, "") Then cbTreeLink.Text = If(link, "")
      UpdateTreeLinkState()
   End Sub

   Private Sub cbTreeLink_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTreeLink.SelectedIndexChanged
      UpdateTreeLinkState()
   End Sub

   ' Red text = no tree file with that name in the Trees folder (typo, or not created yet).
   Private Sub UpdateTreeLinkState()
      Dim link As String = NormalizeTreeLink(cbTreeLink.Text)
      Dim missing As Boolean = link IsNot Nothing AndAlso Not File.Exists(FamilyTree.PathFor(link))
      cbTreeLink.ForeColor = If(missing, Theme.Danger, SystemColors.WindowText)
      tip.SetToolTip(cbTreeLink, If(missing, $"There is no tree named '{link}' in the Trees folder yet.", ""))
   End Sub

   ' -------------------------------------------------------------- photo ---

   Private Sub SetPhoto(img As Image)
      Dim old As Image = _photo
      _photo = img
      picPhoto.Image = img
      old?.Dispose()
      btnPhotoRemove.Visible = img IsNot Nothing
   End Sub

   Private Sub picPhoto_Click(sender As Object, e As EventArgs) Handles picPhoto.Click
      Using dlg As New OpenFileDialog With {
            .Title = "Choose a photo",
            .Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*"}
         If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
         Dim img As Image = LoadPhoto(dlg.FileName, 600)
         If img Is Nothing Then
            MessageBox.Show(Me, "That file could not be read as a picture.", "Photo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
         End If
         _pendingPhotoFile = dlg.FileName
         _removePhoto = False
         SetPhoto(img)
         MarkDirty()
      End Using
   End Sub

   Private Sub btnPhotoRemove_Click(sender As Object, e As EventArgs) Handles btnPhotoRemove.Click
      _pendingPhotoFile = Nothing
      _removePhoto = True
      SetPhoto(Nothing)
      MarkDirty()
   End Sub

   ' ------------------------------------------------------------- family ---

   Private Function RelativeName(id As Integer) As String
      Dim p As Person = _tree.FindPerson(id)
      Return If(p Is Nothing, "#" & id & " (missing)", p.DisplayName & If(p.LifeSpan.Length > 0, "  " & p.LifeSpan, ""))
   End Function

   Private Sub RefreshFamily()
      ShowParent(lblFather, btnFatherClear, _fatherId)
      ShowParent(lblMother, btnMotherClear, _motherId)

      Dim selPartner As Relationship = SelectedPartner()
      lvPartners.BeginUpdate()
      lvPartners.Items.Clear()
      For Each r As Relationship In _partners
         Dim item As New ListViewItem(RelativeName(r.RelativeID)) With {.Tag = r}
         item.SubItems.Add(r.Type.ToString())
         lvPartners.Items.Add(item)
         If r Is selPartner Then item.Selected = True
      Next
      lvPartners.EndUpdate()

      lvChildren.BeginUpdate()
      lvChildren.Items.Clear()
      For Each id As Integer In _children
         Dim child As Person = _tree.FindPerson(id)
         Dim item As New ListViewItem(If(child Is Nothing, "#" & id, child.DisplayName)) With {.Tag = id}
         item.SubItems.Add(If(child Is Nothing, "", FormatDate(child.BirthDate)))
         lvChildren.Items.Add(item)
      Next
      lvChildren.EndUpdate()

      UpdateFamilyButtons()
      btnTabFamily.Text = $"Family ({If(_fatherId.HasValue, 1, 0) + If(_motherId.HasValue, 1, 0) + _partners.Count + _children.Count})"
   End Sub

   Private Sub ShowParent(lbl As Label, clear As FlatButton, id As Integer?)
      clear.Enabled = id.HasValue
      lbl.ForeColor = If(id.HasValue, Theme.TextColor, Theme.TextMuted)
      lbl.Text = If(id.HasValue, RelativeName(id.Value), "Not set")
   End Sub

   Private Sub UpdateFamilyButtons()
      Dim sel As Relationship = SelectedPartner()
      cbPartnerType.Enabled = sel IsNot Nothing
      btnPartnerRemove.Enabled = sel IsNot Nothing
      cbPartnerType.SelectedItem = If(sel Is Nothing, Nothing, CObj(sel.Type))
      btnChildRemove.Enabled = lvChildren.SelectedItems.Count > 0
   End Sub

   Private Function SelectedPartner() As Relationship
      If lvPartners.SelectedItems.Count = 0 Then Return Nothing
      Return TryCast(lvPartners.SelectedItems(0).Tag, Relationship)
   End Function

   ' Everyone already linked to this person (or this person), who can't be picked again.
   Private Function Linked() As HashSet(Of Integer)
      Dim ids As New HashSet(Of Integer)(_children)
      If _person IsNot Nothing Then ids.Add(_person.ID)
      If _fatherId.HasValue Then ids.Add(_fatherId.Value)
      If _motherId.HasValue Then ids.Add(_motherId.Value)
      For Each r As Relationship In _partners
         ids.Add(r.RelativeID)
      Next
      Return ids
   End Function

   ' Shows the person picker; `newSex` / `newLastName` are pre-filled when the user creates a
   ' new person from it. Returns the chosen person, or Nothing.
   Private Function PickPerson(title As String, preferredSex As Person.SexType?, exclude As HashSet(Of Integer),
                               newLastName As String) As Person
      Using dlg As New frmPickPerson With {
            .Tree = _tree, .Title = title, .PreferredSex = preferredSex, .Exclude = exclude,
            .NewPersonPreset = Sub(ed)
                                  If preferredSex.HasValue Then ed.PresetSex(preferredSex.Value)
                                  If Not String.IsNullOrWhiteSpace(newLastName) Then ed.PresetLastName(newLastName)
                               End Sub}
         If dlg.ShowDialog(Me) <> DialogResult.OK Then Return Nothing
         Return dlg.SelectedPerson
      End Using
   End Function

   Private Sub btnFatherPick_Click(sender As Object, e As EventArgs) Handles btnFatherPick.Click
      Dim p As Person = PickPerson("Choose the father", Person.SexType.Male, Linked(), txtLastName.Text)
      If p Is Nothing Then Return
      _fatherId = p.ID
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub btnMotherPick_Click(sender As Object, e As EventArgs) Handles btnMotherPick.Click
      Dim p As Person = PickPerson("Choose the mother", Person.SexType.Female, Linked(), Nothing)
      If p Is Nothing Then Return
      _motherId = p.ID
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub btnFatherClear_Click(sender As Object, e As EventArgs) Handles btnFatherClear.Click
      _fatherId = Nothing
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub btnMotherClear_Click(sender As Object, e As EventArgs) Handles btnMotherClear.Click
      _motherId = Nothing
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub btnPartnerAdd_Click(sender As Object, e As EventArgs) Handles btnPartnerAdd.Click
      Dim opposite As Person.SexType? = Nothing
      If _sex.HasValue Then opposite = If(_sex.Value = Person.SexType.Male, Person.SexType.Female, Person.SexType.Male)
      Dim p As Person = PickPerson("Choose a spouse or partner", opposite, Linked(), Nothing)
      If p Is Nothing Then Return
      Dim r As New Relationship With {.RelativeID = p.ID, .Type = RelationType.Spouse}
      _partners.Add(r)
      MarkDirty()
      RefreshFamily()
      For Each item As ListViewItem In lvPartners.Items
         If item.Tag Is r Then item.Selected = True
      Next
      cbPartnerType.Focus()
   End Sub

   Private Sub btnPartnerRemove_Click(sender As Object, e As EventArgs) Handles btnPartnerRemove.Click
      Dim sel As Relationship = SelectedPartner()
      If sel Is Nothing Then Return
      _partners.Remove(sel)
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub lvPartners_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPartners.SelectedIndexChanged
      UpdateFamilyButtons()
   End Sub

   Private Sub cbPartnerType_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbPartnerType.SelectionChangeCommitted
      Dim sel As Relationship = SelectedPartner()
      If sel Is Nothing OrElse cbPartnerType.SelectedItem Is Nothing Then Return
      sel.Type = DirectCast(cbPartnerType.SelectedItem, RelationType)
      MarkDirty()
      RefreshFamily()
   End Sub

   ' The relation a child gets to this person: Father or Mother, by this person's sex.
   Private Function ParentType() As RelationType?
      If Not _sex.HasValue Then Return Nothing
      Return If(_sex.Value = Person.SexType.Male, RelationType.Father, RelationType.Mother)
   End Function

   Private Sub btnChildAdd_Click(sender As Object, e As EventArgs) Handles btnChildAdd.Click
      Dim relType As RelationType? = ParentType()
      If Not relType.HasValue Then
         MessageBox.Show(Me, "Choose Male or Female on the Details tab first: a child is linked to this person as their father or mother.",
                         "Add child", MessageBoxButtons.OK, MessageBoxIcon.Information)
         Return
      End If
      Dim child As Person = PickPerson("Choose a child", Nothing, Linked(), If(_sex.Value = Person.SexType.Male, txtLastName.Text, Nothing))
      If child Is Nothing Then Return

      ' the child already has another father/mother: replacing them is confirmed here, done on Save
      Dim current As Integer? = child.ParentID(relType.Value)
      If current.HasValue AndAlso (_person Is Nothing OrElse current.Value <> _person.ID) Then
         Dim role As String = relType.Value.ToString().ToLowerInvariant()
         If MessageBox.Show(Me, $"{child.DisplayName} already has a {role}: {RelativeName(current.Value)}.{Environment.NewLine}Replace them with this person?",
                            "Add child", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
      End If

      _children.Add(child.ID)
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub btnChildRemove_Click(sender As Object, e As EventArgs) Handles btnChildRemove.Click
      If lvChildren.SelectedItems.Count = 0 Then Return
      _children.Remove(CInt(lvChildren.SelectedItems(0).Tag))
      MarkDirty()
      RefreshFamily()
   End Sub

   Private Sub lvChildren_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvChildren.SelectedIndexChanged
      UpdateFamilyButtons()
   End Sub

   ' --------------------------------------------------------------- save ---

   Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
      If Not SaveChanges() Then Return
      _dirty = False
      DialogResult = DialogResult.OK
   End Sub

   Private Function Fail(message As String, tab As FlatButton, focus As Control) As Boolean
      ShowTab(tab)
      MessageBox.Show(Me, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
      focus?.Focus()
      Return False
   End Function

   ' Validates the draft and writes it into the tree (and the file). False = nothing was saved.
   Private Function SaveChanges() As Boolean
      ' --- validate ---
      If txtFirstName.Text.Trim().Length = 0 AndAlso txtLastName.Text.Trim().Length = 0 Then
         Return Fail("Enter a first name or a last name.", btnTabDetails, txtFirstName)
      End If
      Dim born, died As Date?
      If Not TryParseDate(txtBirthDate.Text, born) Then
         Return Fail($"'{txtBirthDate.Text.Trim()}' is not a date. Write it as year-month-day, e.g. 1890-05-21.", btnTabDetails, txtBirthDate)
      End If
      If Not TryParseDate(txtDeathDate.Text, died) Then
         Return Fail($"'{txtDeathDate.Text.Trim()}' is not a date. Write it as year-month-day, e.g. 1890-05-21.", btnTabDetails, txtDeathDate)
      End If
      If born.HasValue AndAlso died.HasValue AndAlso died.Value < born.Value Then
         Return Fail("The death date is before the birth date.", btnTabDetails, txtDeathDate)
      End If
      Dim link As String = NormalizeTreeLink(cbTreeLink.Text)
      If IsOwnTree(link) Then link = Nothing
      If _fatherId.HasValue AndAlso _motherId.HasValue AndAlso _fatherId.Value = _motherId.Value Then
         Return Fail("The same person can't be both father and mother.", btnTabFamily, Nothing)
      End If
      Dim relType As RelationType? = ParentType()
      Dim newChildren As List(Of Integer) = _children.Except(_originalChildren).ToList()
      If newChildren.Count > 0 AndAlso Not relType.HasValue Then
         Return Fail("Choose Male or Female: the new children are linked to this person as their father or mother.", btnTabDetails, Nothing)
      End If

      ' --- apply ---
      Dim isNew As Boolean = _person Is Nothing
      Dim p As Person = If(_person, New Person With {.ID = _tree.NextID()})

      p.FirstName = txtFirstName.Text.Trim()
      p.LastName = txtLastName.Text.Trim()
      p.BirthName = txtBirthName.Text.Trim()
      p.Sex = _sex
      p.BirthDate = born
      p.BirthPlace = txtBirthPlace.Text.Trim()
      p.DeathDate = died
      p.DeathPlace = txtDeathPlace.Text.Trim()
      p.Notes = txtNotes.Text
      p.TreeLink = link

      ' parents
      p.Relationships.RemoveAll(Function(r) Relationship.IsParent(r.Type))
      If _fatherId.HasValue Then p.Relationships.Add(New Relationship With {.RelativeID = _fatherId.Value, .Type = RelationType.Father})
      If _motherId.HasValue Then p.Relationships.Add(New Relationship With {.RelativeID = _motherId.Value, .Type = RelationType.Mother})

      ' spouses & partners: stored on both people, so drop the old pairs and write the new ones
      For Each old As Relationship In p.Relationships.Where(Function(r) Relationship.IsCouple(r.Type)).ToList()
         _tree.FindPerson(old.RelativeID)?.Relationships.RemoveAll(Function(r) r.RelativeID = p.ID AndAlso Relationship.IsCouple(r.Type))
      Next
      p.Relationships.RemoveAll(Function(r) Relationship.IsCouple(r.Type))
      For Each d As Relationship In _partners
         Dim other As Person = _tree.FindPerson(d.RelativeID)
         If other Is Nothing Then Continue For
         p.Relationships.Add(New Relationship With {.RelativeID = other.ID, .Type = d.Type})
         other.Relationships.RemoveAll(Function(r) r.RelativeID = p.ID AndAlso Relationship.IsCouple(r.Type))
         other.Relationships.Add(New Relationship With {.RelativeID = p.ID, .Type = d.Type})
      Next

      ' children: the link is stored on the child (child -> Father/Mother -> this person)
      For Each id As Integer In _originalChildren.Except(_children)
         _tree.FindPerson(id)?.Relationships.RemoveAll(Function(r) r.RelativeID = p.ID AndAlso Relationship.IsParent(r.Type))
      Next
      For Each id As Integer In _children
         Dim child As Person = _tree.FindPerson(id)
         If child Is Nothing OrElse Not relType.HasValue Then Continue For   ' sex not set: existing links stay as they are
         Dim t As RelationType = relType.Value
         If newChildren.Contains(id) Then
            ' replaces any other father/mother (confirmed when the child was added)
            child.Relationships.RemoveAll(Function(r) (r.RelativeID = p.ID AndAlso Relationship.IsParent(r.Type)) OrElse r.Type = t)
            child.Relationships.Add(New Relationship With {.RelativeID = p.ID, .Type = t})
         Else
            ' sex changed: relink as the new role, unless the child already has someone else in it
            Dim mine As Relationship = child.Relationships.FirstOrDefault(Function(r) r.RelativeID = p.ID AndAlso Relationship.IsParent(r.Type))
            If mine IsNot Nothing AndAlso mine.Type <> t AndAlso Not child.Relationships.Any(Function(r) r.Type = t) Then mine.Type = t
         End If
      Next

      If isNew Then _tree.People.Add(p)
      _person = p

      ' photo
      Try
         If _removePhoto OrElse (isNew AndAlso _pendingPhotoFile Is Nothing) Then _tree.DeletePhoto(p.ID)   ' (a new ID may have a stale photo)
         If _pendingPhotoFile IsNot Nothing Then _tree.SavePhoto(p.ID, _pendingPhotoFile)
      Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is ArgumentException OrElse
                                 TypeOf ex Is OutOfMemoryException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                 TypeOf ex Is Runtime.InteropServices.ExternalException
         MessageBox.Show(Me, "The person was saved, but the photo could not be: " & ex.Message, "Photo",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning)
      End Try

      _tree.TrySave()      ' on failure the edits stay in memory; the next successful save writes them
      Return True
   End Function

   ' ------------------------------------------------------------- delete ---

   Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
      If _person Is Nothing OrElse Not ConfirmDelete(Me, _tree, _person) Then Return
      _Deleted = True
      _dirty = False
      DialogResult = DialogResult.OK
   End Sub

   ' Asks, then removes `p` from `tree` (with all links to them and their photo) and saves.
   ' Shared so the chart and the Members list delete the same way.
   Public Shared Function ConfirmDelete(owner As IWin32Window, tree As FamilyTree, p As Person) As Boolean
      Dim msg As String = $"Delete {p.DisplayName}?" & Environment.NewLine & Environment.NewLine &
                          "This removes the person, their photo and all their links to other people (as parent, child, spouse or partner). It can't be undone."
      If MessageBox.Show(owner, msg, "Delete person", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
         Return False
      End If
      tree.RemovePerson(p.ID)
      tree.TrySave()
      Return True
   End Function

End Class
