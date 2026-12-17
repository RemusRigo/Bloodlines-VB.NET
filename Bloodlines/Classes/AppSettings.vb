'--------------------------------------------------------------------------------------------------
' Bloodlines v2: AppSettings.vb: Load/Save settings to JSON file (Bloodlines.cfg next to the exe)
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Nodes

' What the tree chart shows around the selected person. Saved to the settings file as its number
' (same numbers as v1, so an existing Bloodlines.cfg keeps its choice).
Public Enum TreeViewMode
   Normal = 0     ' 1: first line: ancestors above, descendants below
   Siblings = 1   ' 2: first line + brothers and sisters beside the selected person
   Full = 2       ' 3: full tree: everyone in the tree
End Enum

Public Class AppSettings

   Public Property ViewMode As TreeViewMode = TreeViewMode.Normal
   Public Property LastTree As String                ' name of the last opened tree
   Public Property ReopenLastTree As Boolean = True  ' open LastTree on startup

   Private Shared ReadOnly Property SettingsFile As String
      Get
         Return Path.ChangeExtension(Application.ExecutablePath, ".cfg")
      End Get
   End Property

   ' Text shown for a view mode in the UI.
   Public Shared Function ViewModeName(mode As TreeViewMode) As String
      Select Case mode
         Case TreeViewMode.Siblings : Return "First line + brothers & sisters"
         Case TreeViewMode.Full : Return "Full tree"
         Case Else : Return "First line"
      End Select
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Save Settings to JSON file
   Public Sub SaveSettings()
      Dim jsonRoot As New JsonObject From {
          {"ViewMode", JsonValue.Create(CInt(ViewMode))},
          {"LastTree", JsonValue.Create(If(LastTree, ""))},
          {"ReopenLastTree", JsonValue.Create(ReopenLastTree)}
      }

      Dim options As New JsonSerializerOptions With {.WriteIndented = True}
      Try
         File.WriteAllText(SettingsFile, jsonRoot.ToJsonString(options))
      Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
         ' Failed to save settings
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Load Settings from JSON file
   Public Sub LoadSettings()
      If Not File.Exists(SettingsFile) Then Return
      Try
         Dim root As JsonNode = JsonNode.Parse(File.ReadAllText(SettingsFile))

         Dim mode As Integer
         Dim node = TryCast(root?("ViewMode"), JsonValue)
         If node IsNot Nothing AndAlso node.TryGetValue(mode) AndAlso [Enum].IsDefined(GetType(TreeViewMode), mode) Then
            ViewMode = CType(mode, TreeViewMode)
         End If

         Dim text As String = Nothing
         node = TryCast(root?("LastTree"), JsonValue)
         If node IsNot Nothing AndAlso node.TryGetValue(text) Then LastTree = If(String.IsNullOrWhiteSpace(text), Nothing, text)

         Dim flag As Boolean
         node = TryCast(root?("ReopenLastTree"), JsonValue)
         If node IsNot Nothing AndAlso node.TryGetValue(flag) Then ReopenLastTree = flag
      Catch ex As Exception
         ' Corrupt/unreadable settings file: keep defaults
      End Try
   End Sub

End Class
