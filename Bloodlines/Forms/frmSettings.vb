'--------------------------------------------------------------------------------------------------
' Bloodlines v2: frmSettings.vb: settings dialog (tree view mode, startup)
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.ComponentModel

Public Class frmSettings

   ' Set by the caller before ShowDialog; updated on Save.
   <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
   Friend Property Settings As AppSettings

   Private Sub frmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
      Select Case Settings.ViewMode
         Case TreeViewMode.Siblings : optSiblings.Checked = True
         Case TreeViewMode.Full : optFull.Checked = True
         Case Else : optFirstLine.Checked = True
      End Select
      chkReopen.Checked = Settings.ReopenLastTree
   End Sub

   Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
      If optFull.Checked Then
         Settings.ViewMode = TreeViewMode.Full
      ElseIf optSiblings.Checked Then
         Settings.ViewMode = TreeViewMode.Siblings
      Else
         Settings.ViewMode = TreeViewMode.Normal
      End If
      Settings.ReopenLastTree = chkReopen.Checked
      DialogResult = DialogResult.OK
   End Sub

End Class
